using System;
using System.ComponentModel.DataAnnotations;

namespace CMS_Models
{
    public class ScholarshipTypeDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter the scholarship name")]
        [MaxLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        public string Name { get; set; }

        [MaxLength(50, ErrorMessage = "Code cannot exceed 50 characters")]
        public string? Code { get; set; }

        [MaxLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }

        /// <summary>
        /// Discount type: "Percentage" or "FixedAmount"
        /// </summary>
        [Required(ErrorMessage = "Please select a discount type")]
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
        [Range(0, 4.0, ErrorMessage = "GPA must be between 0 and 4.0")]
        public decimal? MinimumGpa { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }

        /// <summary>
        /// Display string for the discount type
        /// </summary>
        public string DiscountTypeDisplay => DiscountType == "Percentage" 
            ? "Percentage (%)" 
            : "Fixed Amount (RM)";
    }

    public class ScholarshipTypeLookup
    {
        public int ScholarshipTypeId { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string DiscountType { get; set; }
        public bool IsStackable { get; set; }
        public bool IsGpaBased { get; set; }
        public decimal? MinimumGpa { get; set; }

        public string DisplayName => string.IsNullOrEmpty(Code) ? Name : $"{Name} ({Code})";
    }
}
