using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    // One programme a TVET student (TVETStudent, one row per person) takes. It can be a TVET programme such as K-Youth
    // (ProgrammeId, with the cohort that decides the TVET class rosters in CompanyId), an SKM or DKM programme
    // (SKMDKMProgrammeId), or both: an ADI enrollment is the SKM / DKM one. A person can have many enrollments but only
    // one Active at a time. The SKM / DKM records point at their enrollment: SKMAttendances.SKMStudentId,
    // DKMLeaveApplications.DKMStudentId and the like hold TVETEnrollments.Id.
    [Index(nameof(TVETStudentId))]
    [Index(nameof(SKMDKMProgrammeId))]
    [Index(nameof(CompanyId))]
    [Index(nameof(StudentNumber))]
    [Index(nameof(EduEmail), IsUnique = true)]
    [Index(nameof(LegacyTVETStudentId))]
    [Index(nameof(LegacySKMStudentId))]
    [Index(nameof(LegacyDKMStudentId))]
    public class TVETEnrollment
    {
        [Key]
        public int Id { get; set; }
        public int TVETStudentId { get; set; }
        public TVETStudent? TVETStudent { get; set; }
        public int? ProgrammeId { get; set; }               // Programmes.Id: the TVET programme (K-Youth, ADI 2026...)
        public int? SKMDKMProgrammeId { get; set; }         // SKMDKMProgrammes.Id: set for an SKM or DKM enrollment
        public SKMDKMProgramme? SKMDKMProgramme { get; set; }
        [MaxLength(TVETConstants.StudentNumberMaxLength)]
        public string? StudentNumber { get; set; }
        public string? StudentBadge { get; set; }           // badge (access card) number, at least 10 characters for SKM / DKM
        public int? CompanyId { get; set; }                 // TVETCompanies.Id: the cohort
        [MaxLength(TVETConstants.StatusMaxLength)]
        public string Status { get; set; } = TVETConstants.EnrollmentStatus_Pending;   // TVETConstants.EnrollmentStatus_*
        public string? StatusRemarks { get; set; }          // e.g. the reason shown to a rejected student

        // ----- SKM / DKM enrollments only -----
        [MaxLength(TVETConstants.EduEmailMaxLength)]
        public string? EduEmail { get; set; }               // @vitrox.edu.my login (skm_... or dkm_...), unique when set
        // The student's one class until 2026-10-26. Since then a student is in one class per course, kept in
        // SKMClassStudents / DKMClassStudents, and these are no longer set.
        public int? SKMClassId { get; set; }
        public int? DKMClassId { get; set; }
        public double? LeaveQuota { get; set; }             // null = the module's default quota
        public int? IntakeYear { get; set; }
        public string? IntakeMonth { get; set; }

        // Working students and sponsorship (registration form section 7)
        public string? Company { get; set; }
        public string? Position { get; set; }
        public string? Department { get; set; }
        public string? Sponsorship { get; set; }
        public string? SponsorDetail { get; set; }
        [Precision(18, 2)]
        public decimal? SponsoredAmountPerMonth { get; set; }
        public bool? WantsFinancialAssistance { get; set; }

        // Registration form. When the IC typed on a form belongs to someone already in the list, what the student typed
        // waits here (JSON) and only reaches the person record when the registry approves it.
        public DateTime? RegistrationSubmittedDate { get; set; }
        public DateTime? DeclarationDate { get; set; }
        public string? RegistrationData { get; set; }

        // For office use only (filled in by the registry when approving)
        public string? CounselledBy { get; set; }
        public DateTime? CounselledDate { get; set; }
        public string? OfficeRemarks { get; set; }
        public string? EnrolledBy { get; set; }
        public string? ReceiptNo { get; set; }
        public DateTime? ReceiptDate { get; set; }
        public Guid? ApprovedByUserId { get; set; }
        public DateTime? ApprovedDate { get; set; }

        // Where the row came from in the 2026-10 move to one row per person (TVET_Enrollments_Data.sql); null for new rows.
        public int? LegacyTVETStudentId { get; set; }
        public int? LegacySKMStudentId { get; set; }
        public int? LegacyDKMStudentId { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? UpdatedByUserId { get; set; }
    }
}
