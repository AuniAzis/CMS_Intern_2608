using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    // One programme a TVET student takes (TVETEnrollments), as listed and edited on the TVET student page. SKM / DKM
    // enrollments (SKMDKMProgrammeId set) are listed there too, but are changed on their module's student page.
    public class TVETEnrollmentDTO
    {
        public int Id { get; set; }
        public int TVETStudentId { get; set; }
        public int? ProgrammeId { get; set; }               // the TVET programme (Programmes.Id)
        public int? SKMDKMProgrammeId { get; set; }         // set for an SKM or DKM enrollment
        [MaxLength(50, ErrorMessage = "The student ID can have at most 50 characters.")]
        public string? StudentNumber { get; set; }
        public string? StudentBadge { get; set; }
        public int? CompanyId { get; set; }                 // the cohort (TVETCompanies.Id)
        [Required(ErrorMessage = "Please choose the status.")]
        public string Status { get; set; } = "Active";
        public string? StatusRemarks { get; set; }
        public string? EduEmail { get; set; }               // SKM / DKM login email, shown only
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? UpdatedByUserId { get; set; }

        // Display only
        public string? ProgrammeName { get; set; }
        public string? SKMDKMProgrammeName { get; set; }
        public string? Module { get; set; }                 // "SKM" or "DKM" for an SKM / DKM enrollment
        public string? Level { get; set; }                  // K-Youth, SKM or DKM (TVETConstants.Programmes_InOrder), else the programme's name
        public string? CompanyName { get; set; }

        // What else saving changed, for the page to tell the user (e.g. "Their other Active enrollment (K-Youth) is now
        // Graduated."); null when nothing did. Never stored.
        public string? Notice { get; set; }
    }
}
