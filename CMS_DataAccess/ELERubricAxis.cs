using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS_DataAccess
{
    [Index(nameof(GroupId))]
    public class ELERubricAxis
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int GroupId { get; set; }
        [ForeignKey("GroupId")]
        public ELERubricGroup Group { get; set; }

        // "Row" | "Column"
        [Required]
        [StringLength(20)]
        public string AxisRole { get; set; }

        [Required]
        [StringLength(200)]
        public string Name { get; set; }

        // "NumericRange" - matched by falling inside a value's Min/Max bracket (e.g. Hours)
        // "ExactSelect" - matched by picking a value directly from a dropdown (e.g. Post Held)
        [Required]
        [StringLength(50)]
        public string MatchMode { get; set; } = "ExactSelect";

        public int DisplayOrder { get; set; }

        public ICollection<ELERubricAxisValue> AxisValues { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }
    }
}
