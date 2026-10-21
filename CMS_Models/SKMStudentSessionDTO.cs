using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    // One class session as one student sees it: a timetable entry plus their attendance, any leave
    // application for it, and whether they may apply for leave now. Filled by
    // SKMAttendanceSessionRepository.GetAllForStudent; read only.
    public class SKMStudentSessionDTO
    {
        public int SKMAttendanceSessionId { get; set; }
        public int SKMClassId { get; set; }
        public string? ClassName { get; set; }
        public Guid InstructorId { get; set; }
        public DateTime SessionDate { get; set; }
        public string Session { get; set; }               // Morning / Afternoon
        public string SessionTime { get; set; }           // e.g. "8:00 AM - 12:00 PM"
        public string? Topic { get; set; }
        public string? Venue { get; set; }

        public string? AttendanceStatus { get; set; }     // NULL = not marked yet
        public int? LeaveApplicationId { get; set; }
        public string? LeaveStatus { get; set; }
        public string? LeaveType { get; set; }

        public DateTime LeaveWindowOpens { get; set; }
        public DateTime LeaveWindowCloses { get; set; }
        public bool CanApplyLeave { get; set; }
        public string? CannotApplyReason { get; set; }    // why CanApplyLeave is false, for the student
    }
}
