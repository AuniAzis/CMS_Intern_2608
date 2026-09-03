using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS_Models
{
    public class CrmActivityDTO
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Remarks { get; set; } = String.Empty;

        //public int? ByUserId { get; set; }  // who acted?
        public Guid? ByUserGuid { get; set; }  // who acted?

        // Reference to CRM Issue
        public int CrmIssueId { get; set; }
        [ForeignKey("CrmIssueId")]
        public CrmIssueDTO? CrmIssue { get; set; }

        public DateTime? CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public DateTime? UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? CreatedByUserId { get; set; }  // Created by which counsellor


    }
}
