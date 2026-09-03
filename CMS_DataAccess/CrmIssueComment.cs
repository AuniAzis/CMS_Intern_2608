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
    public class CrmIssueComment
    {
        [Key]
        public int Id { get; set; }

        public Guid? ByUserId { get; set; }  // comment by which counsellor

        // Reference up to CRM Issue
        public int? CrmIssueId { get; set; }
        [ForeignKey("CrmIssueId")]
        public CrmIssue? CrmIssue { get; set; }

        public string? Comment { get; set; }

        public DateTime? CreatedDate { get; set; }


    }
}
