using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS_DataAccess
{
    public class PaymentAllocation
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int PaymentTransactionId { get; set; }
        [ForeignKey("PaymentTransactionId")]
        public PaymentTransaction PaymentTransaction { get; set; }

        /// <summary>
        /// One line item of a PaymentTransaction - a single transaction can have several
        /// (e.g. one invoice covering Tuition Fee + MISC Fee), each with its own PaymentType and Amount.
        /// </summary>
        public int? PaymentTypeId { get; set; }
        [ForeignKey("PaymentTypeId")]
        public PaymentType? PaymentType { get; set; }

        /// <summary>
        /// Which semester fee this line item pays toward. Only set for Tuition/MISC Fee type lines;
        /// null for line items not tied to a semester (e.g. shuttle, registration, retake fees).
        /// </summary>
        public int? StudentSemesterFeeId { get; set; }
        [ForeignKey("StudentSemesterFeeId")]
        public StudentSemesterFee? StudentSemesterFee { get; set; }

        /// <summary>
        /// Optional: which specific installment this allocation pays toward, if the fee is on an installment plan.
        /// </summary>
        public int? StudentSemesterFeeInstallmentId { get; set; }
        [ForeignKey("StudentSemesterFeeInstallmentId")]
        public StudentSemesterFeeInstallment? StudentSemesterFeeInstallment { get; set; }

        [MaxLength(200)]
        public string? ItemDescription { get; set; }

        /// <summary>
        /// Invoice number specific to this line item's fee type - different fee types on the same
        /// transaction (e.g. Tuition Fee vs MISC Fee) can be billed under different invoice numbers.
        /// </summary>
        [MaxLength(100)]
        public string? InvoiceNumber { get; set; }

        /// <summary>
        /// Sale Order number specific to this line item's fee type - different fee types on the same
        /// transaction can be raised under different Sale Orders in Epicor.
        /// </summary>
        [MaxLength(100)]
        public string? SaleOrderNo { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }
    }
}
