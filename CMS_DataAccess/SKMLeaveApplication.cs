using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    // A leave application from an SKM student for one class session, decided by the class's instructors, the head instructor
    // of its batch or the TVET registry.
    // One application per student per session (a rejected one can't be resubmitted, as in the CMS absent form).
    [Index(nameof(SKMStudentId))]
    [Index(nameof(SKMStudentId), nameof(SKMAttendanceSessionId), IsUnique = true)]
    [Index(nameof(SKMClassId))]
    [Index(nameof(Status))]
    public class SKMLeaveApplication
    {
        [Key]
        public int Id { get; set; }
        public int SKMStudentId { get; set; }
        public int? SKMClassId { get; set; }                // class of the session; routes the application to that instructor
        public int? SKMAttendanceSessionId { get; set; }    // the class session the leave is for
        public DateTime LeaveDate { get; set; }             // the session's date
        public string Session { get; set; }                 // SKMConstants.LeaveSession_* (Morning = AM, Afternoon = PM)
        public double Days { get; set; }                    // SKMConstants.LeaveDaysFor(Session)
        public string LeaveType { get; set; }               // SKMConstants.LeaveType_*
        public string? Reason { get; set; }
        public string? MCFileName { get; set; }             // blob name in "vacmsdb"
        public string Status { get; set; } = SKMConstants.LeaveStatus_Pending;
        public string? DecisionRemarks { get; set; }
        public Guid? DecidedByUserId { get; set; }
        public DateTime? DecidedDate { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? UpdatedByUserId { get; set; }
    }
}
