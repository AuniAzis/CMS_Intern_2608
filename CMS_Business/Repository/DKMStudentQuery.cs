using CMS_DataAccess;
using CMS_DataAccess.Data;
using CMS_Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CMS_Business.Repository
{
    // "The DKM students" since 2026-10: the TVET enrollments (TVETEnrollments) whose programme is a DKM programme, each
    // with its person (TVETStudents). An DKMStudentDTO is one such enrollment and its person flattened into one record. Its
    // Id is the enrollment's Id, which is what DKMAttendances.DKMStudentId and the other DKM records hold.
    public static class DKMStudentQuery
    {
        public static IQueryable<TVETEnrollment> Enrollments(ApplicationDbContext db) =>
            db.TVETEnrollments.Where(e => e.SKMDKMProgramme != null && e.SKMDKMProgramme.Module == SKMDKMConstants.Module_DKM);

        // The students of one class (DKMClassStudents), any status.
        public static IQueryable<TVETEnrollment> InClass(ApplicationDbContext db, int dkmClassId) =>
            Enrollments(db).Where(e => db.DKMClassStudents.Any(cs => cs.DKMClassId == dkmClassId && cs.DKMStudentId == e.Id));

        // The batches an instructor is assigned to: as the head instructor or as one of the buddies (Batch page).
        public static IQueryable<int> BatchIdsAssignedTo(ApplicationDbContext db, Guid instructorId) =>
            db.TVETCompanies.Where(b => b.HeadInstructorId == instructorId).Select(b => b.Id)
                .Union(db.TVETCompanyBuddies.Where(x => x.UserId == instructorId).Select(x => x.TVETCompanyId));

        // The classes assigned to an instructor: the ones they teach (as the instructor or the second instructor) and every
        // class of a batch they head or are a buddy of. An instructor sees and marks these only, and decides the leave of
        // some of them (LeaveClassIdsDecidedBy).
        public static IQueryable<int> ClassIdsTaughtBy(ApplicationDbContext db, Guid instructorId)
        {
            var batchIds = BatchIdsAssignedTo(db, instructorId);
            return db.DKMClasses
                .Where(c => c.InstructorId == instructorId || c.SecondInstructorId == instructorId
                         || (c.TVETCompanyId != null && batchIds.Contains(c.TVETCompanyId.Value)))
                .Select(c => c.Id);
        }

        // The classes whose leave an instructor or coordinator approves or rejects: the ones they teach (as the instructor or
        // the second instructor) and every class of a batch they head. A buddy sees the class's leave but doesn't decide it
        // (since 2026-10-28). The registry decides every class's leave.
        public static IQueryable<int> LeaveClassIdsDecidedBy(ApplicationDbContext db, Guid userId)
        {
            var headedBatchIds = db.TVETCompanies.Where(b => b.HeadInstructorId == userId).Select(b => b.Id);
            return db.DKMClasses
                .Where(c => c.InstructorId == userId || c.SecondInstructorId == userId
                         || (c.TVETCompanyId != null && headedBatchIds.Contains(c.TVETCompanyId.Value)))
                .Select(c => c.Id);
        }

        // The students an instructor is assigned, any status: those in their classes and those of their batches.
        public static IQueryable<TVETEnrollment> TaughtBy(ApplicationDbContext db, Guid instructorId)
        {
            var classIds = ClassIdsTaughtBy(db, instructorId);
            var batchIds = BatchIdsAssignedTo(db, instructorId);
            return Enrollments(db).Where(e => db.DKMClassStudents.Any(cs => cs.DKMStudentId == e.Id && classIds.Contains(cs.DKMClassId))
                                           || (e.CompanyId != null && batchIds.Contains(e.CompanyId.Value)));
        }

        // The enrollments as DTOs with their person, programme, intake and classes, ordered by name.
        public static async Task<List<DKMStudentDTO>> ToDtos(ApplicationDbContext db, IQueryable<TVETEnrollment> enrollments)
        {
            var data = await (from e in enrollments
                              join p in db.TVETStudents on e.TVETStudentId equals p.Id
                              join b in db.TVETCompanies on e.CompanyId equals (int?)b.Id into eb
                              from b in eb.DefaultIfEmpty()
                              select new { Enrollment = e, Person = p, ProgrammeName = e.SKMDKMProgramme!.Name, ProgrammeLeaveQuota = e.SKMDKMProgramme!.LeaveQuota, BatchName = b != null ? b.Name : null })
                             .ToListAsync();
            var ids = data.Select(x => x.Enrollment.Id).ToList();
            var classes = (await (from cs in db.DKMClassStudents
                                  join c in db.DKMClasses on cs.DKMClassId equals c.Id
                                  where ids.Contains(cs.DKMStudentId)
                                  select new { cs.DKMStudentId, c.Id, c.Name })
                                 .ToListAsync())
                .GroupBy(x => x.DKMStudentId)
                .ToDictionary(g => g.Key, g => g.OrderBy(x => x.Name).ToList());
            return data.Select(x =>
                       {
                           var mine = classes.TryGetValue(x.Enrollment.Id, out var list) ? list : null;
                           var dto = ToDto(x.Enrollment, x.Person, x.ProgrammeName, x.ProgrammeLeaveQuota, x.BatchName,
                                           mine == null ? null : string.Join(", ", mine.Select(c => c.Name)));
                           dto.ClassIds = mine?.Select(c => c.Id).ToList() ?? new List<int>();
                           return dto;
                       })
                       .OrderBy(d => d.Name)
                       .ToList();
        }

        public static DKMStudentDTO ToDto(TVETEnrollment e, TVETStudent p, string? programmeName, double? programmeLeaveQuota, string? batchName, string? classNames)
        {
            // A form submitted over someone already in the list shows what the student typed, never that person's record,
            // until the registry approves it (DKMStudentRepository.SubmitRegistration).
            var dto = e.RegistrationData != null
                ? JsonSerializer.Deserialize<DKMStudentDTO>(e.RegistrationData) ?? new DKMStudentDTO()
                : PersonToDto(p);

            dto.Id = e.Id;
            dto.TVETStudentId = p.Id;
            dto.Programme = programmeName ?? string.Empty;
            dto.StudentNumber = e.StudentNumber;
            dto.StudentBadge = e.StudentBadge;
            dto.EduEmail = e.EduEmail ?? string.Empty;
            dto.IntakeYear = e.IntakeYear;
            dto.IntakeMonth = e.IntakeMonth;
            dto.BatchId = e.CompanyId;
            dto.BatchName = batchName;
            dto.ClassNames = classNames;
            dto.Status = e.Status;
            dto.StatusRemarks = e.StatusRemarks;
            // The student's own quota, or else their programme's (Programme page), or else the module's default.
            dto.ProgrammeLeaveQuota = Services.SKMDKMAttendancePolicy.ProgrammeLeaveQuota(programmeLeaveQuota, SKMDKMConstants.Module_DKM);
            dto.LeaveQuota = e.LeaveQuota ?? dto.ProgrammeLeaveQuota;
            dto.SKMDKMProgrammeId = e.SKMDKMProgrammeId;
            dto.Company = e.Company;
            dto.Position = e.Position;
            dto.Department = e.Department;
            dto.Sponsorship = e.Sponsorship;
            dto.SponsorDetail = e.SponsorDetail;
            dto.SponsoredAmountPerMonth = e.SponsoredAmountPerMonth;
            dto.WantsFinancialAssistance = e.WantsFinancialAssistance;
            dto.RegistrationSubmittedDate = e.RegistrationSubmittedDate;
            dto.DeclarationDate = e.DeclarationDate;
            dto.CounselledBy = e.CounselledBy;
            dto.CounselledDate = e.CounselledDate;
            dto.OfficeRemarks = e.OfficeRemarks;
            dto.EnrolledBy = e.EnrolledBy;
            dto.ReceiptNo = e.ReceiptNo;
            dto.ReceiptDate = e.ReceiptDate;
            dto.ApprovedByUserId = e.ApprovedByUserId;
            dto.ApprovedDate = e.ApprovedDate;
            dto.CreatedDate = e.CreatedDate;
            dto.CreatedByUserId = e.CreatedByUserId;
            dto.UpdatedDate = e.UpdatedDate;
            dto.UpdatedByUserId = e.UpdatedByUserId;
            dto.Notice = null;
            return dto;
        }

        private static DKMStudentDTO PersonToDto(TVETStudent p) => new DKMStudentDTO
        {
            Name = p.Name,
            NRIC = p.NRIC,
            DateOfBirth = p.DateOfBirth,
            Mobile = p.Mobile,
            Gender = p.Gender,
            Nationality = p.Nationality,
            Race = p.Race,
            Religion = p.Religion,
            Address = p.Address,
            Postcode = p.Postcode,
            State = p.State,
            PersonalEmail = p.PersonalEmail,
            HomeNo = p.HomeNo,
            Country = p.Country,
            MaritalStatus = p.MaritalStatus,
            PhotoFileName = p.PhotoFileName,
            ICCopyFileName = p.ICCopyFileName,
            ResultSheetFileName = p.ResultSheetFileName,
            SchoolLeavingCertFileName = p.SchoolLeavingCertFileName,
            SKML3CertFileName = p.SKML3CertFileName,
            OtherDocumentFileName = p.OtherDocumentFileName,
            OtherDocumentDescription = p.OtherDocumentDescription,
            EnglishSpeaking = p.EnglishSpeaking,
            EnglishWriting = p.EnglishWriting,
            EnglishReading = p.EnglishReading,
            MalaySpeaking = p.MalaySpeaking,
            MalayWriting = p.MalayWriting,
            MalayReading = p.MalayReading,
            ChineseSpeaking = p.ChineseSpeaking,
            ChineseWriting = p.ChineseWriting,
            ChineseReading = p.ChineseReading,
            EmergencyName = p.EmergencyName,
            EmergencyRelationship = p.EmergencyRelationship,
            EmergencyMobile = p.EmergencyMobile,
            EmergencyEmail = p.EmergencyEmail,
            EmergencyTitle = p.EmergencyTitle,
            EmergencyNRIC = p.EmergencyNRIC,
            EmergencyOccupation = p.EmergencyOccupation,
            EmergencyAddress = p.EmergencyAddress,
            EmergencyPostcode = p.EmergencyPostcode,
            EmergencyState = p.EmergencyState,
            EmergencyCountry = p.EmergencyCountry,
            HouseholdIncome = p.HouseholdIncome,
            HasHealthCondition = p.HasHealthCondition,
            HealthConditionDetails = p.HealthConditionDetails,
            HealthDocumentFileName = p.HealthDocumentFileName,
            GuardianName = p.GuardianName,
            GuardianNRIC = p.GuardianNRIC,
            GuardianContact = p.GuardianContact
        };

        // Typed text is stored in capitals (since 2026-11-04): names, IC numbers, addresses, schools, companies and the like,
        // from the registration form and the registry's student forms. Emails, file names and the values chosen from a list
        // (gender, state, sponsorship...) stay as they are, because the forms and the rules compare them.
        public static void UppercaseText(DKMStudentDTO r)
        {
            r.Name = Upper(r.Name) ?? r.Name;
            r.NRIC = Upper(r.NRIC) ?? r.NRIC;
            r.Address = Upper(r.Address);
            r.Postcode = Upper(r.Postcode);
            r.Country = Upper(r.Country);
            r.OtherDocumentDescription = Upper(r.OtherDocumentDescription);
            r.EmergencyName = Upper(r.EmergencyName);
            r.EmergencyNRIC = Upper(r.EmergencyNRIC);
            r.EmergencyOccupation = Upper(r.EmergencyOccupation);
            r.EmergencyAddress = Upper(r.EmergencyAddress);
            r.EmergencyPostcode = Upper(r.EmergencyPostcode);
            r.EmergencyCountry = Upper(r.EmergencyCountry);
            r.HealthConditionDetails = Upper(r.HealthConditionDetails);
            r.GuardianName = Upper(r.GuardianName);
            r.GuardianNRIC = Upper(r.GuardianNRIC);
            r.Company = Upper(r.Company);
            r.Position = Upper(r.Position);
            r.Department = Upper(r.Department);
            r.SponsorDetail = Upper(r.SponsorDetail);
            foreach (var q in r.Qualifications)
            {
                q.SchoolName = Upper(q.SchoolName) ?? q.SchoolName;
                q.Exam = Upper(q.Exam);
            }
            foreach (var s in r.Siblings)
            {
                s.Name = Upper(s.Name) ?? s.Name;
                s.Relationship = Upper(s.Relationship);
                s.SchoolOrOccupation = Upper(s.SchoolOrOccupation);
                s.SchoolOrCompanyName = Upper(s.SchoolOrCompanyName);
            }
        }

        private static string? Upper(string? text) => string.IsNullOrWhiteSpace(text) ? text : text.Trim().ToUpperInvariant();

        // The personal fields of the registry's student forms (New Student, Edit DKM Student). With onlyIfGiven, a blank
        // field keeps the person's value: used when an existing person is given a new DKM enrollment.
        public static void CopyRegistryPersonFields(DKMStudentDTO r, TVETStudent p, bool onlyIfGiven)
        {
            string? Pick(string? given, string? current) => onlyIfGiven && string.IsNullOrWhiteSpace(given) ? current : given;
            p.Name = Pick(r.Name?.Trim(), p.Name) ?? p.Name;
            p.NRIC = Pick(r.NRIC?.Trim(), p.NRIC) ?? p.NRIC;
            p.DateOfBirth = onlyIfGiven ? r.DateOfBirth ?? p.DateOfBirth : r.DateOfBirth;
            p.Mobile = Pick(r.Mobile, p.Mobile) ?? p.Mobile;
            p.Gender = Pick(r.Gender, p.Gender);
            p.Nationality = Pick(r.Nationality, p.Nationality);
            p.Race = Pick(r.Race, p.Race);
            p.Religion = Pick(r.Religion, p.Religion);
            p.Address = Pick(r.Address, p.Address);
            p.Postcode = Pick(r.Postcode, p.Postcode);
            p.State = Pick(r.State, p.State);
            p.PersonalEmail = Pick(r.PersonalEmail, p.PersonalEmail);
            p.EmergencyName = Pick(r.EmergencyName, p.EmergencyName);
            p.EmergencyRelationship = Pick(r.EmergencyRelationship, p.EmergencyRelationship);
            p.EmergencyMobile = Pick(r.EmergencyMobile, p.EmergencyMobile);
            p.EmergencyEmail = Pick(r.EmergencyEmail, p.EmergencyEmail);
        }

        // Every personal field the student fills in on the registration form.
        public static void CopyFormPersonFields(DKMStudentDTO r, TVETStudent p)
        {
            p.Name = r.Name.Trim();
            p.NRIC = r.NRIC.Trim();
            p.DateOfBirth = r.DateOfBirth;
            p.Mobile = r.Mobile;
            p.HomeNo = r.HomeNo;
            p.Gender = r.Gender;
            p.Nationality = r.Nationality;
            p.Race = r.Race;
            p.Religion = r.Religion;
            p.Address = r.Address;
            p.Postcode = r.Postcode;
            p.State = r.State;
            p.Country = r.Country;
            p.PersonalEmail = r.PersonalEmail;
            p.MaritalStatus = r.MaritalStatus;

            p.PhotoFileName = r.PhotoFileName;
            p.ICCopyFileName = r.ICCopyFileName;
            p.ResultSheetFileName = r.ResultSheetFileName;
            p.SchoolLeavingCertFileName = r.SchoolLeavingCertFileName;
            p.SKML3CertFileName = r.SKML3CertFileName;
            p.OtherDocumentFileName = r.OtherDocumentFileName;
            p.OtherDocumentDescription = r.OtherDocumentDescription;

            p.EnglishSpeaking = r.EnglishSpeaking;
            p.EnglishWriting = r.EnglishWriting;
            p.EnglishReading = r.EnglishReading;
            p.MalaySpeaking = r.MalaySpeaking;
            p.MalayWriting = r.MalayWriting;
            p.MalayReading = r.MalayReading;
            p.ChineseSpeaking = r.ChineseSpeaking;
            p.ChineseWriting = r.ChineseWriting;
            p.ChineseReading = r.ChineseReading;

            p.EmergencyName = r.EmergencyName;
            p.EmergencyTitle = r.EmergencyTitle;
            p.EmergencyNRIC = r.EmergencyNRIC;
            p.EmergencyOccupation = r.EmergencyOccupation;
            p.EmergencyRelationship = r.EmergencyRelationship;
            p.EmergencyMobile = r.EmergencyMobile;
            p.EmergencyEmail = r.EmergencyEmail;
            p.EmergencyAddress = r.EmergencyAddress;
            p.EmergencyPostcode = r.EmergencyPostcode;
            p.EmergencyState = r.EmergencyState;
            p.EmergencyCountry = r.EmergencyCountry;
            p.HouseholdIncome = r.HouseholdIncome;

            p.HasHealthCondition = r.HasHealthCondition;
            p.HealthConditionDetails = r.HasHealthCondition == true ? r.HealthConditionDetails : null;
            p.HealthDocumentFileName = r.HasHealthCondition == true ? r.HealthDocumentFileName : null;

            p.GuardianName = r.GuardianName;
            p.GuardianNRIC = r.GuardianNRIC;
            p.GuardianContact = r.GuardianContact;
        }

        // The enrollment fields of the registry's student forms. The programme is set by the caller (it is stored by id).
        public static void CopyRegistryEnrollmentFields(DKMStudentDTO r, TVETEnrollment e, double programmeLeaveQuota)
        {
            e.StudentNumber = r.StudentNumber;
            e.StudentBadge = r.StudentBadge;
            e.EduEmail = string.IsNullOrWhiteSpace(r.EduEmail) ? null : r.EduEmail.Trim();
            e.IntakeYear = r.IntakeYear;
            e.IntakeMonth = r.IntakeMonth;
            e.CompanyId = r.BatchId;
            e.Status = r.Status;
            e.StatusRemarks = r.StatusRemarks;
            e.LeaveQuota = Services.SKMDKMAttendancePolicy.StoredStudentQuota(r.LeaveQuota, programmeLeaveQuota);   // null = follows the programme
            e.Company = r.Company;
            e.Position = r.Position;
            e.Department = r.Department;
            e.Sponsorship = r.Sponsorship;
            e.SponsorDetail = r.SponsorDetail;
        }

        // The enrollment fields the student fills in on the registration form (intake, employment and sponsorship).
        public static void CopyFormEnrollmentFields(DKMStudentDTO r, TVETEnrollment e)
        {
            e.IntakeYear = r.IntakeYear;
            e.IntakeMonth = r.IntakeMonth;
            e.Company = r.Company;
            e.Position = r.Position;
            e.Department = r.Department;
            e.Sponsorship = r.Sponsorship;
            e.SponsoredAmountPerMonth = r.Sponsorship == DKMConstants.Sponsorship_Partial ? r.SponsoredAmountPerMonth : null;
            e.WantsFinancialAssistance = r.Sponsorship == DKMConstants.Sponsorship_SelfPay ? r.WantsFinancialAssistance : null;
        }

        // The person's qualifications and siblings, for the registration form.
        public static async Task FillFamilyAndSchooling(ApplicationDbContext db, DKMStudentDTO dto)
        {
            dto.Qualifications = await db.TVETStudentQualifications
                .Where(q => q.TVETStudentId == dto.TVETStudentId)
                .OrderBy(q => q.Id)
                .Select(q => new DKMStudentQualificationDTO { Id = q.Id, DKMStudentId = dto.Id, SchoolName = q.SchoolName, Exam = q.Exam, Year = q.Year })
                .ToListAsync();
            dto.Siblings = await db.TVETStudentSiblings
                .Where(s => s.TVETStudentId == dto.TVETStudentId)
                .OrderBy(s => s.Id)
                .Select(s => new DKMStudentSiblingDTO
                {
                    Id = s.Id, DKMStudentId = dto.Id, Name = s.Name, Relationship = s.Relationship, Age = s.Age,
                    SchoolOrOccupation = s.SchoolOrOccupation, SchoolOrCompanyName = s.SchoolOrCompanyName, MonthlyIncome = s.MonthlyIncome
                })
                .ToListAsync();
        }

        // Replaces the person's qualifications and siblings with the form's.
        public static async Task ReplaceFamilyAndSchooling(ApplicationDbContext db, int tvetStudentId, DKMStudentDTO r)
        {
            db.TVETStudentQualifications.RemoveRange(await db.TVETStudentQualifications.Where(q => q.TVETStudentId == tvetStudentId).ToListAsync());
            db.TVETStudentSiblings.RemoveRange(await db.TVETStudentSiblings.Where(s => s.TVETStudentId == tvetStudentId).ToListAsync());
            db.TVETStudentQualifications.AddRange(r.Qualifications.Select(q => new TVETStudentQualification
            {
                TVETStudentId = tvetStudentId,
                SchoolName = q.SchoolName.Trim(),
                Exam = q.Exam,
                Year = q.Year
            }));
            db.TVETStudentSiblings.AddRange(r.Siblings.Select(s => new TVETStudentSibling
            {
                TVETStudentId = tvetStudentId,
                Name = s.Name.Trim(),
                Relationship = s.Relationship,
                Age = s.Age,
                SchoolOrOccupation = s.SchoolOrOccupation,
                SchoolOrCompanyName = s.SchoolOrCompanyName,
                MonthlyIncome = s.MonthlyIncome
            }));
        }
    }
}
