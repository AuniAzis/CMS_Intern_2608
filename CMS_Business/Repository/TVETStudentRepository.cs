using AutoMapper;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_DataAccess.Data;
using CMS_Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository
{
    // The TVET student list: one TVETStudents row per person and one TVETEnrollments row per programme they take. A
    // TVETStudentDTO is a person with one of their enrollments (their Active one, else their latest), so the list, the
    // class rosters and the badge scan read as before. Every add finds the person by IC number first
    // (StudentEnrollmentRules), so nobody is added twice, and making an enrollment Active graduates their other one.
    // SKM / DKM enrollments are added and changed by their module's repository; from here only their badge and cohort.
    public class TVETStudentRepository : ITVETStudentRepository
    {

        private readonly IDbContextFactory<ApplicationDbContext> _context; // private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public TVETStudentRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<TVETStudentDTO> Create(TVETStudentDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                CheckPersonFields(objDTO);
                var userId = objDTO.CreatedByUserId;
                var now = DateTime.UtcNow.AddHours(8);
                var notices = new List<string>();

                var person = await StudentEnrollmentRules.FindPersonByNric(_db, objDTO.NRIC);
                if (person != null)
                {
                    StudentEnrollmentRules.EnsureSamePerson(person, objDTO.Name);
                    FillBlankPersonFields(person, objDTO, userId, now);
                    notices.Add($"{person.Name} is already in the TVET student list, so this enrollment was added to their record.");
                }
                else
                {
                    person = NewPerson(objDTO, userId, now);
                    _db.TVETStudents.Add(person);
                }

                var enrollment = new TVETEnrollment { CreatedByUserId = userId, CreatedDate = now };
                var mapped = await SetTVETEnrollmentFields(_db, person.Id, enrollment, objDTO.ProgrammeId, objDTO.CompanyId, objDTO.StudentId,
                                                           objDTO.StudentBadge, objDTO.Status, userId, now);
                await EnsureNoOpenEnrollmentAtSameLevel(_db, person.Id, enrollment);
                AddEnrollment(_db, person, enrollment);
                var graduated = await StudentEnrollmentRules.GraduateOtherActive(_db, enrollment, userId);
                notices.AddRange(new[] { mapped, graduated }.Where(n => n != null)!);
                await StudentEnrollmentRules.SaveAsync(_db);

                var all = await EnrollmentSummaries(_db.TVETEnrollments.Where(e => e.TVETStudentId == person.Id)).AsNoTracking().ToListAsync();
                var result = ToDto(person, all.First(e => e.Id == enrollment.Id), all, await Names.Load(_db));
                result.Notice = notices.Any() ? string.Join(" ", notices) : null;
                return result;
            }
        }

        // Only someone added by mistake can be deleted: a person with enrollments or attendance has history, so their
        // enrollment is set to Withdraw instead.
        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.TVETStudents.FirstOrDefaultAsync(u => u.Id == id);
                if (obj == null)
                {
                    return 0;
                }

                var enrollments = await _db.TVETEnrollments.CountAsync(e => e.TVETStudentId == id);
                var attendance = await _db.TVETClassAttendances.CountAsync(a => a.TVETStudentId == id);
                if (enrollments > 0 || attendance > 0)
                {
                    throw new InvalidOperationException($"{obj.Name} has {enrollments} enrollment(s) and {attendance} attendance record(s), " +
                                                        "so they can't be deleted. Set their enrollment to Withdraw instead.");
                }

                _db.TVETStudentQualifications.RemoveRange(_db.TVETStudentQualifications.Where(q => q.TVETStudentId == id));
                _db.TVETStudentSiblings.RemoveRange(_db.TVETStudentSiblings.Where(s => s.TVETStudentId == id));
                _db.TVETStudents.Remove(obj);
                return await _db.SaveChangesAsync();
            }
        }

        // One row per person, except people whose only enrollments are SKM / DKM registrations still Pending or Rejected
        // (applicants the registry hasn't accepted yet).
        public async Task<IEnumerable<TVETStudentDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var people = await _db.TVETStudents.AsNoTracking().ToListAsync();
                var enrollments = (await EnrollmentSummaries(_db.TVETEnrollments).ToListAsync())
                    .GroupBy(e => e.TVETStudentId)
                    .ToDictionary(g => g.Key, g => g.ToList());
                var names = await Names.Load(_db);

                var result = new List<TVETStudentDTO>();
                foreach (var person in people)
                {
                    var own = enrollments.TryGetValue(person.Id, out var list) ? list : new List<TVETEnrollment>();
                    if (own.Any() && own.All(IsApplication))
                    {
                        continue;
                    }
                    result.Add(ToDto(person, CurrentEnrollment(own), own, names));
                }
                return result.OrderBy(s => s.Name).ToList();
            }
        }

        public async Task<TVETStudentDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.TVETStudents.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    var enrollments = await EnrollmentSummaries(_db.TVETEnrollments.Where(e => e.TVETStudentId == id)).ToListAsync();
                    return ToDto(obj, CurrentEnrollment(enrollments), enrollments, await Names.Load(_db));
                }
                return new TVETStudentDTO();
            }
        }

        // Saves the person's fields and, when EnrollmentId is set, that enrollment's student ID, programme, cohort, badge
        // and status (only the badge and cohort of an SKM / DKM enrollment). Notice says which other Active enrollment
        // was graduated, if any.
        public async Task<TVETStudentDTO> Update(TVETStudentDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.TVETStudents.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb == null)
                {
                    return objDTO;
                }

                var now = DateTime.UtcNow.AddHours(8);
                await SetPersonFields(_db, objFromDb, objDTO, now);

                string? notice = null;
                TVETEnrollment? enrollment = null;
                if (objDTO.EnrollmentId != 0)
                {
                    enrollment = await _db.TVETEnrollments.FirstOrDefaultAsync(e => e.Id == objDTO.EnrollmentId && e.TVETStudentId == objFromDb.Id)
                        ?? throw new InvalidOperationException("This enrollment is no longer in the list. Reload the page and try again.");
                    if (enrollment.SKMDKMProgrammeId != null)
                    {
                        await SetSKMDKMEnrollmentFields(_db, enrollment, objDTO.ProgrammeId, objDTO.CompanyId, objDTO.StudentId,
                                                        objDTO.StudentBadge, objDTO.Status, objDTO.UpdatedByUserId, now);
                    }
                    else
                    {
                        notice = await SetTVETEnrollmentFields(_db, objFromDb.Id, enrollment, objDTO.ProgrammeId, objDTO.CompanyId, objDTO.StudentId,
                                                               objDTO.StudentBadge, objDTO.Status, objDTO.UpdatedByUserId, now);
                    }
                    notice = JoinNotices(notice, await StudentEnrollmentRules.GraduateOtherActive(_db, enrollment, objDTO.UpdatedByUserId));
                }
                await StudentEnrollmentRules.SaveAsync(_db);

                var enrollments = await EnrollmentSummaries(_db.TVETEnrollments.Where(e => e.TVETStudentId == objFromDb.Id)).ToListAsync();
                var result = ToDto(objFromDb, enrollment == null ? CurrentEnrollment(enrollments) : enrollments.First(e => e.Id == enrollment.Id),
                                   enrollments, await Names.Load(_db));
                result.Notice = notice;
                return result;
            }
        }

        // Saves only the person's fields (name, IC number, contact, emergency contact); their enrollments stay as they are.
        public async Task<TVETStudentDTO> UpdatePerson(TVETStudentDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.TVETStudents.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb == null)
                {
                    return objDTO;
                }
                await SetPersonFields(_db, objFromDb, objDTO, DateTime.UtcNow.AddHours(8));
                await _db.SaveChangesAsync();

                var enrollments = await EnrollmentSummaries(_db.TVETEnrollments.Where(e => e.TVETStudentId == objFromDb.Id)).ToListAsync();
                return ToDto(objFromDb, CurrentEnrollment(enrollments), enrollments, await Names.Load(_db));
            }
        }

        // The cohort's Active enrollments, the TVET class roster: Id is the person and EnrollmentId the enrollment.
        public async Task<IEnumerable<TVETStudentDTO>> GetAllByCompanyId(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var rows = await WithPeople(_db, _db.TVETEnrollments.Where(x => x.CompanyId == id && x.Status == TVETConstants.EnrollmentStatus_Active));
                var names = await Names.Load(_db);
                return rows.Select(r => ToDto(r.Person, r.Enrollment, new[] { r.Enrollment }, names)).OrderBy(s => s.Name).ToList();
            }
        }

        // The person whose Active enrollment has this badge (the attendance badge scan).
        public async Task<TVETStudentDTO> GetByStudentBadgeId(string id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var row = (await WithPeople(_db, _db.TVETEnrollments.Where(x => x.StudentBadge == id && x.Status == TVETConstants.EnrollmentStatus_Active)))
                    .OrderBy(r => r.Enrollment.Id)
                    .FirstOrDefault();
                if (row.Person != null)
                {
                    return ToDto(row.Person, row.Enrollment, new[] { row.Enrollment }, await Names.Load(_db));
                }
                return new TVETStudentDTO();
            }
        }

        // The person with this IC number (ignoring dashes and spaces) and their current enrollment. Throws when
        // differently named people share the IC number.
        public async Task<TVETStudentDTO> GetByNRIC(string nric)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await StudentEnrollmentRules.FindPersonByNric(_db, nric);
                if (obj != null)
                {
                    var enrollments = await EnrollmentSummaries(_db.TVETEnrollments.Where(e => e.TVETStudentId == obj.Id)).ToListAsync();
                    return ToDto(obj, CurrentEnrollment(enrollments), enrollments, await Names.Load(_db));
                }
                return new TVETStudentDTO();
            }
        }

        // The person with the enrollment that has this student ID, with that enrollment. Throws when several enrollments
        // share the student ID, instead of picking one of them.
        public async Task<TVETStudentDTO> GetByStudentId(string studentId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var number = studentId?.Trim();
                if (string.IsNullOrEmpty(number))
                {
                    return new TVETStudentDTO();
                }
                var rows = await WithPeople(_db, _db.TVETEnrollments.Where(x => x.StudentNumber == number));
                if (rows.Count > 1)
                {
                    throw new InvalidOperationException($"{rows.Count} enrollments have the student ID {number} " +
                                                        $"({string.Join(", ", rows.Select(r => r.Person.Name).Distinct())}). Correct it on the student page first.");
                }
                if (rows.Count == 1)
                {
                    return ToDto(rows[0].Person, rows[0].Enrollment, new[] { rows[0].Enrollment }, await Names.Load(_db));
                }
                return new TVETStudentDTO();
            }
        }

        // ----- Enrollments -----

        // The person's enrollments, Active first, then newest first.
        public async Task<IEnumerable<TVETEnrollmentDTO>> GetEnrollments(int tvetStudentId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                return await EnrollmentDtos(_db, tvetStudentId);
            }
        }

        // Adds an enrollment to the person: a TVET programme, or ADI, which becomes SKM or DKM by its cohort
        // (StudentEnrollmentRules.SKMDKMProgrammeForADI). Refused while they have an Active or Pending enrollment of the
        // same level.
        public async Task<TVETEnrollmentDTO> CreateEnrollment(TVETEnrollmentDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                if (objDTO.SKMDKMProgrammeId != null)
                {
                    throw new InvalidOperationException("SKM and DKM enrollments are added on the SKM / DKM student pages.");
                }
                var personExists = await _db.TVETStudents.AnyAsync(p => p.Id == objDTO.TVETStudentId);
                if (!personExists)
                {
                    throw new InvalidOperationException("This student is no longer in the list. Reload the page and try again.");
                }

                var now = DateTime.UtcNow.AddHours(8);
                var enrollment = new TVETEnrollment { TVETStudentId = objDTO.TVETStudentId, CreatedByUserId = objDTO.CreatedByUserId, CreatedDate = now };
                var mapped = await SetTVETEnrollmentFields(_db, objDTO.TVETStudentId, enrollment, objDTO.ProgrammeId, objDTO.CompanyId, objDTO.StudentNumber,
                                                           objDTO.StudentBadge, objDTO.Status, objDTO.CreatedByUserId, now);
                await EnsureNoOpenEnrollmentAtSameLevel(_db, objDTO.TVETStudentId, enrollment);
                enrollment.StatusRemarks = Tidy(objDTO.StatusRemarks);
                _db.TVETEnrollments.Add(enrollment);
                var notice = JoinNotices(mapped, await StudentEnrollmentRules.GraduateOtherActive(_db, enrollment, objDTO.CreatedByUserId));
                await StudentEnrollmentRules.SaveAsync(_db);

                var result = (await EnrollmentDtos(_db, enrollment.TVETStudentId)).First(e => e.Id == enrollment.Id);
                result.Notice = notice;
                return result;
            }
        }

        // Saves a TVET enrollment's student ID, programme, cohort, badge, status and remarks; of an SKM / DKM enrollment
        // only the badge and cohort (the rest is changed on its module's student page).
        public async Task<TVETEnrollmentDTO> UpdateEnrollment(TVETEnrollmentDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.TVETEnrollments.FirstOrDefaultAsync(e => e.Id == objDTO.Id && e.TVETStudentId == objDTO.TVETStudentId);
                if (objFromDb == null)
                {
                    return objDTO;
                }

                var now = DateTime.UtcNow.AddHours(8);
                string? mapped = null;
                if (objFromDb.SKMDKMProgrammeId != null)
                {
                    await SetSKMDKMEnrollmentFields(_db, objFromDb, objDTO.ProgrammeId, objDTO.CompanyId, objDTO.StudentNumber,
                                                    objDTO.StudentBadge, objDTO.Status, objDTO.UpdatedByUserId, now);
                }
                else
                {
                    mapped = await SetTVETEnrollmentFields(_db, objFromDb.TVETStudentId, objFromDb, objDTO.ProgrammeId, objDTO.CompanyId, objDTO.StudentNumber,
                                                           objDTO.StudentBadge, objDTO.Status, objDTO.UpdatedByUserId, now);
                    objFromDb.StatusRemarks = Tidy(objDTO.StatusRemarks);
                }
                var notice = JoinNotices(mapped, await StudentEnrollmentRules.GraduateOtherActive(_db, objFromDb, objDTO.UpdatedByUserId));
                await StudentEnrollmentRules.SaveAsync(_db);

                var result = (await EnrollmentDtos(_db, objFromDb.TVETStudentId)).First(e => e.Id == objFromDb.Id);
                result.Notice = notice;
                return result;
            }
        }

        // ----- Import (Create New) -----

        // Checks an import file's rows without saving anything: one message per problem, with its row number (RowCount);
        // empty when the file can be imported. ImportNew runs the same check before saving.
        public async Task<List<string>> CheckImport(List<TVETStudentDTO> rows)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                return await FindImportProblems(_db, rows);
            }
        }

        // Adds every row, all or nothing. A row whose IC number is already in the list adds its enrollment to that person
        // (filling only their blank details); rows with the same IC number are one person. A blank Status means Active. An
        // ADI row is an SKM enrollment, or a DKM one in a DKM cohort, and its @vitrox.edu.my Emergency Email is the login.
        // Returns what else changed, e.g. which Active enrollments were graduated.
        public async Task<List<string>> ImportNew(List<TVETStudentDTO> rows, Guid userId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var problems = await FindImportProblems(_db, rows);
                if (problems.Any())
                {
                    throw new InvalidOperationException("Nothing was imported. " + string.Join(" ", problems));
                }

                var now = DateTime.UtcNow.AddHours(8);
                var notices = new List<string>();
                var people = new Dictionary<string, TVETStudent>();
                var loginsTaken = new HashSet<string>();
                foreach (var row in rows)
                {
                    var key = StudentEnrollmentRules.NricKey(row.NRIC);
                    if (!people.TryGetValue(key, out var person))
                    {
                        person = await StudentEnrollmentRules.FindPersonByNric(_db, row.NRIC);
                        if (person == null)
                        {
                            person = NewPerson(row, userId, now);
                            _db.TVETStudents.Add(person);
                        }
                        else
                        {
                            FillBlankPersonFields(person, row, userId, now);
                            notices.Add($"Row {row.RowCount}: {person.Name} was already in the list, so the enrollment was added to their record.");
                        }
                        people[key] = person;
                    }

                    var programmeId = await ImportProgrammeId(_db, row.ProgrammeName);
                    var companyId = await ImportCompanyId(_db, row.CompanyName);
                    var enrollment = new TVETEnrollment
                    {
                        ProgrammeId = programmeId,
                        SKMDKMProgrammeId = await StudentEnrollmentRules.SKMDKMProgrammeForADI(_db, programmeId, companyId),
                        CompanyId = companyId,
                        StudentNumber = Tidy(row.StudentId),
                        StudentBadge = Tidy(row.StudentBadge),
                        Status = StatusValue(row.Status),
                        CreatedByUserId = userId,
                        CreatedDate = now,
                        UpdatedByUserId = userId,
                        UpdatedDate = now,
                    };
                    // As in the SKM / DKM import, an @vitrox.edu.my Emergency Email is an SKM / DKM student's login email,
                    // when no other enrollment uses it yet.
                    var login = Tidy(row.EmergencyEmail)?.ToLower();
                    if (enrollment.SKMDKMProgrammeId != null && login != null && login.EndsWith(SKMConstants.EduEmailDomain))
                    {
                        if (loginsTaken.Contains(login) || await _db.TVETEnrollments.AnyAsync(e => e.EduEmail != null && e.EduEmail.ToLower() == login))
                        {
                            notices.Add($"Row {row.RowCount} ({person.Name}): the login email {login} is already used by another enrollment, so it was left blank.");
                        }
                        else
                        {
                            enrollment.EduEmail = login;
                            loginsTaken.Add(login);
                        }
                    }
                    AddEnrollment(_db, person, enrollment);
                    var graduated = await StudentEnrollmentRules.GraduateOtherActive(_db, enrollment, userId);
                    if (graduated != null)
                    {
                        notices.Add($"Row {row.RowCount} ({person.Name}): {graduated}");
                    }
                }
                await StudentEnrollmentRules.SaveAsync(_db);
                return notices;
            }
        }

        // Gender as stored in the list (TVETConstants.Gender_*): M / L / Lelaki is Male, F / P / Perempuan is Female.
        public static string? GenderValue(string? gender)
        {
            var value = gender?.Trim();
            switch (value?.ToLowerInvariant())
            {
                case null:
                case "":
                    return null;
                case "m":
                case "male":
                case "l":
                case "lelaki":
                    return TVETConstants.Gender_Male;
                case "f":
                case "female":
                case "p":
                case "perempuan":
                    return TVETConstants.Gender_Female;
                default:
                    return value;
            }
        }

        // ----- Helpers -----

        private static async Task<List<string>> FindImportProblems(ApplicationDbContext _db, List<TVETStudentDTO> rows)
        {
            var problems = new List<string>();
            if (!rows.Any())
            {
                problems.Add("The file has no students.");
                return problems;
            }

            var programmeNames = await _db.Programmes.Select(p => p.Name).ToListAsync();
            var companyNames = await _db.TVETCompanies.Select(c => c.Name).ToListAsync();
            foreach (var row in rows)
            {
                var at = $"Row {row.RowCount}:";
                if (string.IsNullOrWhiteSpace(row.Name)) problems.Add($"{at} the name is empty.");
                if (string.IsNullOrWhiteSpace(row.NRIC)) problems.Add($"{at} the IC number is empty.");
                if (string.IsNullOrWhiteSpace(row.ProgrammeName))
                {
                    problems.Add($"{at} the programme is empty.");
                }
                else if (!programmeNames.Any(n => string.Equals(n?.Trim(), row.ProgrammeName.Trim(), StringComparison.OrdinalIgnoreCase)))
                {
                    problems.Add($"{at} \"{row.ProgrammeName}\" is not in the Programme list; please add it there first.");
                }
                if (!string.IsNullOrWhiteSpace(row.CompanyName)
                    && !companyNames.Any(n => string.Equals(n?.Trim(), row.CompanyName.Trim(), StringComparison.OrdinalIgnoreCase)))
                {
                    problems.Add($"{at} \"{row.CompanyName}\" is not in the Company list; please add it there first.");
                }
                if (!string.IsNullOrWhiteSpace(row.Status) && !TVETConstants.EnrollmentStatuses_All.Any(s => string.Equals(s, row.Status.Trim(), StringComparison.OrdinalIgnoreCase)))
                {
                    problems.Add($"{at} \"{row.Status}\" is not a status; use one of {string.Join(", ", TVETConstants.EnrollmentStatuses_All)}.");
                }
                if ((Tidy(row.StudentId)?.Length ?? 0) > TVETConstants.StudentNumberMaxLength)
                {
                    problems.Add($"{at} the student ID can have at most {TVETConstants.StudentNumberMaxLength} characters.");
                }

                if (!string.IsNullOrWhiteSpace(row.NRIC))
                {
                    try
                    {
                        // What the row's enrollment will be: an ADI row is SKM or DKM by its cohort.
                        var programmeId = await ImportProgrammeId(_db, row.ProgrammeName);
                        var planned = new TVETEnrollment
                        {
                            ProgrammeId = programmeId,
                            SKMDKMProgrammeId = await StudentEnrollmentRules.SKMDKMProgrammeForADI(_db, programmeId, await ImportCompanyId(_db, row.CompanyName)),
                            Status = StatusValueOrNull(row.Status) ?? string.Empty,
                        };
                        var person = await StudentEnrollmentRules.FindPersonByNric(_db, row.NRIC);
                        if (person != null)
                        {
                            StudentEnrollmentRules.EnsureSamePerson(person, row.Name);
                            await EnsureNoOpenEnrollmentAtSameLevel(_db, person.Id, planned);
                        }
                    }
                    catch (InvalidOperationException ex)
                    {
                        problems.Add($"{at} {ex.Message}");
                    }
                }

                var number = Tidy(row.StudentId);
                if (number != null)
                {
                    var owner = await (from e in _db.TVETEnrollments
                                       where e.StudentNumber == number
                                       join p in _db.TVETStudents on e.TVETStudentId equals p.Id
                                       select p.Name).FirstOrDefaultAsync();
                    if (owner != null)
                    {
                        problems.Add($"{at} the student ID {number} already belongs to {owner}.");
                    }
                }
            }

            // Within the file: one IC number is one person, a student ID is used once, and a person has one Active row.
            foreach (var group in rows.Where(r => !string.IsNullOrWhiteSpace(r.NRIC)).GroupBy(r => StudentEnrollmentRules.NricKey(r.NRIC)).Where(g => g.Count() > 1))
            {
                var rowNumbers = string.Join(", ", group.Select(r => r.RowCount));
                if (group.Select(r => StudentEnrollmentRules.NameKey(r.Name)).Distinct().Count() > 1)
                {
                    problems.Add($"Rows {rowNumbers} have the same IC number {group.First().NRIC} but different names.");
                }
                if (group.Count(r => StatusValueOrNull(r.Status) == TVETConstants.EnrollmentStatus_Active) > 1)
                {
                    problems.Add($"Rows {rowNumbers} are the same person (IC number {group.First().NRIC}) and more than one is Active; only one enrollment can be Active.");
                }
            }
            foreach (var group in rows.Where(r => Tidy(r.StudentId) != null).GroupBy(r => Tidy(r.StudentId)!, StringComparer.OrdinalIgnoreCase).Where(g => g.Count() > 1))
            {
                problems.Add($"Rows {string.Join(", ", group.Select(r => r.RowCount))} have the same student ID {group.Key}.");
            }
            return problems;
        }

        private static async Task<int?> ImportProgrammeId(ApplicationDbContext _db, string? name)
        {
            var value = name?.Trim().ToLower();
            // a TVET programme (SchoolId 2) first, when a name is used in more than one school
            return await _db.Programmes.Where(p => p.Name.Trim().ToLower() == value)
                .OrderBy(p => p.SchoolId == 2 ? 0 : 1).ThenBy(p => p.Id)
                .Select(p => (int?)p.Id).FirstOrDefaultAsync();
        }

        private static async Task<int?> ImportCompanyId(ApplicationDbContext _db, string? name)
        {
            var value = name?.Trim().ToLower();
            if (string.IsNullOrEmpty(value))
            {
                return null;
            }
            return await _db.TVETCompanies.Where(c => c.Name.Trim().ToLower() == value).OrderBy(c => c.Id).Select(c => (int?)c.Id).FirstOrDefaultAsync();
        }

        // Without RegistrationData and the other SKM / DKM form fields: what the TVET list needs of an enrollment.
        private static IQueryable<TVETEnrollment> EnrollmentSummaries(IQueryable<TVETEnrollment> query) =>
            query.Select(e => new TVETEnrollment
            {
                Id = e.Id,
                TVETStudentId = e.TVETStudentId,
                ProgrammeId = e.ProgrammeId,
                SKMDKMProgrammeId = e.SKMDKMProgrammeId,
                StudentNumber = e.StudentNumber,
                StudentBadge = e.StudentBadge,
                CompanyId = e.CompanyId,
                Status = e.Status,
                StatusRemarks = e.StatusRemarks,
                EduEmail = e.EduEmail,
                CreatedDate = e.CreatedDate,
                CreatedByUserId = e.CreatedByUserId,
                UpdatedDate = e.UpdatedDate,
                UpdatedByUserId = e.UpdatedByUserId,
            });

        // The enrollments the query finds, each with its person.
        private static async Task<List<(TVETStudent Person, TVETEnrollment Enrollment)>> WithPeople(ApplicationDbContext _db, IQueryable<TVETEnrollment> query)
        {
            var enrollments = await EnrollmentSummaries(query).AsNoTracking().ToListAsync();
            var ids = enrollments.Select(e => e.TVETStudentId).Distinct().ToList();
            var people = await _db.TVETStudents.AsNoTracking().Where(p => ids.Contains(p.Id)).ToDictionaryAsync(p => p.Id);
            return enrollments.Where(e => people.ContainsKey(e.TVETStudentId)).Select(e => (people[e.TVETStudentId], e)).ToList();
        }

        private static async Task<List<TVETEnrollmentDTO>> EnrollmentDtos(ApplicationDbContext _db, int tvetStudentId)
        {
            var enrollments = await EnrollmentSummaries(_db.TVETEnrollments.Where(e => e.TVETStudentId == tvetStudentId)).AsNoTracking().ToListAsync();
            var names = await Names.Load(_db);
            return enrollments
                .OrderBy(e => StudentEnrollmentRules.LevelRank(names.Level(e)))
                .ThenBy(e => e.Id)
                .Select(e => new TVETEnrollmentDTO
                {
                    Id = e.Id,
                    TVETStudentId = e.TVETStudentId,
                    ProgrammeId = e.ProgrammeId,
                    SKMDKMProgrammeId = e.SKMDKMProgrammeId,
                    StudentNumber = e.StudentNumber,
                    StudentBadge = e.StudentBadge,
                    CompanyId = e.CompanyId,
                    Status = e.Status,
                    StatusRemarks = e.StatusRemarks,
                    EduEmail = e.EduEmail,
                    CreatedDate = e.CreatedDate,
                    CreatedByUserId = e.CreatedByUserId,
                    UpdatedDate = e.UpdatedDate,
                    UpdatedByUserId = e.UpdatedByUserId,
                    ProgrammeName = e.ProgrammeId != null && names.Programmes.TryGetValue(e.ProgrammeId.Value, out var p) ? p : null,
                    SKMDKMProgrammeName = e.SKMDKMProgrammeId != null && names.SKMDKMProgrammes.TryGetValue(e.SKMDKMProgrammeId.Value, out var s) ? s.Name : null,
                    Module = e.SKMDKMProgrammeId != null && names.SKMDKMProgrammes.TryGetValue(e.SKMDKMProgrammeId.Value, out var m) ? m.Module : null,
                    Level = names.LevelOrName(e),
                    CompanyName = names.CompanyName(e.CompanyId),
                })
                .ToList();
        }

        // The enrollment a TVETStudentDTO shows: the Active one, else the latest.
        private static TVETEnrollment? CurrentEnrollment(IEnumerable<TVETEnrollment> enrollments) =>
            enrollments.OrderByDescending(e => e.Status == TVETConstants.EnrollmentStatus_Active).ThenByDescending(e => e.Id).FirstOrDefault();

        // An SKM / DKM registration the registry hasn't accepted (yet).
        private static bool IsApplication(TVETEnrollment e) =>
            e.SKMDKMProgrammeId != null && (e.Status == TVETConstants.EnrollmentStatus_Pending || e.Status == TVETConstants.EnrollmentStatus_Rejected);

        // The person with one of their enrollments (`e`). `all` is every enrollment of theirs that the caller loaded; the
        // others give PreviousProgrammes.
        private static TVETStudentDTO ToDto(TVETStudent p, TVETEnrollment? e, IReadOnlyCollection<TVETEnrollment> all, Names names)
        {
            var dto = new TVETStudentDTO
            {
                Id = p.Id,
                Name = p.Name,
                NRIC = p.NRIC,
                Mobile = p.Mobile,
                PersonalEmail = p.PersonalEmail,
                Gender = p.Gender,
                Race = p.Race,
                Religion = p.Religion,
                Address = p.Address,
                EmergencyName = p.EmergencyName,
                EmergencyRelationship = p.EmergencyRelationship,
                EmergencyMobile = p.EmergencyMobile,
                EmergencyEmail = p.EmergencyEmail,
                CreatedDate = p.CreatedDate,
                CreatedByUserId = p.CreatedByUserId,
                UpdatedDate = p.UpdatedDate,
                UpdatedByUserId = p.UpdatedByUserId,
                EnrollmentCount = all.Count,
                Status = string.Empty,
            };
            if (e != null)
            {
                dto.EnrollmentId = e.Id;
                dto.StudentId = e.StudentNumber;
                dto.ProgrammeId = e.ProgrammeId ?? 0;
                dto.CompanyId = e.CompanyId ?? 0;
                dto.StudentBadge = e.StudentBadge;
                dto.Status = e.Status;
                dto.ProgrammeName = names.ProgrammeName(e);
                dto.CompanyName = names.CompanyName(e.CompanyId);
                dto.CurrentProgramme = names.LevelOrName(e);
            }
            var previous = all
                .Where(x => x.Id != e?.Id)
                .Select(x => names.LevelOrName(x))
                .Where(level => level != null)
                .Distinct()
                .OrderBy(level => StudentEnrollmentRules.LevelRank(level) == 0 ? int.MaxValue : StudentEnrollmentRules.LevelRank(level))
                .ToList();
            dto.PreviousProgrammes = previous.Any() ? string.Join(", ", previous) : null;
            return dto;
        }

        private static void CheckPersonFields(TVETStudentDTO dto)
        {
            var missing = new List<string>();
            if (string.IsNullOrWhiteSpace(dto.Name)) missing.Add("name");
            if (string.IsNullOrWhiteSpace(dto.NRIC)) missing.Add("IC number");
            if (missing.Any())
            {
                throw new InvalidOperationException($"Please enter the {string.Join(" and ", missing)}.");
            }
        }

        private static TVETStudent NewPerson(TVETStudentDTO dto, Guid userId, DateTime now)
        {
            var person = new TVETStudent { CreatedByUserId = userId, CreatedDate = now, UpdatedByUserId = userId, UpdatedDate = now };
            CopyPersonFields(dto, person);
            return person;
        }

        private static void CopyPersonFields(TVETStudentDTO dto, TVETStudent person)
        {
            person.Name = dto.Name.Trim();
            person.NRIC = dto.NRIC.Trim();
            person.Mobile = dto.Mobile?.Trim() ?? string.Empty;   // the column takes no NULL
            person.PersonalEmail = Tidy(dto.PersonalEmail);
            person.Gender = GenderValue(dto.Gender);
            person.Race = Tidy(dto.Race);
            person.Religion = Tidy(dto.Religion);
            person.Address = Tidy(dto.Address);
            person.EmergencyName = Tidy(dto.EmergencyName);
            person.EmergencyRelationship = Tidy(dto.EmergencyRelationship);
            person.EmergencyMobile = Tidy(dto.EmergencyMobile);
            person.EmergencyEmail = Tidy(dto.EmergencyEmail);
        }

        // Adding an enrollment to someone already in the list never overwrites their details; it only fills blanks.
        private static void FillBlankPersonFields(TVETStudent person, TVETStudentDTO dto, Guid userId, DateTime now)
        {
            if (string.IsNullOrWhiteSpace(person.Mobile)) person.Mobile = dto.Mobile?.Trim() ?? person.Mobile;
            person.PersonalEmail ??= Tidy(dto.PersonalEmail);
            person.Gender ??= GenderValue(dto.Gender);
            person.Race ??= Tidy(dto.Race);
            person.Religion ??= Tidy(dto.Religion);
            person.Address ??= Tidy(dto.Address);
            person.EmergencyName ??= Tidy(dto.EmergencyName);
            person.EmergencyRelationship ??= Tidy(dto.EmergencyRelationship);
            person.EmergencyMobile ??= Tidy(dto.EmergencyMobile);
            person.EmergencyEmail ??= Tidy(dto.EmergencyEmail);
            person.UpdatedByUserId = userId;
            person.UpdatedDate = now;
        }

        private static async Task SetPersonFields(ApplicationDbContext _db, TVETStudent person, TVETStudentDTO dto, DateTime now)
        {
            CheckPersonFields(dto);
            var key = StudentEnrollmentRules.NricKey(dto.NRIC);
            if (key != StudentEnrollmentRules.NricKey(person.NRIC))
            {
                var owner = await _db.TVETStudents
                    .Where(s => s.Id != person.Id && s.NRIC.Replace("-", "").Replace(" ", "").Trim().ToUpper() == key)
                    .Select(s => s.Name)
                    .FirstOrDefaultAsync();
                if (owner != null)
                {
                    throw new InvalidOperationException($"The IC number {dto.NRIC} already belongs to {owner} in the TVET student list.");
                }
            }
            CopyPersonFields(dto, person);
            person.UpdatedByUserId = dto.UpdatedByUserId;
            person.UpdatedDate = now;
        }

        private static void AddEnrollment(ApplicationDbContext _db, TVETStudent person, TVETEnrollment enrollment)
        {
            if (person.Id != 0)
            {
                enrollment.TVETStudentId = person.Id;
                _db.TVETEnrollments.Add(enrollment);
            }
            else
            {
                person.Enrollments.Add(enrollment);
            }
        }

        // A TVET enrollment (not SKM / DKM yet) needs a programme; its student ID must not be anyone else's enrollment's.
        // An ADI programme makes it an SKM or DKM enrollment, chosen by its cohort; the returned text says so (else null).
        private static async Task<string?> SetTVETEnrollmentFields(ApplicationDbContext _db, int personId, TVETEnrollment e, int? programmeId, int? companyId,
                                                                   string? studentNumber, string? badge, string? status, Guid? userId, DateTime now)
        {
            var programme = programmeId is > 0 ? programmeId : null;
            if (programme == null || !await _db.Programmes.AnyAsync(p => p.Id == programme))
            {
                throw new InvalidOperationException("Please choose the programme.");
            }
            var company = await CheckedCompanyId(_db, companyId);
            var number = Tidy(studentNumber);
            if (number != null && number != e.StudentNumber)
            {
                await EnsureStudentNumberIsFree(_db, personId, e.Id, number);
            }
            var skmdkmProgramme = await StudentEnrollmentRules.SKMDKMProgrammeForADI(_db, programme, company);

            e.ProgrammeId = programme;
            e.SKMDKMProgrammeId = skmdkmProgramme;
            e.CompanyId = company;
            e.StudentNumber = number;
            e.StudentBadge = Tidy(badge);
            e.Status = StatusValue(status);
            e.UpdatedByUserId = userId;
            e.UpdatedDate = now;

            if (skmdkmProgramme == null)
            {
                return null;
            }
            var module = await _db.SKMDKMProgrammes.Where(p => p.Id == skmdkmProgramme).Select(p => p.Module).FirstAsync();
            var article = module == SKMDKMConstants.Module_SKM ? "an" : "a";
            return $"ADI students are SKM / DKM students, so this is {article} {module} enrollment. From now on, change it on the SKM / DKM student page.";
        }

        // A person takes one programme of a level (K-Youth, SKM, DKM) at a time: while they have an Active or Pending
        // enrollment of that level, a new Active or Pending one is refused and the existing one is changed instead. A past
        // (Graduated, Withdraw...) enrollment can always be added as history.
        private static async Task EnsureNoOpenEnrollmentAtSameLevel(ApplicationDbContext _db, int personId, TVETEnrollment e)
        {
            if (personId == 0 || !IsOpen(e.Status))
            {
                return;
            }
            var names = await Names.Load(_db);
            var level = names.Level(e);
            if (level == null)
            {
                return;
            }
            var open = await EnrollmentSummaries(_db.TVETEnrollments.Where(x => x.TVETStudentId == personId && x.Id != e.Id
                    && (x.Status == TVETConstants.EnrollmentStatus_Active || x.Status == TVETConstants.EnrollmentStatus_Pending)))
                .AsNoTracking()
                .ToListAsync();
            var same = open.FirstOrDefault(x => names.Level(x) == level);
            if (same != null)
            {
                throw new InvalidOperationException($"They already have a {level} enrollment that is {same.Status}" +
                                                    (same.StudentNumber == null ? "" : $" (student ID {same.StudentNumber})") +
                                                    ". Change that one instead of adding another.");
            }
        }

        private static bool IsOpen(string? status) =>
            status == TVETConstants.EnrollmentStatus_Active || status == TVETConstants.EnrollmentStatus_Pending;

        private static string? JoinNotices(params string?[] notices)
        {
            var given = notices.Where(n => !string.IsNullOrEmpty(n)).ToList();
            return given.Any() ? string.Join(" ", given) : null;
        }

        // An SKM / DKM enrollment follows its module's rules (registration, approval, letters), so from the TVET pages only
        // its badge and cohort (which puts the student on that cohort's TVET class rosters) can change.
        private static async Task SetSKMDKMEnrollmentFields(ApplicationDbContext _db, TVETEnrollment e, int? programmeId, int? companyId,
                                                            string? studentNumber, string? badge, string? status, Guid? userId, DateTime now)
        {
            var numberChanged = !string.Equals(Tidy(studentNumber), e.StudentNumber, StringComparison.Ordinal);
            var programmeChanged = (programmeId ?? 0) != (e.ProgrammeId ?? 0);
            var statusChanged = StatusValue(status) != e.Status;
            if (numberChanged || programmeChanged || statusChanged)
            {
                throw new InvalidOperationException("This is an SKM / DKM enrollment: change its student ID, programme and status on the SKM / DKM student page.");
            }

            e.CompanyId = await CheckedCompanyId(_db, companyId);
            e.StudentBadge = Tidy(badge);
            e.UpdatedByUserId = userId;
            e.UpdatedDate = now;
        }

        private static async Task<int?> CheckedCompanyId(ApplicationDbContext _db, int? companyId)
        {
            var company = companyId is > 0 ? companyId : null;
            if (company != null && !await _db.TVETCompanies.AnyAsync(c => c.Id == company))
            {
                throw new InvalidOperationException("The chosen company (cohort) is no longer in the list. Please choose it again.");
            }
            return company;
        }

        private static async Task EnsureStudentNumberIsFree(ApplicationDbContext _db, int personId, int enrollmentId, string number)
        {
            if (number.Length > TVETConstants.StudentNumberMaxLength)
            {
                throw new InvalidOperationException($"The student ID can have at most {TVETConstants.StudentNumberMaxLength} characters.");
            }
            var owner = await (from e in _db.TVETEnrollments
                               where e.StudentNumber == number && e.Id != enrollmentId
                               join p in _db.TVETStudents on e.TVETStudentId equals p.Id
                               select new { p.Id, p.Name })
                              .FirstOrDefaultAsync();
            if (owner != null)
            {
                throw new InvalidOperationException(owner.Id == personId
                    ? $"They already have an enrollment with the student ID {number}."
                    : $"The student ID {number} already belongs to {owner.Name}.");
            }
        }

        // A blank status means Active; otherwise one of TVETConstants.EnrollmentStatuses_All, in its stored spelling.
        private static string StatusValue(string? status) =>
            StatusValueOrNull(status)
            ?? throw new InvalidOperationException($"\"{status}\" is not a status. Use one of {string.Join(", ", TVETConstants.EnrollmentStatuses_All)}.");

        private static string? StatusValueOrNull(string? status) =>
            string.IsNullOrWhiteSpace(status)
                ? TVETConstants.EnrollmentStatus_Active
                : TVETConstants.EnrollmentStatuses_All.FirstOrDefault(s => string.Equals(s, status.Trim(), StringComparison.OrdinalIgnoreCase));

        private static string? Tidy(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

        // Programme and cohort names, to show next to an enrollment's ids.
        private sealed class Names
        {
            public Dictionary<int, string> Programmes { get; private set; } = new();
            public Dictionary<int, string> ProgrammeCodes { get; private set; } = new();
            public Dictionary<int, (string Name, string Module)> SKMDKMProgrammes { get; private set; } = new();
            public Dictionary<int, string> Companies { get; private set; } = new();

            public static async Task<Names> Load(ApplicationDbContext _db)
            {
                var programmes = await _db.Programmes.Select(p => new { p.Id, p.Name, p.Code }).ToListAsync();
                return new Names
                {
                    Programmes = programmes.ToDictionary(p => p.Id, p => p.Name),
                    ProgrammeCodes = programmes.ToDictionary(p => p.Id, p => p.Code),
                    SKMDKMProgrammes = (await _db.SKMDKMProgrammes.Select(p => new { p.Id, p.Name, p.Module }).ToListAsync())
                        .ToDictionary(p => p.Id, p => (p.Name, p.Module)),
                    Companies = await _db.TVETCompanies.ToDictionaryAsync(c => c.Id, c => c.Name),
                };
            }

            // The SKM / DKM programme's name, else the TVET programme's.
            public string? ProgrammeName(TVETEnrollment e)
            {
                if (e.SKMDKMProgrammeId != null && SKMDKMProgrammes.TryGetValue(e.SKMDKMProgrammeId.Value, out var skmdkm)) return skmdkm.Name;
                if (e.ProgrammeId != null && Programmes.TryGetValue(e.ProgrammeId.Value, out var programme)) return programme;
                return null;
            }

            // K-Youth, SKM or DKM (StudentEnrollmentRules.Level); null for another TVET programme.
            public string? Level(TVETEnrollment e) => StudentEnrollmentRules.Level(
                e.SKMDKMProgrammeId != null && SKMDKMProgrammes.TryGetValue(e.SKMDKMProgrammeId.Value, out var skmdkm) ? skmdkm.Module : null,
                e.ProgrammeId != null && ProgrammeCodes.TryGetValue(e.ProgrammeId.Value, out var code) ? code : null);

            // What the list shows as the programme: its level, or the programme's name when it isn't on the ladder.
            public string? LevelOrName(TVETEnrollment e) => Level(e) ?? ProgrammeName(e);

            public string? CompanyName(int? id) => id != null && Companies.TryGetValue(id.Value, out var name) ? name : null;
        }
    }
}
