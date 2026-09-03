using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS_Models
{
    public class CrmEventDTO
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter name..")]
        public string Name { get; set; } = String.Empty;

        // Reference to CRM Issue
        public int CrmEventCategoryId { get; set; }
        [ForeignKey("CrmEventCategoryId")]
        public CrmEventCategoryDTO? CrmEventCategory { get; set; }

        public DateTime? EventDate { get; set; }
        public DateTime? EventEndDate { get; set; }

        public Guid? CreatedByUserId { get; set; }  // Created by which counsellor
        public DateTime? CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }

    }
}
