using System;
using System.ComponentModel.DataAnnotations;

namespace CMS_Models
{
    public class PaymentAllocationDTO
    {
        public int Id { get; set; }

        [Required]
        public int PaymentTransactionId { get; set; }

        public int? PaymentTypeId { get; set; }
        public string? PaymentTypeName { get; set; }

        public int? StudentSemesterFeeId { get; set; }

        public int? StudentSemesterFeeInstallmentId { get; set; }

        [MaxLength(200)]
        public string? ItemDescription { get; set; }

        [MaxLength(100)]
        public string? InvoiceNumber { get; set; }

        [MaxLength(100)]
        public string? SaleOrderNo { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
        public decimal Amount { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }
    }
}
