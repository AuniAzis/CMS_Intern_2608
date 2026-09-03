using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class VisitorEventDTO
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Event name cannot be empty!")]
        public string VisitorEventName { get; set; }
        public int LevelId { get; set; } = 1;
        
        public DateTime StartDate { get; set; } = DateTime.UtcNow;

        public DateTime EndDate { get; set; } = DateTime.UtcNow;
        public string DayVisit { get; set; }

        [Required(ErrorMessage = "Please select visitor type!")]
        public int EventId { get; set; }
        
        [Required(ErrorMessage = "Please select time frame!")]
        public int TimeFrame { get; set; }
        
        [Required(ErrorMessage = "Visit purpose cannot be empty!")]
        public string VisitPurpose { get; set; }
        public int Status { get; set; } = 1;
        public Guid ApproverId { get; set; }
        public DateTime ApprovalDate { get; set; }
        public Guid CreatedByUserId { get; set; }
        public DateTime CreatedTime { get; set; }
        public DateTime UpdatedTime { get; set; }
        public Guid UpdatedByUserId { get; set; }
        public string? VRSupdate { get; set; }

        public Guid? ApprovalToken { get; set; }
        public DateTime? ApprovalTokenExpiresUtc { get; set; }
        public DateTime? ApprovalTokenConsumedUtc { get; set; }

    }
}
