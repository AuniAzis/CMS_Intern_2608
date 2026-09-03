using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS_DataAccess
{
    public class ScholarshipType
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [MaxLength(50)]
        public string? Code { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        /// <summary>
        /// Discount type: "Percentage" or "FixedAmount"
        /// </summary>
        [Required]
        [MaxLength(20)]
        public string DiscountType { get; set; } = "Percentage";

        /// <summary>
        /// Indicates whether this scholarship can be combined with other scholarships
        /// </summary>
        public bool IsStackable { get; set; } = false;

        /// <summary>
        /// Indicates whether this scholarship is GPA-based and may be activated/deactivated based on student results each semester
        /// </summary>
        public bool IsGpaBased { get; set; } = false;

        /// <summary>
        /// Minimum GPA required to maintain this scholarship (applicable when IsGpaBased = true)
        /// </summary>
        [Column(TypeName = "decimal(4,2)")]
        public decimal? MinimumGpa { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }
    }
}
