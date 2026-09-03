using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CMS_Models
{
    public class PaymentTransactionDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Student is required")]
        public int StudentId { get; set; }
        public string? StudentName { get; set; }
        public string? StudentNumber { get; set; }

        /// <summary>
        /// Header-level payment type, kept for backward compatibility - mirrors the first line item.
        /// </summary>
        public int? PaymentTypeId { get; set; }

        /// <summary>
        /// Display name(s) for this transaction's line items - comma-joined when there's more than one
        /// (e.g. "Tuition Fee, MISC Fee"), falling back to the header PaymentType for legacy single-type records.
        /// </summary>
        public string? PaymentTypeName { get; set; }

        /// <summary>
        /// Distinct PaymentTypeIds across this transaction's line items, used for "any line matches" filtering.
        /// </summary>
        public List<int> LineItemPaymentTypeIds { get; set; } = new List<int>();

        [Required(ErrorMessage = "Payment method is required")]
        [MaxLength(50)]
        public string? PaymentMethod { get; set; }

        [MaxLength(100)]
        public string? SaleOrderNo { get; set; }

        [MaxLength(100)]
        public string? InvoiceNumber { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
        public decimal Amount { get; set; }

        public DateTime PaymentDate { get; set; } = DateTime.UtcNow.AddHours(8);

        [MaxLength(30)]
        public string? Status { get; set; } = "Completed";

        [MaxLength(500)]
        public string? Description { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }
    }
}
