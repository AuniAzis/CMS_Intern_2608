using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    // A leave application from a DKM student for one class session, decided by the class's instructors, the head instructor of
    // its batch or the TVET registry.
    // One application per student per session (a rejected one can't be resubmitted, as in the CMS absent form).
    [Index(nameof(DKMStudentId))]
    [Index(nameof(DKMStudentId), nameof(DKMAttendanceSessionId), IsUnique = true)]
    [Index(nameof(DKMClassId))]
    [Index(nameof(Status))]
    public class DKMLeaveApplication
    {
        [Key]
        public int Id { get; set; }
        public int DKMStudentId { get; set; }
        public int? DKMClassId { get; set; }                // class of the session; routes the application to that instructor
        public int? DKMAttendanceSessionId { get; set; }    // the class session the leave is for
        public DateTime LeaveDate { get; set; }             // the session's date
        public string Session { get; set; }                 // DKMConstants.LeaveSession_* (Morning = AM, Afternoon = PM)
        public double Days { get; set; }                    // DKMConstants.LeaveDaysFor(Session)
        public string LeaveType { get; set; }               // DKMConstants.LeaveType_*
        public string? Reason { get; set; }
        public string? MCFileName { get; set; }             // blob name in "vacmsdb"
        public string Status { get; set; } = DKMConstants.LeaveStatus_Pending;
        public string? DecisionRemarks { get; set; }
        public Guid? DecidedByUserId { get; set; }
        public DateTime? DecidedDate { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? UpdatedByUserId { get; set; }
    }
}
