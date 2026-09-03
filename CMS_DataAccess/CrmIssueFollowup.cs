using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace CMS_DataAccess
{
    [Index(nameof(ByUserId))]
    public class CrmIssueFollowup
    {
        [Key]
        public int Id { get; set; }

        public Guid? ByUserId { get; set; }  // comment by which counsellor

        // Reference up to CRM Issue
        public int? CrmIssueId { get; set; }
        [ForeignKey("CrmIssueId")]
        public CrmIssue? CrmIssue { get; set; }

        public string? Description { get; set; }

        public Guid? CreatedByUserId { get; set; }  // Created by which counsellor
        public DateTime? CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public DateTime? UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);


    }
}
