using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    [Index(nameof(SchoolId))]
    [Index(nameof(SemesterId))]
    [Index(nameof(ClassId))]
    public class Enrollment
    {
        [Key]
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int? SchoolId { get; set; }
        public int? ProgrammeId { get; set; }
        [ForeignKey("ProgrammeId")]
        public Programme Programme { get; set; }

        public ICollection<EnrollmentClass> EnrollmentClasses { get; set; }
        public int? SemesterId { get; set; }
        public int? ClassId { get; set; }
        public string Status { get; set; } = "Pending";
        public string? EnrollmentType { get; set; }
        public string? Remarks { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }
        public DateTime? AcceptanceDate { get; set; }
        public DateTime? ConditionalAcceptanceDate { get; set; }
        public string? ModeOfStudy { get; set; }
        public double? Duration { get; set; }
        public int? IntakeId { get; set; }
        [ForeignKey("IntakeId")]
        public Intake Intake { get; set; }
        public string? StudentNumber { get; set; }
        public bool IsVerifyRegistra { get; set; } = false;
        public DateTime? DateVerifyRegsitra { get; set; }
        public bool IsVerifyFinance { get; set; } = false;
        public DateTime? DateVerifyFinance { get; set; }
        public DateTime? OfferLetterDate { get; set; }

        // Prospect self-registration: EA confirmation step, ordered before Finance/Registry verification.
        public bool IsSelfRegistered { get; set; } = false;
        public string? RegistrationCode { get; set; }
        public Guid? PicEAUserId { get; set; }
        public bool IsVerifyEA { get; set; } = false;
        public DateTime? DateVerifyEA { get; set; }
        public bool HoldResult { get; set; }
        public DateTime? RegistrationDate { get; set; }
        public DateTime? GraduatedDate { get; set; }

        // Final Certificate serial number (e.g. "VCLG0001") - typed in manually by Registry once the
        // enrollment is marked Graduated, matching whatever pre-numbered certificate stock is used.
        public string? SerialNo { get; set; }

        // One-time link sent to a prospective student (who has no account yet) to accept their offer.
        public Guid? AcceptanceToken { get; set; }
        public DateTime? AcceptanceTokenExpiresUtc { get; set; }
        public DateTime? AcceptanceTokenConsumedUtc { get; set; }
    }
}
