using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS_DataAccess
{
    /// <summary>
    /// Monthly installment record under a StudentSemesterFee.
    /// Represents one row (e.g. Month 1, Month 2, ...) in the installment plan
    /// captured in the finance Excel sheet.
    /// </summary>
    public class StudentSemesterFeeInstallment
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int StudentSemesterFeeId { get; set; }
        [ForeignKey("StudentSemesterFeeId")]
        public StudentSemesterFee StudentSemesterFee { get; set; }

        /// <summary>
        /// 1-based month sequence number (Month 1, Month 2, ...).
        /// </summary>
        public int MonthNumber { get; set; }

        /// <summary>
        /// Amount to be paid for this installment.
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal InstallmentAmount { get; set; }

        /// <summary>
        /// Outstanding balance after this installment is applied.
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal OutstandingBalance { get; set; }

        /// <summary>
        /// Due / scheduled date for this installment.
        /// </summary>
        public DateTime? DueDate { get; set; }

        /// <summary>
        /// Actual paid date (if paid).
        /// </summary>
        public DateTime? PaidDate { get; set; }

        /// <summary>
        /// Payment status: Pending, Closed (Paid), Overdue.
        /// </summary>
        [MaxLength(20)]
        public string PaymentStatus { get; set; } = "Pending";

        [MaxLength(500)]
        public string? Remarks { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }
    }
}
