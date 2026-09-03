using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS_DataAccess
{
    public class StudentSemesterFee
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int StudentId { get; set; }
        [ForeignKey("StudentId")]
        public Student Student { get; set; }

        [Required]
        public int SemesterId { get; set; }
        [ForeignKey("SemesterId")]
        public Semester Semester { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TuitionFee { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal MiscFee { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal MedicalCheckupReimbursement { get; set; }

        /// <summary>
        /// Payment status: Paid, Pending, Partial
        /// </summary>
        [MaxLength(20)]
        public string PaymentStatus { get; set; } = "Pending";

        [MaxLength(500)]
        public string? Remarks { get; set; }

        [MaxLength(100)]
        public string? InvoiceNumber { get; set; }

        // --- NEW: Payment Type & Installment plan support ---

        /// <summary>
        /// Optional link to PaymentType lookup (e.g. Registration Fee, Tuition Fee, Shuttle Payment).
        /// </summary>
        public int? PaymentTypeId { get; set; }
        [ForeignKey("PaymentTypeId")]
        public PaymentType? PaymentType { get; set; }

        /// <summary>
        /// Installment option chosen for this semester fee:
        /// A. Proposed by parent
        /// B. Equally divided by month
        /// (null = no installment plan, single full payment)
        /// </summary>
        [MaxLength(100)]
        public string? InstallmentOption { get; set; }

        /// <summary>
        /// Total invoice amount (semester end snapshot of amount to be billed).
        /// Typically TuitionFee + MiscFee - MedicalCheckupReimbursement.
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal InvoiceAmount { get; set; }

        /// <summary>
        /// Outstanding balance for this semester fee after all installments paid so far.
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal OutstandingBalance { get; set; }

        /// <summary>
        /// Indicates whether any installment for this semester is already overdue.
        /// </summary>
        public bool IsDueAlready { get; set; }

        /// <summary>
        /// Semester End / Invoice date used as the base for installment scheduling.
        /// </summary>
        public DateTime? SemesterEndDate { get; set; }

        /// <summary>
        /// Total number of months in the installment plan (if applicable).
        /// </summary>
        public int? InstallmentMonths { get; set; }

        public ICollection<StudentSemesterFeeInstallment>? Installments { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }
    }
}
