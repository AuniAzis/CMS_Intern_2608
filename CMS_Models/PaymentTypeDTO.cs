using System;
using System.ComponentModel.DataAnnotations;

namespace CMS_Models
{
    public class PaymentTypeDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter the payment type name")]
        [MaxLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        public string Name { get; set; }

        [MaxLength(50, ErrorMessage = "Code cannot exceed 50 characters")]
        public string? Code { get; set; }

        [MaxLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        [Range(0, double.MaxValue, ErrorMessage = "Default amount cannot be negative")]
        public decimal? DefaultAmount { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }
    }

    public class PaymentTypeLookup
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Code { get; set; }
        public decimal? DefaultAmount { get; set; }
    }
}