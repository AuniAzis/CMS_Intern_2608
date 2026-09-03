using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS_Models
{
    public class CrmIssueFollowupDTO
    {
        [Key]
        public int Id { get; set; }

        public Guid? ByUserId { get; set; }  // comment by which counsellor

        // Reference up to CRM Issue
        public int? CrmIssueId { get; set; }
        [ForeignKey("CrmIssueId")]
        public CrmIssueDTO? CrmIssue { get; set; }

        public string? Description { get; set; }

        public Guid? CreatedByUserId { get; set; }  // Created by which counsellor
        public DateTime? CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public DateTime? UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
    }
}
