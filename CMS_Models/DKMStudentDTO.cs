using CMS_DataAccess;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class DKMStudentDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter name")]
        public string Name { get; set; }

        public string? StudentNumber { get; set; }

        public string? StudentBadge { get; set; }

        [Required(ErrorMessage = "Please enter IC / passport number")]
        public string NRIC { get; set; }

        public DateTime? DateOfBirth { get; set; }

        [Required(ErrorMessage = "Please enter mobile number")]
        public string Mobile { get; set; }

        public string? Gender { get; set; }
        public string? Nationality { get; set; }
        public string? Race { get; set; }
        public string? Religion { get; set; }
        public string? Address { get; set; }
        public string? Postcode { get; set; }
        public string? State { get; set; }

        [EmailAddress(ErrorMessage = "Please enter a valid email")]
        public string? PersonalEmail { get; set; }

        [Required(ErrorMessage = "Please enter the student's login (edu) email")]
        [EmailAddress(ErrorMessage = "Please enter a valid email")]
        public string EduEmail { get; set; }

        [Required(ErrorMessage = "Please select programme")]
        public string Programme { get; set; }

        public int? IntakeYear { get; set; }
        public string? IntakeMonth { get; set; }
        public int? BatchId { get; set; }                   // the intake (batch, TVETCompanies.Id) the student joined
        public string Status { get; set; } = DKMConstants.StudentStatus_Pending;
        public string? StatusRemarks { get; set; }

        // The student's leave quota: their programme's (ProgrammeLeaveQuota) unless the registry gives them their own.
        [Range(0, 60, ErrorMessage = "Leave quota must be between 0 and 60 days")]
        public double LeaveQuota { get; set; } = DKMConstants.DefaultLeaveQuota;
        public double ProgrammeLeaveQuota { get; set; } = DKMConstants.DefaultLeaveQuota;   // display only: the programme's quota
        public int? SKMDKMProgrammeId { get; set; }                                         // display only

        public string? Company { get; set; }
        public string? Position { get; set; }
        public string? Department { get; set; }
        public string? Sponsorship { get; set; }
        public string? SponsorDetail { get; set; }

        public string? EmergencyName { get; set; }
        public string? EmergencyRelationship { get; set; }
        public string? EmergencyMobile { get; set; }

        [EmailAddress(ErrorMessage = "Please enter a valid email")]
        public string? EmergencyEmail { get; set; }

        // ----- Registration form (see DKMStudent) -----
        public DateTime? RegistrationSubmittedDate { get; set; }

        public string? PhotoFileName { get; set; }
        public string? ICCopyFileName { get; set; }
        public string? ResultSheetFileName { get; set; }
        public string? SchoolLeavingCertFileName { get; set; }
        public string? SKML3CertFileName { get; set; }
        public string? OtherDocumentFileName { get; set; }
        public string? OtherDocumentDescription { get; set; }

        public string? HomeNo { get; set; }
        public string? Country { get; set; }
        public string? MaritalStatus { get; set; }

        [Range(1, 10, ErrorMessage = "Please rate from 1 to 10")] public int? EnglishSpeaking { get; set; }
        [Range(1, 10, ErrorMessage = "Please rate from 1 to 10")] public int? EnglishWriting { get; set; }
        [Range(1, 10, ErrorMessage = "Please rate from 1 to 10")] public int? EnglishReading { get; set; }
        [Range(1, 10, ErrorMessage = "Please rate from 1 to 10")] public int? MalaySpeaking { get; set; }
        [Range(1, 10, ErrorMessage = "Please rate from 1 to 10")] public int? MalayWriting { get; set; }
        [Range(1, 10, ErrorMessage = "Please rate from 1 to 10")] public int? MalayReading { get; set; }
        [Range(1, 10, ErrorMessage = "Please rate from 1 to 10")] public int? ChineseSpeaking { get; set; }
        [Range(1, 10, ErrorMessage = "Please rate from 1 to 10")] public int? ChineseWriting { get; set; }
        [Range(1, 10, ErrorMessage = "Please rate from 1 to 10")] public int? ChineseReading { get; set; }

        public string? EmergencyTitle { get; set; }
        public string? EmergencyNRIC { get; set; }
        public string? EmergencyOccupation { get; set; }
        public string? EmergencyAddress { get; set; }
        public string? EmergencyPostcode { get; set; }
        public string? EmergencyState { get; set; }
        public string? EmergencyCountry { get; set; }
        public string? HouseholdIncome { get; set; }

        public bool? HasHealthCondition { get; set; }
        public string? HealthConditionDetails { get; set; }
        public string? HealthDocumentFileName { get; set; }

        [Range(0, 1000000, ErrorMessage = "Please enter a valid amount")]
        public decimal? SponsoredAmountPerMonth { get; set; }
        public bool? WantsFinancialAssistance { get; set; }

        public DateTime? DeclarationDate { get; set; }
        public string? GuardianName { get; set; }
        public string? GuardianNRIC { get; set; }
        public string? GuardianContact { get; set; }

        public string? CounselledBy { get; set; }
        public DateTime? CounselledDate { get; set; }
        public string? OfficeRemarks { get; set; }
        public string? EnrolledBy { get; set; }
        public string? ReceiptNo { get; set; }
        public DateTime? ReceiptDate { get; set; }

        // Sections 2 and 6 of the form, loaded by GetRegistration and saved by SubmitRegistration.
        public List<DKMStudentQualificationDTO> Qualifications { get; set; } = new List<DKMStudentQualificationDTO>();
        public List<DKMStudentSiblingDTO> Siblings { get; set; } = new List<DKMStudentSiblingDTO>();

        // The declaration tick box on the form. Not stored; SubmitRegistration records DeclarationDate when it is ticked.
        public bool DeclarationAccepted { get; set; }

        public Guid? ApprovedByUserId { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? UpdatedByUserId { get; set; }

        // display only, filled by queries
        public string? BatchName { get; set; }
        public string? ClassNames { get; set; }             // the classes (one per course) the student is in, comma separated
        public List<int> ClassIds { get; set; } = new List<int>();

        // Since 2026-10 a DKM student is a DKM enrollment (Id = TVETEnrollments.Id) of a person in the TVET student
        // list (TVETStudentId = TVETStudents.Id).
        public int TVETStudentId { get; set; }

        // Something else a save changed that the page should tell the user, e.g. that the student's K-Youth enrollment
        // was graduated because this one became Active. Display only.
        public string? Notice { get; set; }
    }
}
