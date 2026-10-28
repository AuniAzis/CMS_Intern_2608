using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    // A TVET student: one row per person (found by IC number), with one TVETEnrollments row per programme they take,
    // TVET (K-Youth, ADI...) and SKM / DKM alike. Personal details live here; programme, cohort, student number, badge
    // and status live on the enrollment.
    public class TVETStudent
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string NRIC { get; set; }                    // IC or passport number; unique per person (checked with a dash- and space-free key)
        public string Mobile { get; set; }
        public string? PersonalEmail { get; set; }
        public string? Gender { get; set; }                 // TVETConstants.Gender_*
        public string? Race { get; set; }
        public string? Religion { get; set; }
        public string? Address { get; set; }
        public string? EmergencyName { get; set; }
        public string? EmergencyRelationship { get; set; }
        public string? EmergencyMobile { get; set; }
        public string? EmergencyEmail { get; set; }

        // ----- Personal details from the SKM / DKM registration form (all optional) -----
        public DateTime? DateOfBirth { get; set; }
        public string? Nationality { get; set; }
        public string? Postcode { get; set; }
        public string? State { get; set; }
        public string? HomeNo { get; set; }
        public string? Country { get; set; }
        public string? MaritalStatus { get; set; }

        // Language proficiency, 1 to 10
        public int? EnglishSpeaking { get; set; }
        public int? EnglishWriting { get; set; }
        public int? EnglishReading { get; set; }
        public int? MalaySpeaking { get; set; }
        public int? MalayWriting { get; set; }
        public int? MalayReading { get; set; }
        public int? ChineseSpeaking { get; set; }
        public int? ChineseWriting { get; set; }
        public int? ChineseReading { get; set; }

        // Emergency contact (name, relationship, mobile and email are above) and household
        public string? EmergencyTitle { get; set; }         // Mr / Mrs / Ms
        public string? EmergencyNRIC { get; set; }
        public string? EmergencyOccupation { get; set; }
        public string? EmergencyAddress { get; set; }
        public string? EmergencyPostcode { get; set; }
        public string? EmergencyState { get; set; }
        public string? EmergencyCountry { get; set; }
        public string? HouseholdIncome { get; set; }        // SKMConstants.HouseholdIncome_*

        // Health
        public bool? HasHealthCondition { get; set; }
        public string? HealthConditionDetails { get; set; }
        public string? HealthDocumentFileName { get; set; }

        // Documents (blob names in Azure Storage)
        public string? PhotoFileName { get; set; }
        public string? ICCopyFileName { get; set; }
        public string? ResultSheetFileName { get; set; }    // academic (SPM) result sheet
        public string? SchoolLeavingCertFileName { get; set; }   // Sijil Berhenti Sekolah
        public string? SKML3CertFileName { get; set; }      // Sijil Kemahiran Malaysia (SKM L3), asked for by the DKM form
        public string? OtherDocumentFileName { get; set; }
        public string? OtherDocumentDescription { get; set; }

        // The parent / guardian who signs the registration form with the student
        public string? GuardianName { get; set; }
        public string? GuardianNRIC { get; set; }
        public string? GuardianContact { get; set; }

        public ICollection<TVETEnrollment> Enrollments { get; set; } = new List<TVETEnrollment>();   // lets a person and their enrollment be saved in one SaveChanges

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? UpdatedByUserId { get; set; }
    }
}
