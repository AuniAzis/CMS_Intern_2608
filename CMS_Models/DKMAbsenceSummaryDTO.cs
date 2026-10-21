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
        public int? DKMClassId { get; set; }
        public string? ClassName { get; set; }
        public Guid InstructorId { get; set; }

        // Sessions marked Absent: those without approved leave count towards the letters, excused ones don't.
        public List<DKMAttendanceDTO> UnexcusedAbsences { get; set; } = new List<DKMAttendanceDTO>();
        public int ExcusedSessions { get; set; }
        public double AbsenceDays { get; set; }

        public List<DKMWarningLetterDTO> Letters { get; set; } = new List<DKMWarningLetterDTO>();
        public string? NextLetterType { get; set; }       // the next letter in order, or null once FW has been sent
        public bool NextLetterDue { get; set; }           // its threshold has been reached
    }
}
