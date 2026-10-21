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
using System.Threading.Tasks;

namespace CMS_Business.Repository
{
    public class DKMStudentRepository : IDKMStudentRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;

        public DKMStudentRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<DKMStudentDTO> Create(DKMStudentDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                objDTO.EduEmail = objDTO.EduEmail.Trim();
                await EnsureEduEmailIsUnique(_db, objDTO.EduEmail, 0);
                objDTO.StudentBadge = CheckedStudentBadge(objDTO.StudentBadge);

                var obj = _mapper.Map<DKMStudentDTO, DKMStudent>(objDTO);
                obj.CreatedDate = DateTime.UtcNow.AddHours(8);
                if (obj.Status == DKMConstants.StudentStatus_Active)
                {
                    obj.ApprovedByUserId = obj.CreatedByUserId;
                    obj.ApprovedDate = DateTime.UtcNow.AddHours(8);
                }
                var addedObj = _db.DKMStudents.Add(obj);
                await _db.SaveChangesAsync();

                return _mapper.Map<DKMStudent, DKMStudentDTO>(addedObj.Entity);
            }
        }

        public async Task<DKMStudentDTO> Update(DKMStudentDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.DKMStudents.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objDTO.EduEmail = objDTO.EduEmail.Trim();
                    await EnsureEduEmailIsUnique(_db, objDTO.EduEmail, objDTO.Id);
                    objDTO.StudentBadge = CheckedStudentBadge(objDTO.StudentBadge);

                    // First time a student becomes Active is their approval.
                    if (objFromDb.Status != DKMConstants.StudentStatus_Active
                        && objDTO.Status == DKMConstants.StudentStatus_Active
                        && objFromDb.ApprovedDate == null)
                    {
                        objFromDb.ApprovedByUserId = objDTO.UpdatedByUserId;
                        objFromDb.ApprovedDate = DateTime.UtcNow.AddHours(8);
                    }

                    // Copy every editable field. A field missing here is silently never saved.
                    objFromDb.Name = objDTO.Name;
                    objFromDb.StudentNumber = objDTO.StudentNumber;
                    objFromDb.StudentBadge = objDTO.StudentBadge;
                    objFromDb.NRIC = objDTO.NRIC;
                    objFromDb.DateOfBirth = objDTO.DateOfBirth;
                    objFromDb.Mobile = objDTO.Mobile;
                    objFromDb.Gender = objDTO.Gender;
                    objFromDb.Nationality = objDTO.Nationality;
                    objFromDb.Race = objDTO.Race;
                    objFromDb.Religion = objDTO.Religion;
                    objFromDb.Address = objDTO.Address;
                    objFromDb.Postcode = objDTO.Postcode;
                    objFromDb.State = objDTO.State;
                    objFromDb.PersonalEmail = objDTO.PersonalEmail;
                    objFromDb.EduEmail = objDTO.EduEmail;
                    objFromDb.Programme = objDTO.Programme;
                    objFromDb.IntakeYear = objDTO.IntakeYear;
                    objFromDb.IntakeMonth = objDTO.IntakeMonth;
                    objFromDb.DKMClassId = objDTO.DKMClassId;
                    objFromDb.Status = objDTO.Status;
                    objFromDb.StatusRemarks = objDTO.StatusRemarks;
                    objFromDb.LeaveQuota = objDTO.LeaveQuota;
                    objFromDb.Company = objDTO.Company;
                    objFromDb.Position = objDTO.Position;
                    objFromDb.Department = objDTO.Department;
                    objFromDb.Sponsorship = objDTO.Sponsorship;
                    objFromDb.SponsorDetail = objDTO.SponsorDetail;
                    objFromDb.EmergencyName = objDTO.EmergencyName;
                    objFromDb.EmergencyRelationship = objDTO.EmergencyRelationship;
                    objFromDb.EmergencyMobile = objDTO.EmergencyMobile;
                    objFromDb.EmergencyEmail = objDTO.EmergencyEmail;
                    objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;
                    objFromDb.UpdatedDate = DateTime.UtcNow.AddHours(8);

                    _db.DKMStudents.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<DKMStudent, DKMStudentDTO>(objFromDb);
                }
                return objDTO;
            }
        }

        public async Task<DKMStudentDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var result = await QueryWithClassName(_db, _db.DKMStudents.Where(u => u.Id == id));
                return result.FirstOrDefault() ?? new DKMStudentDTO();
            }
        }

        public async Task<IEnumerable<DKMStudentDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                return await QueryWithClassName(_db, _db.DKMStudents);
            }
        }

        // Active students of one class (the attendance roster).
        public async Task<IEnumerable<DKMStudentDTO>> GetAllByClassId(int dkmClassId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                return await QueryWithClassName(_db, _db.DKMStudents
                    .Where(s => s.DKMClassId == dkmClassId && s.Status == DKMConstants.StudentStatus_Active));
            }
        }

        // Every student (any status) in the classes this instructor teaches.
        public async Task<IEnumerable<DKMStudentDTO>> GetAllByInstructor(Guid instructorId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var classIds = await _db.DKMClasses.Where(c => c.InstructorId == instructorId).Select(c => c.Id).ToListAsync();
                return await QueryWithClassName(_db, _db.DKMStudents
                    .Where(s => s.DKMClassId != null && classIds.Contains(s.DKMClassId.Value)));
            }
        }

        // Only students still in the programme (Active or Pending) move in or out of a class; a student who has left
        // (Rejected, Graduated, Withdraw, Terminate) keeps the class they were in.
        public static bool CanChangeClass(string? status) =>
            status == DKMConstants.StudentStatus_Active || status == DKMConstants.StudentStatus_Pending;

        // The class page's Student List: each listed student who is ticked joins the class (leaving any other class), and
        // each listed student of this class who isn't ticked leaves it. Students who weren't listed are never touched.
        // Nothing is saved if any change is refused.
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
                var students = await _db.DKMStudents.Where(s => listed.Contains(s.Id)).ToListAsync();
                var changed = 0;
                foreach (var student in students.Where(s => CanChangeClass(s.Status)))
                {
                    int? newClassId = selectedStudentIds.Contains(student.Id) ? dkmClassId
                                    : student.DKMClassId == dkmClassId ? null
                                    : student.DKMClassId;
                    if (newClassId == student.DKMClassId)
                    {
                        continue;
                    }
                    if (newClassId == dkmClassId && !dkmClass.IsActive)
                    {
                        throw new InvalidOperationException("This class is inactive, so students can't join it.");
                    }

                    student.DKMClassId = newClassId;
                    student.UpdatedByUserId = userId;
                    student.UpdatedDate = DateTime.UtcNow.AddHours(8);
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
                var student = await _db.DKMStudents.FirstOrDefaultAsync(s => s.Id == dkmStudentId);
                if (student == null)
                {
                    throw new InvalidOperationException("Student not found.");
                }

                var fieldIds = fieldIdToValue.Keys.ToList();
                if (!fieldIds.Any())
                {
                    return;
                }
                var programme = await _db.SKMDKMProgrammes.FirstOrDefaultAsync(p => p.Module == SKMDKMConstants.Module_DKM && p.Name == student.Programme);
                var fields = await _db.SKMDKMProgrammeCustomFields.Where(f => fieldIds.Contains(f.Id)).ToListAsync();
                if (programme == null || fields.Count != fieldIds.Count || fields.Any(f => f.SKMDKMProgrammeId != programme.Id))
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

        // Exact match only (never "contains"), so one student can't resolve to another student's record.
        public async Task<DKMStudentDTO> GetByEduEmail(string eduEmail)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                if (string.IsNullOrWhiteSpace(eduEmail))
                {
                    return new DKMStudentDTO();
                }
                var email = eduEmail.Trim().ToLower();
                var result = await QueryWithClassName(_db, _db.DKMStudents.Where(s => s.EduEmail.ToLower() == email));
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
                var qualifications = await _db.DKMStudentQualifications.Where(q => q.DKMStudentId == id).OrderBy(q => q.Id).ToListAsync();
                var siblings = await _db.DKMStudentSiblings.Where(s => s.DKMStudentId == id).OrderBy(s => s.Id).ToListAsync();
                dto.Qualifications = _mapper.Map<List<DKMStudentQualification>, List<DKMStudentQualificationDTO>>(qualifications);
                dto.Siblings = _mapper.Map<List<DKMStudentSibling>, List<DKMStudentSiblingDTO>>(siblings);
                return dto;
            }
        }

        /// <summary>
        /// The student submits (or, after a rejection, resubmits) their registration form. The record is found by the
        /// login email, never by an id from the page, and always ends up Pending for the DKM registry to decide.
        /// Only a new, Pending or Rejected registration can be submitted; an approved student asks the registry instead.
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

            int studentId;
            using (ApplicationDbContext _db = _context.CreateDbContext())
            {
                var now = DateTime.UtcNow.AddHours(8);
                var lowerEmail = email.ToLower();
                var objFromDb = await _db.DKMStudents.FirstOrDefaultAsync(s => s.EduEmail.ToLower() == lowerEmail);
                if (objFromDb == null)
                {
                    objFromDb = new DKMStudent
                    {
                        EduEmail = email,
                        LeaveQuota = DKMConstants.DefaultLeaveQuota,
                        CreatedByUserId = userId,
                        CreatedDate = now
                    };
                    _db.DKMStudents.Add(objFromDb);
                }
                else if (objFromDb.Status != DKMConstants.StudentStatus_Pending && objFromDb.Status != DKMConstants.StudentStatus_Rejected)
                {
                    throw new InvalidOperationException($"Your registration is already {objFromDb.Status.ToLower()}. Please contact the DKM registry to change your details.");
                }

                var programme = RegistrationProgramme(objDTO.Programme, await ActiveProgrammeNames(_db));
                CopyRegistrationFields(objDTO, objFromDb);
                objFromDb.Programme = programme;
                objFromDb.Status = DKMConstants.StudentStatus_Pending;
                objFromDb.StatusRemarks = null;   // a rejection reason no longer applies once the form is resubmitted
                objFromDb.RegistrationSubmittedDate = now;
                objFromDb.DeclarationDate = now;
                objFromDb.UpdatedByUserId = userId;
                objFromDb.UpdatedDate = now;
                await _db.SaveChangesAsync();
                studentId = objFromDb.Id;

                // Sections 2 and 6 are replaced as a whole. That is only possible before approval (checked above).
                _db.DKMStudentQualifications.RemoveRange(await _db.DKMStudentQualifications.Where(q => q.DKMStudentId == studentId).ToListAsync());
                _db.DKMStudentSiblings.RemoveRange(await _db.DKMStudentSiblings.Where(s => s.DKMStudentId == studentId).ToListAsync());
                _db.DKMStudentQualifications.AddRange(objDTO.Qualifications.Select(q => new DKMStudentQualification
                {
                    DKMStudentId = studentId,
                    SchoolName = q.SchoolName.Trim(),
                    Exam = q.Exam,
                    Year = q.Year
                }));
                _db.DKMStudentSiblings.AddRange(objDTO.Siblings.Select(s => new DKMStudentSibling
                {
                    DKMStudentId = studentId,
                    Name = s.Name.Trim(),
                    Relationship = s.Relationship,
                    Age = s.Age,
                    SchoolOrOccupation = s.SchoolOrOccupation,
                    SchoolOrCompanyName = s.SchoolOrCompanyName,
                    MonthlyIncome = s.MonthlyIncome
                }));
                await _db.SaveChangesAsync();
            }
            return await GetRegistration(studentId);
        }

        /// <summary>
        /// The DKM registry approves (the student becomes Active) or rejects (a reason is required and shown to the
        /// student, who can then correct and resubmit the form) a Pending registration, and fills in Section 10
        /// (office use), the student number, class and leave quota. A decision is never overwritten.
        /// </summary>
        public async Task<DKMStudentDTO> DecideRegistration(int id, bool approve, DKMStudentDTO officeUse, Guid decidedByUserId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.DKMStudents.FirstOrDefaultAsync(s => s.Id == id);
                if (objFromDb == null || objFromDb.Status != DKMConstants.StudentStatus_Pending)
                {
                    throw new InvalidOperationException("Only a pending registration can be approved or rejected.");
                }
                if (!approve && string.IsNullOrWhiteSpace(officeUse.StatusRemarks))
                {
                    throw new InvalidOperationException("Please give the reason for rejecting the registration. The student will see it.");
                }
                if (officeUse.DKMClassId != null && !await _db.DKMClasses.AnyAsync(c => c.Id == officeUse.DKMClassId))
                {
                    throw new InvalidOperationException("The selected class no longer exists.");
                }

                var now = DateTime.UtcNow.AddHours(8);
                objFromDb.CounselledBy = officeUse.CounselledBy;
                objFromDb.CounselledDate = officeUse.CounselledDate;
                objFromDb.OfficeRemarks = officeUse.OfficeRemarks;
                objFromDb.EnrolledBy = officeUse.EnrolledBy;
                objFromDb.ReceiptNo = officeUse.ReceiptNo;
                objFromDb.ReceiptDate = officeUse.ReceiptDate;
                objFromDb.StudentNumber = officeUse.StudentNumber;
                objFromDb.DKMClassId = officeUse.DKMClassId;
                objFromDb.LeaveQuota = officeUse.LeaveQuota;
                if (approve)
                {
                    objFromDb.Status = DKMConstants.StudentStatus_Active;
                    objFromDb.StatusRemarks = null;
                    objFromDb.ApprovedByUserId = decidedByUserId;
                    objFromDb.ApprovedDate = now;
                }
                else
                {
                    objFromDb.Status = DKMConstants.StudentStatus_Rejected;
                    objFromDb.StatusRemarks = officeUse.StatusRemarks!.Trim();
                }
                objFromDb.UpdatedByUserId = decidedByUserId;
                objFromDb.UpdatedDate = now;
                await _db.SaveChangesAsync();
            }
            return await GetRegistration(id);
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
                var query = _db.DKMStudents.Where(s => s.RegistrationSubmittedDate != null);
                if (!string.IsNullOrEmpty(status))
                {
                    query = query.Where(s => s.Status == status);
                }
                var result = await QueryWithClassName(_db, query);
                var waiting = result.Where(s => s.Status == DKMConstants.StudentStatus_Pending).OrderBy(s => s.RegistrationSubmittedDate);
                var decided = result.Where(s => s.Status != DKMConstants.StudentStatus_Pending).OrderByDescending(s => s.RegistrationSubmittedDate);
                return waiting.Concat(decided).ToList();
            }
        }

        public async Task<int> CountPendingRegistrations()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                return await _db.DKMStudents.CountAsync(s => s.Status == DKMConstants.StudentStatus_Pending && s.RegistrationSubmittedDate != null);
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

        // Every field the student fills in on the registration form. Status, class, student number, leave quota and
        // the office-use section are never taken from the student.
        private static void CopyRegistrationFields(DKMStudentDTO r, DKMStudent s)
        {
            s.Name = r.Name.Trim();
            s.NRIC = r.NRIC.Trim();
            s.DateOfBirth = r.DateOfBirth;
            s.Mobile = r.Mobile;
            s.HomeNo = r.HomeNo;
            s.Gender = r.Gender;
            s.Nationality = r.Nationality;
            s.Race = r.Race;
            s.Religion = r.Religion;
            s.Address = r.Address;
            s.Postcode = r.Postcode;
            s.State = r.State;
            s.Country = r.Country;
            s.PersonalEmail = r.PersonalEmail;
            s.MaritalStatus = r.MaritalStatus;
            s.IntakeYear = r.IntakeYear;
            s.IntakeMonth = r.IntakeMonth;

            s.PhotoFileName = r.PhotoFileName;
            s.ICCopyFileName = r.ICCopyFileName;
            s.ResultSheetFileName = r.ResultSheetFileName;
            s.SchoolLeavingCertFileName = r.SchoolLeavingCertFileName;
            s.SKML3CertFileName = r.SKML3CertFileName;
            s.OtherDocumentFileName = r.OtherDocumentFileName;
            s.OtherDocumentDescription = r.OtherDocumentDescription;

            s.EnglishSpeaking = r.EnglishSpeaking;
            s.EnglishWriting = r.EnglishWriting;
            s.EnglishReading = r.EnglishReading;
            s.MalaySpeaking = r.MalaySpeaking;
            s.MalayWriting = r.MalayWriting;
            s.MalayReading = r.MalayReading;
            s.ChineseSpeaking = r.ChineseSpeaking;
            s.ChineseWriting = r.ChineseWriting;
            s.ChineseReading = r.ChineseReading;

            s.EmergencyName = r.EmergencyName;
            s.EmergencyTitle = r.EmergencyTitle;
            s.EmergencyNRIC = r.EmergencyNRIC;
            s.EmergencyOccupation = r.EmergencyOccupation;
            s.EmergencyRelationship = r.EmergencyRelationship;
            s.EmergencyMobile = r.EmergencyMobile;
            s.EmergencyEmail = r.EmergencyEmail;
            s.EmergencyAddress = r.EmergencyAddress;
            s.EmergencyPostcode = r.EmergencyPostcode;
            s.EmergencyState = r.EmergencyState;
            s.EmergencyCountry = r.EmergencyCountry;
            s.HouseholdIncome = r.HouseholdIncome;

            s.HasHealthCondition = r.HasHealthCondition;
            s.HealthConditionDetails = r.HasHealthCondition == true ? r.HealthConditionDetails : null;
            s.HealthDocumentFileName = r.HasHealthCondition == true ? r.HealthDocumentFileName : null;

            s.Company = r.Company;
            s.Position = r.Position;
            s.Department = r.Department;
            s.Sponsorship = r.Sponsorship;
            s.SponsoredAmountPerMonth = r.Sponsorship == DKMConstants.Sponsorship_Partial ? r.SponsoredAmountPerMonth : null;
            s.WantsFinancialAssistance = r.Sponsorship == DKMConstants.Sponsorship_SelfPay ? r.WantsFinancialAssistance : null;

            s.GuardianName = r.GuardianName;
            s.GuardianNRIC = r.GuardianNRIC;
            s.GuardianContact = r.GuardianContact;
        }

        // ----- Bulk import (Pages/DKM/DKMStudentImport.razor), the DKM version of TVET's student import -----

        /// <summary>
        /// Checks an import file's rows without saving anything: tidies each value (TidyImportRow) and fills each row's
        /// Problems. Create New (updateExisting false): every row must be a new student, so its Student ID, login email
        /// and IC must not belong to another DKM student or another row. Update Existing: every row must match exactly
        /// one DKM student by Student ID, and only the columns in updateFields (DKMStudentImportRowDTO.UpdatableColumns)
        /// are checked. ImportNew and ImportUpdate run the same check again before saving.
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
        /// </summary>
        public async Task<int> ImportNew(List<DKMStudentImportRowDTO> rows, Guid userId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                await FindImportProblems(_db, rows, false, new HashSet<string>());
                EnsureImportHasNoProblems(rows);

                var now = DateTime.UtcNow.AddHours(8);
                foreach (var row in rows)
                {
                    var status = row.Status ?? DKMConstants.StudentStatus_Active;
                    var isActive = status == DKMConstants.StudentStatus_Active;
                    _db.DKMStudents.Add(new DKMStudent
                    {
                        Name = row.Name!,
                        NRIC = row.NRIC!,
                        Mobile = row.Mobile!,
                        PersonalEmail = row.PersonalEmail,
                        Gender = row.Gender,
                        Race = row.Race,
                        Religion = row.Religion,
                        Address = row.Address,
                        EmergencyName = row.EmergencyName,
                        EmergencyRelationship = row.EmergencyRelationship,
                        EmergencyMobile = row.EmergencyMobile,
                        EduEmail = row.EduEmail!,
                        Company = row.Company,
                        Programme = row.Programme!,
                        StudentNumber = row.StudentNumber,
                        StudentBadge = row.StudentBadge,
                        Status = status,
                        LeaveQuota = DKMConstants.DefaultLeaveQuota,
                        ApprovedByUserId = isActive ? userId : null,
                        ApprovedDate = isActive ? now : null,
                        CreatedByUserId = userId,
                        CreatedDate = now,
                        UpdatedDate = now
                    });
                }
                await _db.SaveChangesAsync();
                return rows.Count;
            }
        }

        /// <summary>
        /// Updates the ticked columns (any of DKMStudentImportRowDTO.UpdatableColumns) of the student each row matches by
        /// Student ID, all or nothing, like TVET's "Update Existing". A blank cell leaves that field as it is, so a file
        /// only needs the Student ID and the columns being changed. As in Update, the first time a student becomes
        /// Active is their approval.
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
                var students = await _db.DKMStudents
                    .Where(s => s.StudentNumber != null && keys.Contains(s.StudentNumber.Trim().ToLower()))
                    .ToListAsync();

                var now = DateTime.UtcNow.AddHours(8);
                foreach (var row in rows)
                {
                    var student = students.Single(s => ImportKey(s.StudentNumber) == ImportKey(row.StudentNumber));
                    void Set(string field, string? value, Action<string> apply)
                    {
                        if (fields.Contains(field) && value != null)
                        {
                            apply(value);
                        }
                    }

                    Set(nameof(row.Name), row.Name, v => student.Name = v);
                    Set(nameof(row.NRIC), row.NRIC, v => student.NRIC = v);
                    Set(nameof(row.Mobile), row.Mobile, v => student.Mobile = v);
                    Set(nameof(row.PersonalEmail), row.PersonalEmail, v => student.PersonalEmail = v);
                    Set(nameof(row.Gender), row.Gender, v => student.Gender = v);
                    Set(nameof(row.Race), row.Race, v => student.Race = v);
                    Set(nameof(row.Religion), row.Religion, v => student.Religion = v);
                    Set(nameof(row.Address), row.Address, v => student.Address = v);
                    Set(nameof(row.EmergencyName), row.EmergencyName, v => student.EmergencyName = v);
                    Set(nameof(row.EmergencyRelationship), row.EmergencyRelationship, v => student.EmergencyRelationship = v);
                    Set(nameof(row.EmergencyMobile), row.EmergencyMobile, v => student.EmergencyMobile = v);
                    Set(nameof(row.EduEmail), row.EduEmail, v => student.EduEmail = v);
                    Set(nameof(row.Company), row.Company, v => student.Company = v);
                    Set(nameof(row.Programme), row.Programme, v => student.Programme = v);
                    Set(nameof(row.StudentBadge), row.StudentBadge, v => student.StudentBadge = v);
                    Set(nameof(row.Status), row.Status, v =>
                    {
                        if (student.Status != DKMConstants.StudentStatus_Active
                            && v == DKMConstants.StudentStatus_Active
                            && student.ApprovedDate == null)
                        {
                            student.ApprovedByUserId = userId;
                            student.ApprovedDate = now;
                        }
                        student.Status = v;
                    });
                    student.UpdatedByUserId = userId;
                    student.UpdatedDate = now;
                }
                await _db.SaveChangesAsync();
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
            r.Company = Clean(r.Company);
            r.Programme = Spelled(Clean(r.Programme), programmeNames);
            r.StudentNumber = Clean(r.StudentNumber);
            r.StudentBadge = Clean(r.StudentBadge);
            r.Status = Spelled(Clean(r.Status), DKMConstants.StudentStatuses_All);
        }

        /// <summary>
        /// What is wrong with one tidied import row on its own, in the registry's words. Create New needs the template's
        /// starred columns plus the login email (the template's Emergency Email column). Update Existing needs the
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

            Need(Has(r.StudentNumber), "Student ID is required.");
            if (!updateExisting)
            {
                Need(Has(r.Name), "Full Name is required.");
                Need(Has(r.NRIC), "IC Number is required.");
                Need(Has(r.Mobile), "Phone Number is required.");
                Need(Has(r.EduEmail), $"Emergency Email is required: it is the student's {DKMConstants.EduEmailDomain} login email.");
                Need(Has(r.Company), "Company is required.");
                Need(Has(r.Programme), "Programme is required.");
            }
            if (Checks(nameof(r.EduEmail)))
            {
                Need(!Has(r.EduEmail) || IsEduEmail(r.EduEmail!), $"Emergency Email must be the student's {DKMConstants.EduEmailDomain} login email.");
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
            foreach (var row in rows)
            {
                TidyImportRow(row, programmeNames);
                row.Problems = ImportRowProblems(row, updateExisting, updateFields, programmeNames);
            }

            // The login email and IC belong to one student only, so they are checked whenever they are being saved.
            var checksEmail = !updateExisting || updateFields.Contains(nameof(DKMStudentImportRowDTO.EduEmail));
            var checksNric = !updateExisting || updateFields.Contains(nameof(DKMStudentImportRowDTO.NRIC));

            // The same student twice in one file.
            MarkRepeatedRows(rows, r => ImportKey(r.StudentNumber), "Student ID");
            if (checksEmail)
            {
                MarkRepeatedRows(rows, r => ImportKey(r.EduEmail), "Emergency Email (login email)");
            }
            if (checksNric)
            {
                MarkRepeatedRows(rows, r => NricKey(r.NRIC), "IC Number");
            }

            var numbers = rows.Select(r => ImportKey(r.StudentNumber)).Where(k => k != null).Distinct().ToList();
            var withNumbers = await _db.DKMStudents
                .Where(s => s.StudentNumber != null && numbers.Contains(s.StudentNumber.Trim().ToLower()))
                .Select(s => new { s.Id, s.StudentNumber, s.Status, s.RegistrationSubmittedDate })
                .ToListAsync();

            var emails = checksEmail ? rows.Select(r => ImportKey(r.EduEmail)).Where(k => k != null).Distinct().ToList() : new List<string?>();
            var takenEmails = await _db.DKMStudents
                .Where(s => emails.Contains(s.EduEmail.Trim().ToLower()))
                .Select(s => new { s.Id, s.EduEmail })
                .ToListAsync();
            var nrics = checksNric ? rows.Select(r => NricKey(r.NRIC)).Where(k => k != null).Distinct().ToList() : new List<string?>();
            var takenNrics = await _db.DKMStudents
                .Where(s => nrics.Contains(s.NRIC.Replace("-", "").Replace(" ", "").ToLower()))
                .Select(s => new { s.Id, s.NRIC })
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
                        row.Problems.Add($"Another DKM student already uses the login email {row.EduEmail}.");
                    }
                    if (row.NRIC != null && takenNrics.Any(n => n.Id != match.Id && NricKey(n.NRIC) == NricKey(row.NRIC)))
                    {
                        row.Problems.Add($"Another DKM student has the IC number {row.NRIC}.");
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
                    row.Problems.Add($"Another DKM student already uses the login email {row.EduEmail}.");
                }
                if (row.NRIC != null && takenNrics.Any(n => NricKey(n.NRIC) == NricKey(row.NRIC)))
                {
                    row.Problems.Add($"A DKM student with the IC number {row.NRIC} already exists.");
                }
            }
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

        private async Task<List<DKMStudentDTO>> QueryWithClassName(ApplicationDbContext _db, IQueryable<DKMStudent> students)
        {
            var data = await (from s in students
                              join c in _db.DKMClasses on s.DKMClassId equals (int?)c.Id into sc
                              from c in sc.DefaultIfEmpty()
                              orderby s.Name
                              select new { Student = s, ClassName = c != null ? c.Name : null })
                             .ToListAsync();

            return data.Select(x =>
            {
                var dto = _mapper.Map<DKMStudent, DKMStudentDTO>(x.Student);
                dto.ClassName = x.ClassName;
                return dto;
            }).ToList();
        }

        // EduEmail links a student to their login, so two records must never share one.
        private static async Task EnsureEduEmailIsUnique(ApplicationDbContext _db, string eduEmail, int excludeId)
        {
            var email = eduEmail.ToLower();
            var exists = await _db.DKMStudents.AnyAsync(s => s.EduEmail.ToLower() == email && s.Id != excludeId);
            if (exists)
            {
                throw new InvalidOperationException($"Another DKM student already uses the email {eduEmail}.");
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
