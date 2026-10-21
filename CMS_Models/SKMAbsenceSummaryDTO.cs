using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    // One SKM student's absence and warning-letter position. Filled by SKMWarningLetterRepository; read only.
    public class SKMAbsenceSummaryDTO
    {
        public int SKMStudentId { get; set; }
        public string? StudentName { get; set; }
        public string? StudentNumber { get; set; }
        public string? EduEmail { get; set; }
        public string? Programme { get; set; }
        public string? StudentStatus { get; set; }
        public int? SKMClassId { get; set; }
        public string? ClassName { get; set; }
        public Guid InstructorId { get; set; }

        // The letters count every absence, the same as the leave balance's Absence Days
        // (SKMLeaveApplicationRepository.GetLeaveBalance): approved leave plus sessions marked Absent without approved leave.
        public List<SKMAttendanceDTO> UnexcusedAbsences { get; set; } = new List<SKMAttendanceDTO>();   // marked Absent, no approved leave
        public int ExcusedSessions { get; set; }                                                        // marked Absent, on approved leave
        public List<SKMLeaveApplicationDTO> ApprovedLeave { get; set; } = new List<SKMLeaveApplicationDTO>();
        public double ApprovedLeaveDays { get; set; }
        public double AbsentWithoutLeaveDays { get; set; }   // 0.5 day per unexcused session
        public double AbsenceDays { get; set; }              // ApprovedLeaveDays + AbsentWithoutLeaveDays

        public List<SKMWarningLetterDTO> Letters { get; set; } = new List<SKMWarningLetterDTO>();
        public string? NextLetterType { get; set; }       // the next letter in order, or null once FW has been sent
        public bool NextLetterDue { get; set; }           // its threshold has been reached
    }
}
