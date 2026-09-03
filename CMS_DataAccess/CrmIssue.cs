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
    [Index(nameof(DateOfNextAction))]
    [Index(nameof(Status))]
    public class CrmIssue
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public int? Priority { get; set; } = 2; // medium. All High, Medium, Low, Blocker

        public string? Type { get; set; } // Task, following up, etc.
        [Required]
        public string Title { get; set; } = String.Empty;
        public string? Description { get; set; }
        public DateTime? DateOfNextAction { get; set; }

        public Guid? AssignedToUserId { get; set; }  // assigned to which counsellor
        public Guid? OwnedByUserId { get; set; }  // owned by which counsellor
        public Guid? CreatedByUserId { get; set; }  // Created by which counsellor

        // Reference up to CRM Lead
        public int? CrmLeadId { get; set; }
        [ForeignKey("CrmLeadId")]
        public CrmLead? CrmLead { get; set; }

        public string? Status { get; set; }
        public bool IsClosed { set; get; } = false;
        public string? Remarks { set; get; } = string.Empty;

        public DateTime? CreatedDate { get; set; } 
        public DateTime? UpdatedDate { get; set; }


    }
}
