using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    // One DKM student's absence and warning-letter position. Filled by DKMWarningLetterRepository; read only.
    public class DKMAbsenceSummaryDTO
    {
        public int DKMStudentId { get; set; }
        public string? StudentName { get; set; }
        public string? StudentNumber { get; set; }
        public string? EduEmail { get; set; }
        public string? Programme { get; set; }
        public string? StudentStatus { get; set; }
        public List<int> DKMClassIds { get; set; } = new List<int>();   // the classes the student is in
        public string? ClassName { get; set; }            // their intake (batch), or else their classes
        public Guid InstructorId { get; set; }            // the intake's head instructor, or else the instructor of their latest class
        public int? LatestClassId { get; set; }           // the class of their latest absence, or else their latest class
        public int? BatchId { get; set; }                 // their intake, whose head instructor and buddies get a copy of a letter
        // The days of absence at which each letter is due for the student's programme (Programme page, or else the module's
        // default), by letter type.
        public Dictionary<string, double> LetterThresholds { get; set; } = new Dictionary<string, double>();

        // Sessions marked Absent: those without approved leave count towards the letters, excused ones don't.
        public List<DKMAttendanceDTO> UnexcusedAbsences { get; set; } = new List<DKMAttendanceDTO>();
        public int ExcusedSessions { get; set; }
        public double AbsenceDays { get; set; }

        public List<DKMWarningLetterDTO> Letters { get; set; } = new List<DKMWarningLetterDTO>();
        public string? NextLetterType { get; set; }       // the next letter in order, or null once FW has been sent
        public bool NextLetterDue { get; set; }           // its threshold has been reached
    }
}
