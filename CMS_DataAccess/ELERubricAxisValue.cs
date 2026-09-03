using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS_DataAccess
{
    [Index(nameof(AxisId))]
    public class ELERubricAxisValue
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int AxisId { get; set; }
        [ForeignKey("AxisId")]
        public ELERubricAxis Axis { get; set; }

        [Required]
        [StringLength(200)]
        public string Label { get; set; }

        // Only meaningful when the owning axis's MatchMode is "NumericRange". MaxValue = null means unbounded (e.g. ">12").
        public decimal? MinValue { get; set; }
        public decimal? MaxValue { get; set; }

        public int DisplayOrder { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
    }
}
