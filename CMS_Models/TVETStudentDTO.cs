using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class TVETStudentDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string StudentId { get; set; }
        public string NRIC { get; set; }
        public string Mobile { get; set; }
        public string? PersonalEmail { get; set; }
        public string? Gender { get; set; }
        public string? Race { get; set; }
        public string? Religion { get; set; }
        public int ProgrammeId { get; set; }
        public string? StudentBadge { get; set; }
        public string Status { get; set; } = "Active";
        public string? Address { get; set; }
        public string? EmergencyName { get; set; }
        public string? EmergencyRelationship { get; set; }
        public string? EmergencyMobile { get; set; }
        public string? EmergencyEmail { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? UpdatedByUserId { get; set; }
        public int CompanyId { get; set; }
        public string? CompanyName { get; set; }
        public string? ProgrammeName { get; set; }
        public int? RowCount { get; set; }

        // Id is the person (TVETStudents). StudentId, ProgrammeId, StudentBadge, Status and CompanyId (and the two names)
        // are those of one of their enrollments (TVETEnrollments): EnrollmentId, their Active one, else their latest.
        public int EnrollmentId { get; set; }
        public int EnrollmentCount { get; set; }

        // The programme ladder (TVETConstants.Programmes_InOrder): CurrentProgramme is K-Youth, SKM or DKM for the shown
        // enrollment (else that programme's name), and PreviousProgrammes those of the person's other enrollments, lowest
        // level first ("K-Youth, SKM"); null when they have no other enrollment.
        public string? CurrentProgramme { get; set; }
        public string? PreviousProgrammes { get; set; }

        // What else saving changed, for the page to tell the user (e.g. "Their other Active enrollment (K-Youth) is now
        // Graduated."); null when nothing did. Never stored.
        public string? Notice { get; set; }

    }
}
