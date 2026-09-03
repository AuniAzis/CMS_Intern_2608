using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    public class VisitorEvent
    {
        [Key]
        public int Id { get; set; }
        public string VisitorEventName { get; set; }
        public int LevelId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string DayVisit { get; set; }
        public int EventId { get; set; }
        public int TimeFrame { get; set; }
        public string VisitPurpose { get; set; }
        public int Status { get; set; }
        public Guid ApproverId { get; set; }
        public DateTime ApprovalDate { get; set; }
        public Guid CreatedByUserId { get; set; }
        public DateTime CreatedTime { get; set; }
        public DateTime UpdatedTime { get; set; }
        public Guid UpdatedByUserId { get; set; }
        public string? VRSupdate { get; set; }

        // One-time link emailed to the staff host to approve/reject a visitor - the host has no
        // reason to have a CMS account, so this can't be a login-based check.
        public Guid? ApprovalToken { get; set; }
        public DateTime? ApprovalTokenExpiresUtc { get; set; }
        public DateTime? ApprovalTokenConsumedUtc { get; set; }
    }
}
