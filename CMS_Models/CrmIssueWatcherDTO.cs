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
    public class CrmIssueWatcherDTO
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public Guid ByUserId { get; set; }  // who acted?
        public bool IsActive { get; set; } = true;

        // Reference to CRM Issue
        public int CrmIssueId { get; set; }
        [ForeignKey("CrmIssueId")]
        public CrmIssueDTO? CrmIssue { get; set; }

        public DateTime? CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public DateTime? UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
    }
}
