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
    public class CrmIssueCommentDTO
    {
        [Key]
        public int Id { get; set; }

        public Guid? ByUserId { get; set; }  // comment by which counsellor

        // Reference up to CRM Issue
        public int? CrmIssueId { get; set; }
        [ForeignKey("CrmIssueId")]
        public CrmIssueDTO? CrmIssue { get; set; }

        public string? Comment { get; set; }

        public DateTime? CreatedDate { get; set; }
    }
}
