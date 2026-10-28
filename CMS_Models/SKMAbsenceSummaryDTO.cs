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
        public List<int> SKMClassIds { get; set; } = new List<int>();   // the classes the student is in
        public string? ClassName { get; set; }            // their intake (batch), or else their classes
        public Guid InstructorId { get; set; }            // the intake's head instructor, or else the instructor of their latest class
        public int? LatestClassId { get; set; }           // the class of their latest absence, or else their latest class
        public int? BatchId { get; set; }                 // their intake, whose head instructor and buddies get a copy of a letter
        // The days of absence at which each letter is due for the student's programme (Programme page, or else the module's
        // default), by letter type.
        public Dictionary<string, double> LetterThresholds { get; set; } = new Dictionary<string, double>();

        // The letters count every absence, the same as the leave balance's Absence Days
        // (SKMLeaveApplicationRepository.GetLeaveBalance): approved leave plus sessions marked Absent without approved leave,
        // plus the leave that lateness uses up (0.5 day for every 3 Late sessions).
        public List<SKMAttendanceDTO> UnexcusedAbsences { get; set; } = new List<SKMAttendanceDTO>();   // marked Absent, no approved leave
        public int ExcusedSessions { get; set; }                                                        // marked Absent, on approved leave
        public List<SKMLeaveApplicationDTO> ApprovedLeave { get; set; } = new List<SKMLeaveApplicationDTO>();
        public double ApprovedLeaveDays { get; set; }
        public double AbsentWithoutLeaveDays { get; set; }   // 0.5 day per unexcused session
        public int LateSessions { get; set; }                // marked Late, no approved leave
        public double LateDays { get; set; }                 // 0.5 day for every 3 LateSessions (SKMConstants.LateDays)
        public double AbsenceDays { get; set; }              // ApprovedLeaveDays + AbsentWithoutLeaveDays + LateDays

        public List<SKMWarningLetterDTO> Letters { get; set; } = new List<SKMWarningLetterDTO>();
        public string? NextLetterType { get; set; }       // the next letter in order, or null once FW has been sent
        public bool NextLetterDue { get; set; }           // its threshold has been reached
    }
}
