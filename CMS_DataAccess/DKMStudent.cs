using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    // A DKM student. Linked to their login by EduEmail == AspNetUsers.Email.
    [Index(nameof(EduEmail), IsUnique = true)]
    [Index(nameof(DKMClassId))]
    [Index(nameof(Status))]
    public class DKMStudent
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string? StudentNumber { get; set; }
        public string? StudentBadge { get; set; }           // student badge (access card) number, at least 10 characters
        public string NRIC { get; set; }                    // IC or passport number
        public DateTime? DateOfBirth { get; set; }
        public string Mobile { get; set; }
        public string? Gender { get; set; }
        public string? Nationality { get; set; }
        public string? Race { get; set; }
        public string? Religion { get; set; }
        public string? Address { get; set; }
        public string? Postcode { get; set; }
        public string? State { get; set; }
        public string? PersonalEmail { get; set; }
        public string EduEmail { get; set; }                // @vitrox.edu.my login email
        public string Programme { get; set; }               // DKMConstants.Programme_*
        public int? IntakeYear { get; set; }
        public string? IntakeMonth { get; set; }
        public int? DKMClassId { get; set; }
        public string Status { get; set; } = DKMConstants.StudentStatus_Pending;
        public string? StatusRemarks { get; set; }          // e.g. the reason shown to a rejected student
        public double LeaveQuota { get; set; } = DKMConstants.DefaultLeaveQuota;

        // Working students and sponsorship
        public string? Company { get; set; }
        public string? Position { get; set; }
        public string? Department { get; set; }
        public string? Sponsorship { get; set; }
        public string? SponsorDetail { get; set; }

        // Emergency contact
        public string? EmergencyName { get; set; }
        public string? EmergencyRelationship { get; set; }
        public string? EmergencyMobile { get; set; }
        public string? EmergencyEmail { get; set; }

        // ----- Registration form (filled in by the student, see DKMStudentRepository.SubmitRegistration) -----
        // All nullable: students created by the registry before the form existed have none of these.
        public DateTime? RegistrationSubmittedDate { get; set; }

        // Documents to attach (blob names in Azure Storage)
        public string? PhotoFileName { get; set; }
        public string? ICCopyFileName { get; set; }
        public string? ResultSheetFileName { get; set; }           // Sijil Pelajaran Malaysia (SPM) result sheet
        public string? SchoolLeavingCertFileName { get; set; }     // Sijil Berhenti Sekolah
        public string? SKML3CertFileName { get; set; }             // DKM only: Sijil Kemahiran Malaysia (SKM L3) certificate
        public string? OtherDocumentFileName { get; set; }
        public string? OtherDocumentDescription { get; set; }

        // Section 1: personal information (the rest is above)
        public string? HomeNo { get; set; }
        public string? Country { get; set; }
        public string? MaritalStatus { get; set; }

        // Section 3: language proficiency, 1 to 10
        public int? EnglishSpeaking { get; set; }
        public int? EnglishWriting { get; set; }
        public int? EnglishReading { get; set; }
        public int? MalaySpeaking { get; set; }
        public int? MalayWriting { get; set; }
        public int? MalayReading { get; set; }
        public int? ChineseSpeaking { get; set; }
        public int? ChineseWriting { get; set; }
        public int? ChineseReading { get; set; }

        // Section 4: emergency contact (name, relationship, mobile and email are above)
        public string? EmergencyTitle { get; set; }                // Mr / Mrs / Ms
        public string? EmergencyNRIC { get; set; }
        public string? EmergencyOccupation { get; set; }
        public string? EmergencyAddress { get; set; }
        public string? EmergencyPostcode { get; set; }
        public string? EmergencyState { get; set; }
        public string? EmergencyCountry { get; set; }
        public string? HouseholdIncome { get; set; }               // DKMConstants.HouseholdIncome_*

        // Section 5: health information
        public bool? HasHealthCondition { get; set; }
        public string? HealthConditionDetails { get; set; }
        public string? HealthDocumentFileName { get; set; }

        // Section 7: employed company (company, position, department and sponsorship are above)
        [Precision(18, 2)]
        public decimal? SponsoredAmountPerMonth { get; set; }      // partially sponsored only
        public bool? WantsFinancialAssistance { get; set; }        // self-pay only

        // Section 9: declaration by applicant, and the parent / guardian who signs with them
        public DateTime? DeclarationDate { get; set; }             // when the student accepted the declaration and terms
        public string? GuardianName { get; set; }
        public string? GuardianNRIC { get; set; }
        public string? GuardianContact { get; set; }

        // Section 10: for office use only (filled in by the registry when approving)
        public string? CounselledBy { get; set; }
        public DateTime? CounselledDate { get; set; }
        public string? OfficeRemarks { get; set; }
        public string? EnrolledBy { get; set; }
        public string? ReceiptNo { get; set; }
        public DateTime? ReceiptDate { get; set; }

        public Guid? ApprovedByUserId { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? UpdatedByUserId { get; set; }
    }
}
