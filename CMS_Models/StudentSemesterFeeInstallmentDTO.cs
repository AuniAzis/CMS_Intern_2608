using System;
using System.ComponentModel.DataAnnotations;

namespace CMS_Models
{
    /// <summary>
    /// DTO for a monthly installment under a StudentSemesterFee.
    /// </summary>
    public class StudentSemesterFeeInstallmentDTO
    {
        public int Id { get; set; }

        public int StudentSemesterFeeId { get; set; }

        /// <summary>
        /// 1-based month sequence number (Month 1, Month 2, ...).
        /// </summary>
        public int MonthNumber { get; set; }

        /// <summary>
        /// Amount to be paid for this installment.
        /// </summary>
        [Range(0, double.MaxValue)]
        public decimal InstallmentAmount { get; set; }

        /// <summary>
        /// Outstanding balance after this installment is applied.
        /// </summary>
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
