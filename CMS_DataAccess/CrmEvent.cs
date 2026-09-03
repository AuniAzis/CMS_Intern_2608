using System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    [Index(nameof(Id))]
    [Index(nameof(EventDate))]
    [Index(nameof(CrmEventCategoryId))]
    public class CrmEvent
    {
        [Key]
        public int Id { get; set; }

        //[StringLength(10)]
        //public string Code { get; set; }
        [Required]
        public string Name { get; set; } = String.Empty;

        // Reference to CRM Issue
        public int CrmEventCategoryId { get; set; }
        [ForeignKey("CrmEventCategoryId")]
        public CrmEventCategory? CrmEventCategory { get; set; }

        public DateTime? EventDate { get; set; }
        public DateTime? EventEndDate { get; set; }

        public Guid? CreatedByUserId { get; set; }  // Created by which counsellor
        public DateTime? CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }

    }
}
