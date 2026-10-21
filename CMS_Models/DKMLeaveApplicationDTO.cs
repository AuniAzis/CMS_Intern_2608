using CMS_DataAccess;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class DKMLeaveApplicationDTO
    {
        public int Id { get; set; }
        public int DKMStudentId { get; set; }
        public int? DKMClassId { get; set; }
        public int? DKMAttendanceSessionId { get; set; }

        // Taken from the class session when the application is made (DKMLeaveApplicationRepository.Apply)
        public DateTime? LeaveDate { get; set; }
        public string Session { get; set; } = DKMConstants.LeaveSession_AM;
        public double Days { get; set; }

        [Required(ErrorMessage = "Please select type of leave")]
        public string LeaveType { get; set; } = DKMConstants.LeaveType_Regular;

        [Required(ErrorMessage = "Please give a reason")]
        [StringLength(1000)]
        public string? Reason { get; set; }

        public string? MCFileName { get; set; }
        public string Status { get; set; } = DKMConstants.LeaveStatus_Pending;
        public string? DecisionRemarks { get; set; }
        public Guid? DecidedByUserId { get; set; }
        public DateTime? DecidedDate { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? UpdatedByUserId { get; set; }

        // display only, filled by queries
        public string? StudentName { get; set; }
        public string? StudentNumber { get; set; }
        public string? StudentEduEmail { get; set; }        public string? ClassName { get; set; }
        public string? AttendanceSession { get; set; }     // Morning / Afternoon of the linked class session
    }
}
