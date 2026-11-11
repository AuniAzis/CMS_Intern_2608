using AutoMapper;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_DataAccess.Data;
using CMS_Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CMS_Business.Repository
{
    // DKM students. Since 2026-10 each is a DKM enrollment (TVETEnrollments) of a person in the TVET student list
    // (TVETStudents), read and written through DKMStudentQuery. A person is never added twice (found by IC number, see
    // StudentEnrollmentRules), and making an enrollment Active graduates the person's other Active one.
    public class DKMStudentRepository : IDKMStudentRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;

        public DKMStudentRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // A new DKM student. When the IC number belongs to someone already in the TVET student list (with the same name),
        // that person gets the DKM enrollment and their blank details are filled from the form, instead of being added
        // again. Their enrollment with the same student number and no SKM / DKM programme yet becomes the DKM one.
        public async Task<DKMStudentDTO> Create(DKMStudentDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var now = DateTime.UtcNow.AddHours(8);
                DKMStudentQuery.UppercaseText(objDTO);
                objDTO.EduEmail = objDTO.EduEmail?.Trim() ?? string.Empty;
                await EnsureEduEmailIsUnique(_db, objDTO.EduEmail, 0);
                objDTO.StudentBadge = CheckedStudentBadge(objDTO.StudentBadge);
                var programmeId = await ProgrammeId(_db, objDTO.Programme);

                var person = await StudentEnrollmentRules.FindPersonByNric(_db, objDTO.NRIC);
                if (person == null)
                {
                    person = new TVETStudent { CreatedByUserId = objDTO.CreatedByUserId, CreatedDate = now, UpdatedDate = now };
                    DKMStudentQuery.CopyRegistryPersonFields(objDTO, person, onlyIfGiven: false);
                    _db.TVETStudents.Add(person);
                }
                else
                {
                    StudentEnrollmentRules.EnsureSamePerson(person, objDTO.Name);
                    if (await DKMStudentQuery.Enrollments(_db).AnyAsync(e => e.TVETStudentId == person.Id
                            && (e.Status == DKMConstants.StudentStatus_Active || e.Status == DKMConstants.StudentStatus_Pending)))
                    {
                        throw new InvalidOperationException($"{person.Name} already has a DKM enrollment. Edit it in the Students tab instead.");
                    }
                    DKMStudentQuery.CopyRegistryPersonFields(objDTO, person, onlyIfGiven: true);
                    person.UpdatedByUserId = objDTO.CreatedByUserId;
                    person.UpdatedDate = now;
                }

                var enrollment = person.Id == 0 ? null : await ReusableEnrollment(_db, person.Id, objDTO.StudentNumber);
                if (enrollment == null)
                {
                    enrollment = new TVETEnrollment { CreatedByUserId = objDTO.CreatedByUserId, CreatedDate = now };
                    AddEnrollment(_db, person, enrollment);
                }
                await EnsureBatchFits(_db, objDTO.BatchId, programmeId, enrollment.CompanyId);
                DKMStudentQuery.CopyRegistryEnrollmentFields(objDTO, enrollment, await ProgrammeLeaveQuota(_db, programmeId));
                enrollment.SKMDKMProgrammeId = programmeId;
                enrollment.UpdatedByUserId = objDTO.CreatedByUserId;
                enrollment.UpdatedDate = now;
                if (enrollment.Status == DKMConstants.StudentStatus_Active)
                {
                    enrollment.ApprovedByUserId = objDTO.CreatedByUserId;
                    enrollment.ApprovedDate = now;
                }
                var notice = await StudentEnrollmentRules.GraduateOtherActive(_db, enrollment, objDTO.CreatedByUserId);
                await StudentEnrollmentRules.SaveAsync(_db);

                var result = await Get(enrollment.Id);
                result.Notice = notice;
                return result;
            }
        }

        public async Task<DKMStudentDTO> Update(DKMStudentDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var enrollment = await DKMStudentQuery.Enrollments(_db).FirstOrDefaultAsync(e => e.Id == objDTO.Id);
                if (enrollment == null)
                {
                    return objDTO;
                }
                var person = await _db.TVETStudents.FirstAsync(p => p.Id == enrollment.TVETStudentId);
                var now = DateTime.UtcNow.AddHours(8);

                DKMStudentQuery.UppercaseText(objDTO);
                objDTO.EduEmail = objDTO.EduEmail?.Trim() ?? string.Empty;
                await EnsureEduEmailIsUnique(_db, objDTO.EduEmail, objDTO.Id);
                objDTO.StudentBadge = CheckedStudentBadge(objDTO.StudentBadge);
                if (StudentEnrollmentRules.NricKey(objDTO.NRIC) != StudentEnrollmentRules.NricKey(person.NRIC))
                {
                    var other = await StudentEnrollmentRules.FindPersonByNric(_db, objDTO.NRIC);
                    if (other != null && other.Id != person.Id)
                    {
                        throw new InvalidOperationException($"Another person in the TVET student list has the IC number {objDTO.NRIC}.");
                    }
                }

                // First time a student becomes Active is their approval.
                if (enrollment.Status != DKMConstants.StudentStatus_Active
                    && objDTO.Status == DKMConstants.StudentStatus_Active
                    && enrollment.ApprovedDate == null)
                {
                    enrollment.ApprovedByUserId = objDTO.UpdatedByUserId;
                    enrollment.ApprovedDate = now;
                }

                // Copy every editable field. A field missing here is silently never saved.
                DKMStudentQuery.CopyRegistryPersonFields(objDTO, person, onlyIfGiven: false);
                person.UpdatedByUserId = objDTO.UpdatedByUserId;
                person.UpdatedDate = now;
                var programmeId = await ProgrammeId(_db, objDTO.Programme);
                await EnsureBatchFits(_db, objDTO.BatchId, programmeId, enrollment.CompanyId);
                DKMStudentQuery.CopyRegistryEnrollmentFields(objDTO, enrollment, await ProgrammeLeaveQuota(_db, programmeId));
                enrollment.SKMDKMProgrammeId = programmeId;
                enrollment.UpdatedByUserId = objDTO.UpdatedByUserId;
                enrollment.UpdatedDate = now;
                var notice = await StudentEnrollmentRules.GraduateOtherActive(_db, enrollment, objDTO.UpdatedByUserId);
                await StudentEnrollmentRules.SaveAsync(_db);

                var result = await Get(enrollment.Id);
                result.Notice = notice;
                return result;
            }
        }

        // Only a student with no attendance, leave or letters yet can be deleted (e.g. one added or imported by mistake): their
        // DKM enrollment goes, with their places in classes and their custom field values. So does the person, unless they
        // have another enrollment or TVET attendance. A student with history keeps their record: change their status
        // instead. Their login account and uploaded files are not touched.
        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var enrollment = await DKMStudentQuery.Enrollments(_db).FirstOrDefaultAsync(e => e.Id == id);
                if (enrollment == null)
                {
                    return 0;
                }
                var person = await _db.TVETStudents.FirstAsync(p => p.Id == enrollment.TVETStudentId);
                var uses = new List<string>();
                if (await _db.DKMAttendances.AnyAsync(a => a.DKMStudentId == id)) uses.Add("attendance");
                if (await _db.DKMLeaveApplications.AnyAsync(l => l.DKMStudentId == id)) uses.Add("leave applications");
                if (await _db.DKMWarningLetters.AnyAsync(w => w.DKMStudentId == id)) uses.Add("attendance letters");
                if (await _db.TVETClassAttendances.AnyAsync(a => a.TVETEnrollmentId == id)) uses.Add("TVET attendance");
                if (uses.Any())
                {
                    throw new InvalidOperationException($"{person.Name} has {string.Join(", ", uses)}, so they can't be deleted. Change their status (e.g. Withdraw) instead.");
                }

                _db.DKMClassStudents.RemoveRange(await _db.DKMClassStudents.Where(cs => cs.DKMStudentId == id).ToListAsync());
                _db.DKMStudentCustomFieldValues.RemoveRange(await _db.DKMStudentCustomFieldValues.Where(v => v.DKMStudentId == id).ToListAsync());
                _db.TVETEnrollments.Remove(enrollment);
                var keepPerson = await _db.TVETEnrollments.AnyAsync(e => e.TVETStudentId == person.Id && e.Id != id)
                                 || await _db.TVETClassAttendances.AnyAsync(a => a.TVETStudentId == person.Id);
                if (!keepPerson)
                {
                    _db.TVETStudentQualifications.RemoveRange(await _db.TVETStudentQualifications.Where(q => q.TVETStudentId == person.Id).ToListAsync());
                    _db.TVETStudentSiblings.RemoveRange(await _db.TVETStudentSiblings.Where(s => s.TVETStudentId == person.Id).ToListAsync());
                    _db.TVETStudents.Remove(person);
                }
                return await _db.SaveChangesAsync();
            }
        }

        public async Task<DKMStudentDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var result = await DKMStudentQuery.ToDtos(_db, DKMStudentQuery.Enrollments(_db).Where(e => e.Id == id));
                return result.FirstOrDefault() ?? new DKMStudentDTO();
            }
        }

        public async Task<IEnumerable<DKMStudentDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                return await DKMStudentQuery.ToDtos(_db, DKMStudentQuery.Enrollments(_db));
            }
        }

        // Active students of one class (the attendance roster).
        public async Task<IEnumerable<DKMStudentDTO>> GetAllByClassId(int dkmClassId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                return await DKMStudentQuery.ToDtos(_db, DKMStudentQuery.InClass(_db, dkmClassId)
                    .Where(e => e.Status == DKMConstants.StudentStatus_Active));
            }
        }

        // Every student (any status) in one class, for the class page.
        public async Task<IEnumerable<DKMStudentDTO>> GetClassMembers(int dkmClassId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                return await DKMStudentQuery.ToDtos(_db, DKMStudentQuery.InClass(_db, dkmClassId));
            }
        }

        // Every student (any status) assigned to this instructor: in their classes or their batches (DKMStudentQuery.TaughtBy).
        public async Task<IEnumerable<DKMStudentDTO>> GetAllByInstructor(Guid instructorId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                return await DKMStudentQuery.ToDtos(_db, DKMStudentQuery.TaughtBy(_db, instructorId));
            }
        }

        // Every student (any status) who joined the intake (batch), for a class's Student List.
        public async Task<IEnumerable<DKMStudentDTO>> GetAllByBatchId(int batchId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                return await DKMStudentQuery.ToDtos(_db, DKMStudentQuery.Enrollments(_db).Where(e => e.CompanyId == batchId));
            }
        }

        // Only students still in the programme (Active or Pending) join or leave a class; a student who has left
        // (Rejected, Graduated, Withdraw, Terminate) stays in the classes they were in.
        public static bool CanChangeClass(string? status) =>
            status == DKMConstants.StudentStatus_Active || status == DKMConstants.StudentStatus_Pending;

        // The class page's Student List: each listed student who is ticked joins the class, and each listed student of
        // this class who isn't ticked leaves it. A student is in one class per course, so joining one class never takes
        // them out of another. Students who weren't listed are never touched. Nothing is saved if any change is refused.
        public async Task<int> SetClassStudents(int dkmClassId, IReadOnlyCollection<int> listedStudentIds, IReadOnlyCollection<int> selectedStudentIds, Guid userId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var dkmClass = await _db.DKMClasses.FirstOrDefaultAsync(c => c.Id == dkmClassId);
                if (dkmClass == null)
                {
                    throw new InvalidOperationException("Class not found.");
                }

                var listed = listedStudentIds.ToList();
                var students = await DKMStudentQuery.Enrollments(_db).Where(e => listed.Contains(e.Id)).ToListAsync();
                var members = await _db.DKMClassStudents.Where(cs => cs.DKMClassId == dkmClassId && listed.Contains(cs.DKMStudentId)).ToListAsync();
                var changed = 0;
                foreach (var student in students.Where(s => CanChangeClass(s.Status)))
                {
                    var member = members.FirstOrDefault(m => m.DKMStudentId == student.Id);
                    var join = selectedStudentIds.Contains(student.Id);
                    if (join == (member != null))
                    {
                        continue;
                    }
                    if (join)
                    {
                        if (!dkmClass.IsActive)
                        {
                            throw new InvalidOperationException("This class is inactive, so students can't join it.");
                        }
                        _db.DKMClassStudents.Add(new DKMClassStudent
                        {
                            DKMClassId = dkmClassId,
                            DKMStudentId = student.Id,
                            CreatedByUserId = userId,
                            CreatedDate = DateTime.UtcNow.AddHours(8)
                        });
                    }
                    else
                    {
                        _db.DKMClassStudents.Remove(member!);
                    }
                    changed++;
                }
                await _db.SaveChangesAsync();
                return changed;
            }
        }

        // The names of the active DKM programmes (the shared SKMDKMProgrammes list), the ones a student can be given.
        private static async Task<List<string>> ActiveProgrammeNames(ApplicationDbContext _db) =>
            await _db.SKMDKMProgrammes
                .Where(p => p.Module == SKMDKMConstants.Module_DKM && p.IsActive)
                .OrderBy(p => p.Name)
                .Select(p => p.Name)
                .ToListAsync();

        // The programme a registration form is for: the active DKM programme the student picked, or the only one when
        // there is just one to pick.
        public static string RegistrationProgramme(string? picked, IReadOnlyCollection<string> activeProgrammes)
        {
            var name = picked?.Trim();
            var match = activeProgrammes.FirstOrDefault(p => string.Equals(p, name, StringComparison.OrdinalIgnoreCase));
            if (match != null)
            {
                return match;
            }
            if (activeProgrammes.Count == 1 && string.IsNullOrEmpty(name))
            {
                return activeProgrammes.First();
            }
            throw new InvalidOperationException(activeProgrammes.Any()
                ? "Please choose your programme."
                : "Registration isn't open yet: no DKM programme has been set up. Please contact the DKM registry.");
        }

        // Each student's values for the custom fields of their programme (SKMDKMProgrammeCustomField).
        public async Task<IEnumerable<DKMStudentCustomFieldValueDTO>> GetCustomFieldValues(IEnumerable<int> dkmStudentIds)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var ids = dkmStudentIds.ToList();
                return await (from v in _db.DKMStudentCustomFieldValues
                              join f in _db.SKMDKMProgrammeCustomFields on v.SKMDKMProgrammeCustomFieldId equals f.Id
                              where ids.Contains(v.DKMStudentId)
                              orderby f.DisplayOrder, f.Id
                              select new DKMStudentCustomFieldValueDTO
                              {
                                  Id = v.Id,
                                  DKMStudentId = v.DKMStudentId,
                                  SKMDKMProgrammeCustomFieldId = v.SKMDKMProgrammeCustomFieldId,
                                  Value = v.Value,
                                  FieldName = f.FieldName,
                                  FieldType = f.FieldType
                              })
                             .ToListAsync();
            }
        }

        // Only the fields of the student's current programme can be filled in, so values for an earlier programme stay as
        // they were. A blank value removes the student's value. Nothing is saved while any value doesn't suit its type.
        public async Task SaveCustomFieldValues(int dkmStudentId, Dictionary<int, string?> fieldIdToValue, Guid userId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var student = await DKMStudentQuery.Enrollments(_db).FirstOrDefaultAsync(e => e.Id == dkmStudentId);
                if (student == null)
                {
                    throw new InvalidOperationException("Student not found.");
                }

                var fieldIds = fieldIdToValue.Keys.ToList();
                if (!fieldIds.Any())
                {
                    return;
                }
                var fields = await _db.SKMDKMProgrammeCustomFields.Where(f => fieldIds.Contains(f.Id)).ToListAsync();
                if (fields.Count != fieldIds.Count || fields.Any(f => f.SKMDKMProgrammeId != student.SKMDKMProgrammeId))
                {
                    throw new InvalidOperationException("These fields aren't for this student's programme. Reload the page and try again.");
                }

                var problems = fields
                    .Select(f => SKMDKMProgrammeRepository.ValueProblem(f.FieldName, f.FieldType, fieldIdToValue[f.Id]))
                    .Where(p => p != null)
                    .ToList();
                if (problems.Any())
                {
                    throw new InvalidOperationException(string.Join(" ", problems));
                }

                var existing = await _db.DKMStudentCustomFieldValues
                    .Where(v => v.DKMStudentId == dkmStudentId && fieldIds.Contains(v.SKMDKMProgrammeCustomFieldId))
                    .ToListAsync();
                foreach (var field in fields)
                {
                    var value = fieldIdToValue[field.Id]?.Trim();
                    var row = existing.FirstOrDefault(v => v.SKMDKMProgrammeCustomFieldId == field.Id);
                    if (string.IsNullOrEmpty(value))
                    {
                        if (row != null)
                        {
                            _db.DKMStudentCustomFieldValues.Remove(row);
                        }
                    }
                    else if (row == null)
                    {
                        _db.DKMStudentCustomFieldValues.Add(new DKMStudentCustomFieldValue
                        {
                            DKMStudentId = dkmStudentId,
                            SKMDKMProgrammeCustomFieldId = field.Id,
                            Value = value,
                            UpdatedByUserId = userId,
                            UpdatedDate = DateTime.UtcNow.AddHours(8)
                        });
                    }
                    else if (row.Value != value)
                    {
                        row.Value = value;
                        row.UpdatedByUserId = userId;
                        row.UpdatedDate = DateTime.UtcNow.AddHours(8);
                    }
                }
                await _db.SaveChangesAsync();
            }
        }

        // The registration documents the registry uploads on Edit DKM Student (since 2026-11-04): the photo, IC, result
        // sheet, school leaving certificate, SKM L3 certificate, other document and health document. They belong to the
        // person; a form waiting over an existing person keeps them in its RegistrationData, so approving it doesn't put the
        // old ones back. Returns the number of rows changed (0 if the student isn't found).
        public async Task<int> SaveDocuments(int id, DKMStudentDTO documents, Guid userId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var enrollment = await DKMStudentQuery.Enrollments(_db).FirstOrDefaultAsync(e => e.Id == id);
                if (enrollment == null)
                {
                    return 0;
                }
                var now = DateTime.UtcNow.AddHours(8);
                if (enrollment.RegistrationData != null)
                {
                    var form = JsonSerializer.Deserialize<DKMStudentDTO>(enrollment.RegistrationData) ?? new DKMStudentDTO();
                    CopyDocuments(documents, form);
                    enrollment.RegistrationData = JsonSerializer.Serialize(form);
                    enrollment.UpdatedByUserId = userId;
                    enrollment.UpdatedDate = now;
                }
                else
                {
                    var person = await _db.TVETStudents.FirstAsync(p => p.Id == enrollment.TVETStudentId);
                    person.PhotoFileName = documents.PhotoFileName;
                    person.ICCopyFileName = documents.ICCopyFileName;
                    person.ResultSheetFileName = documents.ResultSheetFileName;
                    person.SchoolLeavingCertFileName = documents.SchoolLeavingCertFileName;
                    person.SKML3CertFileName = documents.SKML3CertFileName;
                    person.OtherDocumentFileName = documents.OtherDocumentFileName;
                    person.OtherDocumentDescription = documents.OtherDocumentDescription;
                    person.HealthDocumentFileName = documents.HealthDocumentFileName;
                    person.UpdatedByUserId = userId;
                    person.UpdatedDate = now;
                }
                return await _db.SaveChangesAsync();
            }
        }

        private static void CopyDocuments(DKMStudentDTO from, DKMStudentDTO to)
        {
            to.PhotoFileName = from.PhotoFileName;
            to.ICCopyFileName = from.ICCopyFileName;
            to.ResultSheetFileName = from.ResultSheetFileName;
            to.SchoolLeavingCertFileName = from.SchoolLeavingCertFileName;
            to.SKML3CertFileName = from.SKML3CertFileName;
            to.OtherDocumentFileName = from.OtherDocumentFileName;
            to.OtherDocumentDescription = from.OtherDocumentDescription;
            to.HealthDocumentFileName = from.HealthDocumentFileName;
        }

        // Exact match only (never "contains"), so one student can't resolve to another student's record. The login email
        // is unique across every enrollment, so it names one DKM enrollment at most.
        public async Task<DKMStudentDTO> GetByEduEmail(string eduEmail)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                if (string.IsNullOrWhiteSpace(eduEmail))
                {
                    return new DKMStudentDTO();
                }
                var email = eduEmail.Trim().ToLower();
                var result = await DKMStudentQuery.ToDtos(_db, DKMStudentQuery.Enrollments(_db)
                    .Where(e => e.EduEmail != null && e.EduEmail.ToLower() == email));
                return result.FirstOrDefault() ?? new DKMStudentDTO();
            }
        }

        // The student and their Sections 2 and 6 rows. Empty DTO (Id == 0) when not found.
        public async Task<DKMStudentDTO> GetRegistration(int id)
        {
            var dto = await Get(id);
            if (dto.Id == 0)
            {
                return dto;
            }

            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                // A form waiting over an existing person carries its own rows (RegistrationData); otherwise they are the person's.
                var waitingForm = await _db.TVETEnrollments.Where(e => e.Id == id).Select(e => e.RegistrationData != null).FirstOrDefaultAsync();
                if (!waitingForm)
                {
                    await DKMStudentQuery.FillFamilyAndSchooling(_db, dto);
                }
                return dto;
            }
        }

        /// <summary>
        /// The student submits (or, after a rejection, resubmits) their registration form. The record is found by the
        /// login email, never by an id from the page, and always ends up Pending for the DKM registry to decide.
        /// Only a new, Pending or Rejected registration can be submitted; an approved student asks the registry instead.
        /// When the IC number belongs to someone already in the TVET student list, the form joins that person but what the
        /// student typed waits on the enrollment (RegistrationData) until the registry approves it: a student can never
        /// overwrite, or see, another person's record by typing their IC number.
        /// </summary>
        public async Task<DKMStudentDTO> SubmitRegistration(DKMStudentDTO objDTO, string loginEmail, Guid userId)
        {
            var email = (loginEmail ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(email))
            {
                throw new InvalidOperationException("Please sign in again before submitting your registration.");
            }
            var problems = RegistrationProblems(objDTO);
            if (problems.Any())
            {
                throw new InvalidOperationException(string.Join(" ", problems));
            }
            DKMStudentQuery.UppercaseText(objDTO);

            int enrollmentId;
            using (ApplicationDbContext _db = _context.CreateDbContext())
            {
                var now = DateTime.UtcNow.AddHours(8);
                var lowerEmail = email.ToLower();
                var enrollment = await DKMStudentQuery.Enrollments(_db).FirstOrDefaultAsync(e => e.EduEmail != null && e.EduEmail.ToLower() == lowerEmail);
                if (enrollment != null
                    && enrollment.Status != DKMConstants.StudentStatus_Pending && enrollment.Status != DKMConstants.StudentStatus_Rejected)
                {
                    throw new InvalidOperationException($"Your registration is already {enrollment.Status.ToLower()}. Please contact the DKM registry to change your details.");
                }
                if (enrollment == null && await _db.TVETEnrollments.AnyAsync(e => e.EduEmail != null && e.EduEmail.ToLower() == lowerEmail))
                {
                    throw new InvalidOperationException("Your login is already used for another programme. Please contact the registry.");
                }

                var programmeName = RegistrationProgramme(objDTO.Programme, await ActiveProgrammeNames(_db));
                var programmeId = await ProgrammeId(_db, programmeName);
                TVETStudent? found;
                try
                {
                    found = await StudentEnrollmentRules.FindPersonByNric(_db, objDTO.NRIC);
                }
                catch (InvalidOperationException)
                {
                    throw new InvalidOperationException("Your IC number needs checking by the registry before you can register. Please contact the DKM registry.");
                }

                var person = enrollment == null ? null : await _db.TVETStudents.FirstAsync(p => p.Id == enrollment.TVETStudentId);
                var personIsShared = person != null
                    && await _db.TVETEnrollments.AnyAsync(e => e.TVETStudentId == person.Id && e.Id != enrollment!.Id);
                var personToRemove = (TVETStudent?)null;

                if (found != null && found.Id != person?.Id)
                {
                    // The IC is someone already in the list: join them, and keep what the student typed for the registry.
                    if (person != null && !personIsShared)
                    {
                        personToRemove = person;   // made by this student's earlier submission, with nothing else on it
                    }
                    person = found;
                    personIsShared = true;
                }
                else if (found == null && person != null && personIsShared
                         && StudentEnrollmentRules.NricKey(objDTO.NRIC) != StudentEnrollmentRules.NricKey(person.NRIC))
                {
                    // An earlier submission joined someone else's record; with this IC number the student is a new person.
                    person = null;
                    personIsShared = false;
                }
                if (person == null)
                {
                    person = new TVETStudent { CreatedByUserId = userId, CreatedDate = now };
                    _db.TVETStudents.Add(person);
                }
                if (enrollment == null)
                {
                    enrollment = new TVETEnrollment
                    {
                        EduEmail = email,
                        LeaveQuota = null,                  // follows the programme's quota
                        CreatedByUserId = userId,
                        CreatedDate = now
                    };
                    AddEnrollment(_db, person, enrollment);
                }
                else if (person.Id == 0 || enrollment.TVETStudentId != person.Id)
                {
                    enrollment.TVETStudent = person;
                }

                if (personIsShared)
                {
                    enrollment.RegistrationData = JsonSerializer.Serialize(objDTO);
                }
                else
                {
                    DKMStudentQuery.CopyFormPersonFields(objDTO, person);
                    person.UpdatedByUserId = userId;
                    person.UpdatedDate = now;
                    enrollment.RegistrationData = null;
                }
                DKMStudentQuery.CopyFormEnrollmentFields(objDTO, enrollment);
                enrollment.SKMDKMProgrammeId = programmeId;
                enrollment.Status = DKMConstants.StudentStatus_Pending;
                enrollment.StatusRemarks = null;   // a rejection reason no longer applies once the form is resubmitted
                enrollment.RegistrationSubmittedDate = now;
                enrollment.DeclarationDate = now;
                enrollment.UpdatedByUserId = userId;
                enrollment.UpdatedDate = now;
                await StudentEnrollmentRules.SaveAsync(_db);
                enrollmentId = enrollment.Id;

                // Sections 2 and 6 are replaced as a whole (before approval only, checked above). A form waiting over an
                // existing person keeps them in RegistrationData instead.
                if (!personIsShared)
                {
                    await DKMStudentQuery.ReplaceFamilyAndSchooling(_db, person.Id, objDTO);
                }
                if (personToRemove != null)
                {
                    _db.TVETStudentQualifications.RemoveRange(await _db.TVETStudentQualifications.Where(q => q.TVETStudentId == personToRemove.Id).ToListAsync());
                    _db.TVETStudentSiblings.RemoveRange(await _db.TVETStudentSiblings.Where(s => s.TVETStudentId == personToRemove.Id).ToListAsync());
                    _db.TVETStudents.Remove(personToRemove);
                }
                await _db.SaveChangesAsync();
            }
            return await GetRegistration(enrollmentId);
        }

        /// <summary>
        /// The DKM registry approves (the student becomes Active) or rejects (a reason is required and shown to the
        /// student, who can then correct and resubmit the form) a Pending registration, and fills in Section 10
        /// (office use), the student number, class and leave quota. A decision is never overwritten. Approving a form
        /// that waited over an existing person copies what the student typed onto that person.
        /// </summary>
        public async Task<DKMStudentDTO> DecideRegistration(int id, bool approve, DKMStudentDTO officeUse, Guid decidedByUserId)
        {
            string? notice = null;
            using (ApplicationDbContext _db = _context.CreateDbContext())
            {
                var enrollment = await DKMStudentQuery.Enrollments(_db).FirstOrDefaultAsync(e => e.Id == id);
                if (enrollment == null || enrollment.Status != DKMConstants.StudentStatus_Pending)
                {
                    throw new InvalidOperationException("Only a pending registration can be approved or rejected.");
                }
                if (!approve && string.IsNullOrWhiteSpace(officeUse.StatusRemarks))
                {
                    throw new InvalidOperationException("Please give the reason for rejecting the registration. The student will see it.");
                }
                await EnsureBatchFits(_db, officeUse.BatchId, enrollment.SKMDKMProgrammeId, enrollment.CompanyId);

                var now = DateTime.UtcNow.AddHours(8);
                enrollment.CounselledBy = officeUse.CounselledBy;
                enrollment.CounselledDate = officeUse.CounselledDate;
                enrollment.OfficeRemarks = officeUse.OfficeRemarks;
                enrollment.EnrolledBy = officeUse.EnrolledBy;
                enrollment.ReceiptNo = officeUse.ReceiptNo;
                enrollment.ReceiptDate = officeUse.ReceiptDate;
                enrollment.StudentNumber = officeUse.StudentNumber;
                enrollment.CompanyId = officeUse.BatchId;
                enrollment.LeaveQuota = Services.SKMDKMAttendancePolicy.StoredStudentQuota(officeUse.LeaveQuota, await ProgrammeLeaveQuota(_db, enrollment.SKMDKMProgrammeId));
                if (approve)
                {
                    enrollment.Status = DKMConstants.StudentStatus_Active;
                    enrollment.StatusRemarks = null;
                    enrollment.ApprovedByUserId = decidedByUserId;
                    enrollment.ApprovedDate = now;
                    if (enrollment.RegistrationData != null)
                    {
                        var form = JsonSerializer.Deserialize<DKMStudentDTO>(enrollment.RegistrationData)!;
                        var person = await _db.TVETStudents.FirstAsync(p => p.Id == enrollment.TVETStudentId);
                        DKMStudentQuery.CopyFormPersonFields(form, person);
                        person.UpdatedByUserId = decidedByUserId;
                        person.UpdatedDate = now;
                        await DKMStudentQuery.ReplaceFamilyAndSchooling(_db, person.Id, form);
                        enrollment.RegistrationData = null;
                    }
                    notice = await StudentEnrollmentRules.GraduateOtherActive(_db, enrollment, decidedByUserId);
                }
                else
                {
                    enrollment.Status = DKMConstants.StudentStatus_Rejected;
                    enrollment.StatusRemarks = officeUse.StatusRemarks!.Trim();
                }
                enrollment.UpdatedByUserId = decidedByUserId;
                enrollment.UpdatedDate = now;
                await StudentEnrollmentRules.SaveAsync(_db);
            }
            var result = await GetRegistration(id);
            result.Notice = notice;
            return result;
        }

        /// <summary>
        /// Students who submitted the registration form, for the registry's Registration Forms tab (null status = all).
        /// Forms waiting for approval come first, oldest first; the rest follow, newest first. Students the registry
        /// created without a form are not included.
        /// </summary>
        public async Task<IEnumerable<DKMStudentDTO>> GetAllRegistrations(string? status)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var query = DKMStudentQuery.Enrollments(_db).Where(e => e.RegistrationSubmittedDate != null);
                if (!string.IsNullOrEmpty(status))
                {
                    query = query.Where(e => e.Status == status);
                }
                var result = await DKMStudentQuery.ToDtos(_db, query);
                var waiting = result.Where(s => s.Status == DKMConstants.StudentStatus_Pending).OrderBy(s => s.RegistrationSubmittedDate);
                var decided = result.Where(s => s.Status != DKMConstants.StudentStatus_Pending).OrderByDescending(s => s.RegistrationSubmittedDate);
                return waiting.Concat(decided).ToList();
            }
        }

        public async Task<int> CountPendingRegistrations()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                return await DKMStudentQuery.Enrollments(_db)
                    .CountAsync(e => e.Status == DKMConstants.StudentStatus_Pending && e.RegistrationSubmittedDate != null);
            }
        }

        /// <summary>
        /// The one place the registration form's rules live: what is still missing or wrong, in the student's words.
        /// Empty when the form can be submitted. Used by SubmitRegistration and by the form page.
        /// </summary>
        public static List<string> RegistrationProblems(DKMStudentDTO r)
        {
            var problems = new List<string>();
            void Need(bool ok, string message) { if (!ok) problems.Add(message); }
            bool Has(string? value) => !string.IsNullOrWhiteSpace(value);

            Need(Has(r.PhotoFileName), "Please upload a passport-size photo.");
            Need(Has(r.ICCopyFileName), "Please upload a copy of your IC / passport.");
            Need(Has(r.Name), "Please enter your name.");
            Need(Has(r.NRIC), "Please enter your IC / passport number.");
            Need(r.DateOfBirth != null, "Please enter your date of birth.");
            Need(Has(r.Mobile), "Please enter your contact number.");
            Need(Has(r.Gender), "Please select your gender.");
            Need(Has(r.Address), "Please enter your address.");
            Need(r.Qualifications.Count <= DKMConstants.RegistrationMaxQualifications, $"Please list at most {DKMConstants.RegistrationMaxQualifications} academic qualifications.");
            Need(r.Qualifications.All(q => Has(q.SchoolName)), "Please enter the school / college for each academic qualification, or remove the empty row.");
            Need(Has(r.EmergencyName), "Please enter your parent / guardian's name.");
            Need(Has(r.EmergencyRelationship), "Please select your parent / guardian's relationship to you.");
            Need(Has(r.EmergencyMobile), "Please enter your parent / guardian's contact number.");
            Need(r.HasHealthCondition != null, "Please answer the health information question.");
            Need(r.HasHealthCondition != true || Has(r.HealthConditionDetails), "Please specify your health condition.");
            Need(r.Siblings.Count <= DKMConstants.RegistrationMaxSiblings, $"Please list at most {DKMConstants.RegistrationMaxSiblings} siblings.");
            Need(r.Siblings.All(s => Has(s.Name)), "Please enter the name of each sibling, or remove the empty row.");
            Need(Has(r.Sponsorship) && DKMConstants.Sponsorships_All.Contains(r.Sponsorship!), "Please select the payable party.");
            Need(r.Sponsorship != DKMConstants.Sponsorship_Partial || r.SponsoredAmountPerMonth != null, "Please enter the sponsored amount per month.");
            Need(r.Sponsorship != DKMConstants.Sponsorship_SelfPay || r.WantsFinancialAssistance != null, "Please answer whether you would like to apply for financial assistance.");
            Need(r.DeclarationAccepted, "Please read the terms and conditions and tick the declaration.");
            return problems;
        }

        // ----- Bulk import (Pages/SKMDKM/SKMDKMStudentImport.razor), the DKM version of TVET's student import -----

        /// <summary>
        /// Checks an import file's rows without saving anything: tidies each value (TidyImportRow) and fills each row's
        /// Problems. Create New (updateExisting false): every row must be a new DKM student, so its Student ID and login
        /// email must not be taken, and an IC number already in the TVET student list must belong to the same name (that
        /// person then gets the DKM enrollment). Update Existing: every row must match exactly one DKM student by Student
        /// ID, and only the columns in updateFields (DKMStudentImportRowDTO.UpdatableColumns) are checked. ImportNew and
        /// ImportUpdate run the same check again before saving.
        /// </summary>
        public async Task<List<DKMStudentImportRowDTO>> CheckImport(List<DKMStudentImportRowDTO> rows, bool updateExisting, IReadOnlyCollection<string> updateFields)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                await FindImportProblems(_db, rows, updateExisting, UpdatableFields(updateFields));
                return rows;
            }
        }

        /// <summary>
        /// Adds every row as a new DKM student, all or nothing. A blank Status means Active: the registry is adding
        /// students it has already accepted, so, as in Create, an Active student is approved by whoever imported them.
        /// A row whose IC number is already in the TVET student list gives that person the DKM enrollment.
        /// </summary>
        public async Task<int> ImportNew(List<DKMStudentImportRowDTO> rows, Guid userId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                await FindImportProblems(_db, rows, false, new HashSet<string>());
                EnsureImportHasNoProblems(rows);

                var programmes = await _db.SKMDKMProgrammes.Where(p => p.Module == SKMDKMConstants.Module_DKM)
                    .Select(p => new { p.Id, p.Name }).ToListAsync();
                var batches = await ImportBatches(_db);
                var now = DateTime.UtcNow.AddHours(8);
                foreach (var row in rows)
                {
                    var person = await StudentEnrollmentRules.FindPersonByNric(_db, row.NRIC);
                    if (person == null)
                    {
                        person = new TVETStudent { NRIC = row.NRIC!, Name = row.Name!, Mobile = row.Mobile!, CreatedByUserId = userId, CreatedDate = now };
                        _db.TVETStudents.Add(person);
                    }
                    person.Name = row.Name ?? person.Name;
                    person.Mobile = row.Mobile ?? person.Mobile;
                    person.PersonalEmail = row.PersonalEmail ?? person.PersonalEmail;
                    person.Gender = row.Gender ?? person.Gender;
                    person.Race = row.Race ?? person.Race;
                    person.Religion = row.Religion ?? person.Religion;
                    person.Address = row.Address ?? person.Address;
                    person.EmergencyName = row.EmergencyName ?? person.EmergencyName;
                    person.EmergencyRelationship = row.EmergencyRelationship ?? person.EmergencyRelationship;
                    person.EmergencyMobile = row.EmergencyMobile ?? person.EmergencyMobile;
                    person.DateOfBirth = DKMStudentImportRowDTO.ParseDate(row.DateOfBirth) ?? person.DateOfBirth;
                    person.Nationality = row.Nationality ?? person.Nationality;
                    person.Postcode = row.Postcode ?? person.Postcode;
                    person.State = row.State ?? person.State;
                    person.UpdatedByUserId = userId;
                    person.UpdatedDate = now;

                    var enrollment = person.Id == 0 ? null : await ReusableEnrollment(_db, person.Id, row.StudentNumber);
                    if (enrollment == null)
                    {
                        enrollment = new TVETEnrollment { CreatedByUserId = userId, CreatedDate = now };
                        AddEnrollment(_db, person, enrollment);
                    }
                    var status = row.Status ?? DKMConstants.StudentStatus_Active;
                    var isActive = status == DKMConstants.StudentStatus_Active;
                    enrollment.SKMDKMProgrammeId = programmes.First(p => p.Name == row.Programme).Id;
                    enrollment.EduEmail = row.EduEmail;
                    enrollment.CompanyId = batches[row.BatchName!].Id;
                    enrollment.Sponsorship = row.Sponsorship ?? enrollment.Sponsorship;
                    enrollment.IntakeYear = int.TryParse(row.IntakeYear, out var intakeYear) ? intakeYear : enrollment.IntakeYear;
                    enrollment.IntakeMonth = row.IntakeMonth ?? enrollment.IntakeMonth;
                    enrollment.StudentNumber = row.StudentNumber;
                    enrollment.StudentBadge = row.StudentBadge;
                    enrollment.Status = status;
                    enrollment.ApprovedByUserId = isActive ? userId : null;
                    enrollment.ApprovedDate = isActive ? now : null;
                    enrollment.UpdatedByUserId = userId;
                    enrollment.UpdatedDate = now;
                    await StudentEnrollmentRules.GraduateOtherActive(_db, enrollment, userId);
                }
                await StudentEnrollmentRules.SaveAsync(_db);
                return rows.Count;
            }
        }

        /// <summary>
        /// Updates the ticked columns (any of DKMStudentImportRowDTO.UpdatableColumns) of the student each row matches by
        /// Student ID, all or nothing, like TVET's "Update Existing". A blank cell leaves that field as it is, so a file
        /// only needs the Student ID and the columns being changed. As in Update, the first time a student becomes
        /// Active is their approval, and their other Active enrollment is graduated.
        /// </summary>
        public async Task<int> ImportUpdate(List<DKMStudentImportRowDTO> rows, IReadOnlyCollection<string> updateFields, Guid userId)
        {
            var fields = UpdatableFields(updateFields);
            if (!fields.Any())
            {
                throw new InvalidOperationException("Please select at least one field to update.");
            }

            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                await FindImportProblems(_db, rows, true, fields);
                EnsureImportHasNoProblems(rows);

                var keys = rows.Select(r => ImportKey(r.StudentNumber)).ToList();
                var enrollments = await DKMStudentQuery.Enrollments(_db)
                    .Where(e => e.StudentNumber != null && keys.Contains(e.StudentNumber.Trim().ToLower()))
                    .ToListAsync();
                var personIds = enrollments.Select(e => e.TVETStudentId).ToList();
                var people = await _db.TVETStudents.Where(p => personIds.Contains(p.Id)).ToListAsync();
                var programmes = await _db.SKMDKMProgrammes.Where(p => p.Module == SKMDKMConstants.Module_DKM)
                    .Select(p => new { p.Id, p.Name }).ToListAsync();
                var batches = await ImportBatches(_db);

                var now = DateTime.UtcNow.AddHours(8);
                foreach (var row in rows)
                {
                    var enrollment = enrollments.Single(e => ImportKey(e.StudentNumber) == ImportKey(row.StudentNumber));
                    var person = people.Single(p => p.Id == enrollment.TVETStudentId);
                    void Set(string field, string? value, Action<string> apply)
                    {
                        if (fields.Contains(field) && value != null)
                        {
                            apply(value);
                        }
                    }

                    Set(nameof(row.Name), row.Name, v => person.Name = v);
                    Set(nameof(row.NRIC), row.NRIC, v => person.NRIC = v);
                    Set(nameof(row.Mobile), row.Mobile, v => person.Mobile = v);
                    Set(nameof(row.PersonalEmail), row.PersonalEmail, v => person.PersonalEmail = v);
                    Set(nameof(row.Gender), row.Gender, v => person.Gender = v);
                    Set(nameof(row.Race), row.Race, v => person.Race = v);
                    Set(nameof(row.Religion), row.Religion, v => person.Religion = v);
                    Set(nameof(row.Address), row.Address, v => person.Address = v);
                    Set(nameof(row.EmergencyName), row.EmergencyName, v => person.EmergencyName = v);
                    Set(nameof(row.EmergencyRelationship), row.EmergencyRelationship, v => person.EmergencyRelationship = v);
                    Set(nameof(row.EmergencyMobile), row.EmergencyMobile, v => person.EmergencyMobile = v);
                    Set(nameof(row.DateOfBirth), row.DateOfBirth, v => person.DateOfBirth = DKMStudentImportRowDTO.ParseDate(v));
                    Set(nameof(row.Nationality), row.Nationality, v => person.Nationality = v);
                    Set(nameof(row.Postcode), row.Postcode, v => person.Postcode = v);
                    Set(nameof(row.State), row.State, v => person.State = v);
                    Set(nameof(row.EduEmail), row.EduEmail, v => enrollment.EduEmail = v);
                    Set(nameof(row.BatchName), row.BatchName, v => enrollment.CompanyId = batches[v].Id);
                    Set(nameof(row.Sponsorship), row.Sponsorship, v => enrollment.Sponsorship = v);
                    Set(nameof(row.IntakeYear), row.IntakeYear, v => enrollment.IntakeYear = int.Parse(v));
                    Set(nameof(row.IntakeMonth), row.IntakeMonth, v => enrollment.IntakeMonth = v);
                    Set(nameof(row.Programme), row.Programme, v => enrollment.SKMDKMProgrammeId = programmes.First(p => p.Name == v).Id);
                    Set(nameof(row.StudentBadge), row.StudentBadge, v => enrollment.StudentBadge = v);
                    Set(nameof(row.Status), row.Status, v =>
                    {
                        if (enrollment.Status != DKMConstants.StudentStatus_Active
                            && v == DKMConstants.StudentStatus_Active
                            && enrollment.ApprovedDate == null)
                        {
                            enrollment.ApprovedByUserId = userId;
                            enrollment.ApprovedDate = now;
                        }
                        enrollment.Status = v;
                    });
                    person.UpdatedByUserId = userId;
                    person.UpdatedDate = now;
                    enrollment.UpdatedByUserId = userId;
                    enrollment.UpdatedDate = now;
                    await StudentEnrollmentRules.GraduateOtherActive(_db, enrollment, userId);
                }
                await StudentEnrollmentRules.SaveAsync(_db);
                return rows.Count;
            }
        }

        /// <summary>
        /// Tidies an import row the way TVET's import does: trims every value (blank = null), puts back the leading 0
        /// Excel drops from phone numbers and 12-digit ICs typed as numbers, and spells Gender, Programme and Status the
        /// way they are stored ("L" / "lelaki" = Male, "active" = Active). A value it doesn't recognise is left as it is
        /// for ImportRowProblems to report.
        /// </summary>
        public static void TidyImportRow(DKMStudentImportRowDTO r, IReadOnlyCollection<string> programmeNames)
        {
            static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
            static string? Spelled(string? value, IEnumerable<string> allowed) =>
                allowed.FirstOrDefault(a => string.Equals(a, value, StringComparison.OrdinalIgnoreCase)) ?? value;

            r.Name = Clean(r.Name);
            r.NRIC = Clean(r.NRIC);
            if (r.NRIC != null && r.NRIC.Length == 11 && r.NRIC.All(char.IsDigit))
            {
                r.NRIC = "0" + r.NRIC;   // 050101070123 typed as a number becomes 50101070123
            }
            r.Mobile = WithLeadingZero(Clean(r.Mobile));
            r.PersonalEmail = Clean(r.PersonalEmail);
            r.Gender = Clean(r.Gender)?.ToLower() switch
            {
                "male" or "m" or "l" or "lelaki" => DKMConstants.Gender_Male,
                "female" or "f" or "p" or "perempuan" => DKMConstants.Gender_Female,
                _ => Clean(r.Gender)
            };
            r.Race = Clean(r.Race);
            r.Religion = Clean(r.Religion);
            r.Address = Clean(r.Address);
            r.EmergencyName = Clean(r.EmergencyName);
            r.EmergencyRelationship = Clean(r.EmergencyRelationship);
            r.EmergencyMobile = WithLeadingZero(Clean(r.EmergencyMobile));
            r.EduEmail = Clean(r.EduEmail);
            r.BatchName = Clean(r.BatchName);
            r.Programme = Spelled(Clean(r.Programme), programmeNames);
            r.StudentNumber = Clean(r.StudentNumber);
            r.StudentBadge = Clean(r.StudentBadge);
            r.Status = Spelled(Clean(r.Status), DKMConstants.StudentStatuses_All);

            var dateOfBirth = DKMStudentImportRowDTO.ParseDate(Clean(r.DateOfBirth));
            r.DateOfBirth = dateOfBirth?.ToString("dd/MM/yyyy") ?? Clean(r.DateOfBirth);
            r.Nationality = Clean(r.Nationality);
            r.Postcode = Clean(r.Postcode);
            r.State = Clean(r.State);
            // The payable party as stored, also when the form's label is typed ("Self Pay" = Self-Funded)
            r.Sponsorship = DKMConstants.Sponsorships_All.FirstOrDefault(s => string.Equals(DKMConstants.SponsorshipLabel(s), Clean(r.Sponsorship), StringComparison.OrdinalIgnoreCase))
                            ?? Spelled(Clean(r.Sponsorship), DKMConstants.Sponsorships_All);
            r.IntakeYear = Clean(r.IntakeYear);
            r.IntakeMonth = Spelled(Clean(r.IntakeMonth), DKMStudentImportRowDTO.Months);
            if (r.IntakeMonth != null && r.IntakeMonth.Length == 3)
            {
                r.IntakeMonth = DKMStudentImportRowDTO.Months.FirstOrDefault(m => m.StartsWith(r.IntakeMonth, StringComparison.OrdinalIgnoreCase)) ?? r.IntakeMonth;   // Apr = April
            }
        }

        /// <summary>
        /// What is wrong with one tidied import row on its own, in the registry's words. Create New needs the template's
        /// starred columns (DKMStudentImportRowDTO.TemplateColumns); only a Pending student may come without a Student ID.
        /// The Intake must be an active batch of the programme, which CheckImport checks. Update Existing needs the
        /// Student ID and checks only the columns in updateFields, where a blank cell is fine because it changes nothing.
        /// Problems that need the database or the other rows are added by CheckImport. programmeNames are the active DKM
        /// programmes (SKMDKMProgrammes).
        /// </summary>
        public static List<string> ImportRowProblems(DKMStudentImportRowDTO r, bool updateExisting, IReadOnlyCollection<string> updateFields, IReadOnlyCollection<string> programmeNames)
        {
            var problems = new List<string>();
            void Need(bool ok, string message) { if (!ok) problems.Add(message); }
            bool Has(string? value) => !string.IsNullOrWhiteSpace(value);
            bool Checks(string field) => !updateExisting || updateFields.Contains(field);

            // A Pending student (an applicant) gets their Student ID when the registry approves them.
            Need(Has(r.StudentNumber) || (!updateExisting && r.Status == DKMConstants.StudentStatus_Pending),
                 updateExisting ? "Student ID is required." : "Student ID is required (it can only be blank for a Pending student).");
            if (!updateExisting)
            {
                Need(Has(r.Name), "Full Name is required.");
                Need(Has(r.NRIC), "IC / Passport Number is required.");
                Need(Has(r.Mobile), "Phone Number is required.");
                Need(Has(r.EduEmail), $"Login Email is required: it is the student's {DKMConstants.EduEmailDomain} login email.");
                Need(Has(r.BatchName), "Batch is required.");
                Need(Has(r.Programme), "Programme is required.");
            }
            if (Checks(nameof(r.EduEmail)))
            {
                Need(!Has(r.EduEmail) || IsEduEmail(r.EduEmail!), $"Login Email must be the student's {DKMConstants.EduEmailDomain} login email.");
            }
            if (Checks(nameof(r.DateOfBirth)))
            {
                Need(!Has(r.DateOfBirth) || DKMStudentImportRowDTO.ParseDate(r.DateOfBirth) != null, "Date of Birth must be a date written as dd/mm/yyyy.");
            }
            if (Checks(nameof(r.Sponsorship)))
            {
                Need(r.Sponsorship == null || DKMConstants.Sponsorships_All.Contains(r.Sponsorship),
                     $"Payable Party must be one of {string.Join(", ", DKMConstants.Sponsorships_All)}.");
            }
            if (Checks(nameof(r.IntakeYear)))
            {
                Need(r.IntakeYear == null || (int.TryParse(r.IntakeYear, out var year) && year >= 2000 && year <= 2100), "Intake Year must be a year such as 2026.");
            }
            if (Checks(nameof(r.IntakeMonth)))
            {
                Need(r.IntakeMonth == null || DKMStudentImportRowDTO.Months.Contains(r.IntakeMonth), "Intake Month must be a month such as April.");
            }
            if (Checks(nameof(r.PersonalEmail)))
            {
                Need(!Has(r.PersonalEmail) || new EmailAddressAttribute().IsValid(r.PersonalEmail), "Personal Email is not a valid email address.");
            }
            if (Checks(nameof(r.Gender)))
            {
                Need(r.Gender == null || DKMConstants.Genders_All.Contains(r.Gender), $"Gender must be {string.Join(" or ", DKMConstants.Genders_All)}.");
            }
            if (Checks(nameof(r.Programme)))
            {
                Need(!Has(r.Programme) || programmeNames.Contains(r.Programme!), programmeNames.Any()
                    ? $"Programme must be {string.Join(" or ", programmeNames)}."
                    : "Programme: no DKM programme has been set up yet. Add one in the Programme tab first.");
            }
            if (Checks(nameof(r.StudentBadge)))
            {
                Need(r.StudentBadge == null || r.StudentBadge.Length >= DKMConstants.StudentBadgeMinLength,
                    $"Student Badge must have at least {DKMConstants.StudentBadgeMinLength} characters." +
                    (r.StudentBadge != null && r.StudentBadge.All(char.IsDigit)
                        ? " If it starts with 0, Excel may have dropped the 0: format the cell as Text and type it again."
                        : ""));
            }
            if (Checks(nameof(r.Status)))
            {
                Need(r.Status == null || DKMConstants.StudentStatuses_All.Contains(r.Status),
                    $"Status must be one of {string.Join(", ", DKMConstants.StudentStatuses_All)}.");
            }
            return problems;
        }

        private static async Task FindImportProblems(ApplicationDbContext _db, List<DKMStudentImportRowDTO> rows, bool updateExisting, HashSet<string> updateFields)
        {
            var programmeNames = await ActiveProgrammeNames(_db);
            var batches = await ImportBatches(_db);
            foreach (var row in rows)
            {
                TidyImportRow(row, programmeNames);
                row.Problems = ImportRowProblems(row, updateExisting, updateFields, programmeNames);

                // The intake as named in the Intake tab: an active batch of the row's DKM programme
                if (row.BatchName != null && (!updateExisting || updateFields.Contains(nameof(row.BatchName))))
                {
                    // A name without its year ("ADI DKM B6", as before 2026-10-28) is that batch while only one year has it.
                    var sameNumber = batches.ContainsKey(row.BatchName) ? new List<(int Id, string Name, string Programme)>()
                        : batches.Values.Where(b => string.Equals(TVETBatchRepository.NameWithoutYear(b.Name), row.BatchName, StringComparison.OrdinalIgnoreCase)).ToList();
                    if (sameNumber.Count > 1)
                    {
                        row.Problems.Add($"Batch \"{row.BatchName}\" is in more than one year. Write it with its year: {string.Join(" or ", sameNumber.Select(b => b.Name).OrderBy(n => n))}.");
                    }
                    else if (!batches.TryGetValue(sameNumber.Count == 1 ? sameNumber[0].Name : row.BatchName, out var batch))
                    {
                        row.Problems.Add($"Batch \"{row.BatchName}\" is not an active DKM batch. Add it in the Batch tab first, or check the spelling.");
                    }
                    else if (row.Programme != null && programmeNames.Contains(row.Programme) && batch.Programme != row.Programme)
                    {
                        row.Problems.Add($"Batch \"{batch.Name}\" is a batch of {batch.Programme}, not of {row.Programme}.");
                    }
                    else
                    {
                        row.BatchName = batch.Name;
                    }
                }
            }

            // The login email and IC belong to one student only, so they are checked whenever they are being saved.
            var checksEmail = !updateExisting || updateFields.Contains(nameof(DKMStudentImportRowDTO.EduEmail));
            var checksNric = !updateExisting || updateFields.Contains(nameof(DKMStudentImportRowDTO.NRIC));

            // The same student twice in one file.
            MarkRepeatedRows(rows, r => ImportKey(r.StudentNumber), "Student ID");
            if (checksEmail)
            {
                MarkRepeatedRows(rows, r => ImportKey(r.EduEmail), "Login Email");
            }
            if (checksNric)
            {
                MarkRepeatedRows(rows, r => NricKey(r.NRIC), "IC Number");
            }

            var numbers = rows.Select(r => ImportKey(r.StudentNumber)).Where(k => k != null).Distinct().ToList();
            var withNumbers = await DKMStudentQuery.Enrollments(_db)
                .Where(e => e.StudentNumber != null && numbers.Contains(e.StudentNumber.Trim().ToLower()))
                .Select(e => new { e.Id, e.TVETStudentId, e.StudentNumber, e.Status, e.RegistrationSubmittedDate })
                .ToListAsync();

            // A login email is unique across every enrollment, DKM, DKM and TVET.
            var emails = checksEmail ? rows.Select(r => ImportKey(r.EduEmail)).Where(k => k != null).Distinct().ToList() : new List<string?>();
            var takenEmails = await _db.TVETEnrollments
                .Where(e => e.EduEmail != null && emails.Contains(e.EduEmail.Trim().ToLower()))
                .Select(e => new { e.Id, e.EduEmail })
                .ToListAsync();

            // People in the TVET student list with these IC numbers, and whether they already have a DKM enrollment.
            var nrics = checksNric ? rows.Select(r => NricKey(r.NRIC)).Where(k => k != null).Distinct().ToList() : new List<string?>();
            var people = await _db.TVETStudents
                .Where(p => nrics.Contains(p.NRIC.Replace("-", "").Replace(" ", "").ToLower()))
                .Select(p => new { p.Id, p.NRIC, p.Name })
                .ToListAsync();
            var peopleIds = people.Select(p => p.Id).ToList();
            var peopleInDKM = await DKMStudentQuery.Enrollments(_db)
                .Where(e => peopleIds.Contains(e.TVETStudentId)
                         && (e.Status == DKMConstants.StudentStatus_Active || e.Status == DKMConstants.StudentStatus_Pending))
                .Select(e => e.TVETStudentId)
                .ToListAsync();

            if (updateExisting)
            {
                foreach (var row in rows.Where(r => r.StudentNumber != null))
                {
                    var matches = withNumbers.Where(s => ImportKey(s.StudentNumber) == ImportKey(row.StudentNumber)).ToList();
                    if (matches.Count == 0)
                    {
                        row.Problems.Add($"No DKM student has the Student ID {row.StudentNumber}.");
                        continue;
                    }
                    if (matches.Count > 1)
                    {
                        row.Problems.Add($"{matches.Count} DKM students have the Student ID {row.StudentNumber}. Edit them one by one in the Students tab instead.");
                        continue;
                    }

                    var match = matches[0];
                    if (updateFields.Contains(nameof(row.Status)) && row.Status != null && row.Status != match.Status
                        && match.Status == DKMConstants.StudentStatus_Pending && match.RegistrationSubmittedDate != null)
                    {
                        // A submitted registration form is only decided in DecideRegistration.
                        row.Problems.Add("This student's registration form is waiting for approval. Approve or reject it in Registration Forms instead.");
                    }
                    if (row.EduEmail != null && takenEmails.Any(e => e.Id != match.Id && ImportKey(e.EduEmail) == ImportKey(row.EduEmail)))
                    {
                        row.Problems.Add($"Another student already uses the login email {row.EduEmail}.");
                    }
                    if (row.NRIC != null && people.Any(p => p.Id != match.TVETStudentId && NricKey(p.NRIC) == NricKey(row.NRIC)))
                    {
                        row.Problems.Add($"Another person in the TVET student list has the IC number {row.NRIC}.");
                    }
                }
                return;
            }

            foreach (var row in rows)
            {
                if (row.StudentNumber != null && withNumbers.Any(s => ImportKey(s.StudentNumber) == ImportKey(row.StudentNumber)))
                {
                    row.Problems.Add($"A DKM student with the Student ID {row.StudentNumber} already exists. Use Update Existing to change them.");
                }
                if (row.EduEmail != null && takenEmails.Any(e => ImportKey(e.EduEmail) == ImportKey(row.EduEmail)))
                {
                    row.Problems.Add($"Another student already uses the login email {row.EduEmail}.");
                }
                if (row.NRIC != null)
                {
                    var sameIc = people.Where(p => NricKey(p.NRIC) == NricKey(row.NRIC)).ToList();
                    if (sameIc.Count > 1)
                    {
                        row.Problems.Add($"{sameIc.Count} people in the TVET student list share the IC number {row.NRIC}. Ask the registry to correct it first.");
                    }
                    else if (sameIc.Count == 1 && StudentEnrollmentRules.NameKey(sameIc[0].Name) != StudentEnrollmentRules.NameKey(row.Name))
                    {
                        row.Problems.Add($"The IC number {row.NRIC} already belongs to {sameIc[0].Name} in the TVET student list. Check the IC number.");
                    }
                    else if (sameIc.Count == 1 && peopleInDKM.Contains(sameIc[0].Id))
                    {
                        row.Problems.Add($"A DKM student with the IC number {row.NRIC} already exists.");
                    }
                }
            }
        }

        // The active batches (Intake tab) of the DKM programmes by name, with their programme's name. A row's Intake is the
        // student's batch, which also puts them on that batch's TVET class rosters; classes are filled on the class page.
        private static async Task<Dictionary<string, (int Id, string Name, string Programme)>> ImportBatches(ApplicationDbContext _db)
        {
            var batches = await (from b in _db.TVETCompanies
                                 join p in _db.SKMDKMProgrammes on b.SKMDKMProgrammeId equals (int?)p.Id
                                 where b.IsActive && p.Module == SKMDKMConstants.Module_DKM
                                 select new { b.Id, b.Name, Programme = p.Name })
                                .ToListAsync();
            return batches
                .GroupBy(b => b.Name.Trim(), StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => (g.First().Id, g.Key, g.First().Programme), StringComparer.OrdinalIgnoreCase);
        }

        // Only names of columns "Update Existing" can change; Student ID and anything unknown are ignored.
        private static HashSet<string> UpdatableFields(IEnumerable<string>? fields) =>
            (fields ?? Enumerable.Empty<string>())
                .Where(f => DKMStudentImportRowDTO.UpdatableColumns.Any(c => c.Field == f))
                .ToHashSet();

        // Adds a problem to every row whose key (when it has one) is on more than one row.
        private static void MarkRepeatedRows(List<DKMStudentImportRowDTO> rows, Func<DKMStudentImportRowDTO, string?> key, string column)
        {
            foreach (var group in rows.Where(r => key(r) != null).GroupBy(r => key(r)!).Where(g => g.Count() > 1))
            {
                var rowNumbers = string.Join(", ", group.Select(r => r.RowNumber));
                foreach (var row in group)
                {
                    row.Problems.Add($"The same {column} is on rows {rowNumbers}.");
                }
            }
        }

        private static void EnsureImportHasNoProblems(List<DKMStudentImportRowDTO> rows)
        {
            if (!rows.Any())
            {
                throw new InvalidOperationException("The file has no student rows.");
            }
            var withProblems = rows.Count(r => r.HasProblems);
            if (withProblems > 0)
            {
                throw new InvalidOperationException($"{withProblems} row(s) have problems, so nothing was imported. Fix them in the file and choose it again.");
            }
        }

        // Student IDs and emails are matched ignoring case and surrounding spaces; ICs also ignoring dashes and spaces.
        private static string? ImportKey(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim().ToLower();
        private static string? NricKey(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Replace("-", "").Replace(" ", "").ToLower();

        private static bool IsEduEmail(string email) =>
            new EmailAddressAttribute().IsValid(email) && email.EndsWith(DKMConstants.EduEmailDomain, StringComparison.OrdinalIgnoreCase);

        // A Malaysian number typed as a number loses its leading 0 (0123456789 becomes 123456789). Numbers that start
        // with 0, + or the 60 country code are kept as they are.
        private static string? WithLeadingZero(string? phone)
        {
            if (phone == null)
            {
                return null;
            }
            var digits = new string(phone.Where(c => c != '-' && c != ' ').ToArray());
            return digits.Length > 0 && digits.All(char.IsDigit) && digits[0] != '0' && !digits.StartsWith("60") ? "0" + phone : phone;
        }

        // Adds the enrollment to an existing person, or to a new one that is saved in the same SaveChanges.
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

        // The person's enrollment that already is this DKM enrollment in the TVET list: same student number and no SKM / DKM
        // programme yet (for example their TVET ADI row).
        private static async Task<TVETEnrollment?> ReusableEnrollment(ApplicationDbContext _db, int personId, string? studentNumber)
        {
            var number = studentNumber?.Trim();
            if (string.IsNullOrEmpty(number))
            {
                return null;
            }
            return await _db.TVETEnrollments.FirstOrDefaultAsync(e => e.TVETStudentId == personId && e.SKMDKMProgrammeId == null && e.StudentNumber == number);
        }

        // The DKM programme with this name (SKMDKMProgrammes), active or retired.
        private static async Task<int> ProgrammeId(ApplicationDbContext _db, string? programmeName)
        {
            var name = programmeName?.Trim();
            var id = await _db.SKMDKMProgrammes
                .Where(p => p.Module == SKMDKMConstants.Module_DKM && p.Name == name)
                .Select(p => (int?)p.Id)
                .FirstOrDefaultAsync();
            return id ?? throw new InvalidOperationException("Please select a DKM programme.");
        }

        // The leave quota of the programme's students who have no quota of their own (SKMDKMAttendancePolicy).
        private static async Task<double> ProgrammeLeaveQuota(ApplicationDbContext _db, int? programmeId)
        {
            var quota = await _db.SKMDKMProgrammes.Where(p => p.Id == programmeId).Select(p => p.LeaveQuota).FirstOrDefaultAsync();
            return Services.SKMDKMAttendancePolicy.ProgrammeLeaveQuota(quota, SKMDKMConstants.Module_DKM);
        }

        // An intake given to a student must be an active batch of their programme (SKM / DKM > Intake). The intake they
        // already have is kept as it is, so a student from an older cohort can still be edited.
        private static async Task EnsureBatchFits(ApplicationDbContext _db, int? batchId, int? programmeId, int? currentBatchId)
        {
            if (batchId == null || batchId == currentBatchId)
            {
                return;
            }
            if (!await _db.TVETCompanies.AnyAsync(b => b.Id == batchId && b.IsActive && b.SKMDKMProgrammeId == programmeId))
            {
                throw new InvalidOperationException("Please choose an active batch of the student's programme (SKM / DKM > Batch).");
            }
        }

        // EduEmail links an enrollment to its login, so no two enrollments (of any programme) may share one.
        private static async Task EnsureEduEmailIsUnique(ApplicationDbContext _db, string eduEmail, int excludeId)
        {
            var email = eduEmail.ToLower();
            var exists = await _db.TVETEnrollments.AnyAsync(e => e.EduEmail != null && e.EduEmail.ToLower() == email && e.Id != excludeId);
            if (exists)
            {
                throw new InvalidOperationException($"Another student already uses the email {eduEmail}.");
            }
        }

        // A blank badge is no badge; otherwise it has at least StudentBadgeMinLength characters, as in the import.
        private static string? CheckedStudentBadge(string? badge)
        {
            if (string.IsNullOrWhiteSpace(badge))
            {
                return null;
            }
            badge = badge.Trim();
            if (badge.Length < DKMConstants.StudentBadgeMinLength)
            {
                throw new InvalidOperationException($"The student badge must have at least {DKMConstants.StudentBadgeMinLength} characters.");
            }
            return badge;
        }
    }
}
