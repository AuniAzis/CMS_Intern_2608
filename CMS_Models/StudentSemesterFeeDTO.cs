using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace CMS_Models
{
    public class StudentSemesterFeeDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Student is required")]
        public int StudentId { get; set; }
        public string? StudentName { get; set; }
        public string? StudentNumber { get; set; }

        [Required(ErrorMessage = "Semester is required")]
        public int SemesterId { get; set; }
        public string? SemesterName { get; set; }

        [Range(0, double.MaxValue)]
        public decimal TuitionFee { get; set; }

        [Range(0, double.MaxValue)]
        public decimal MiscFee { get; set; }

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
        /// Optional link to PaymentType lookup (e.g. Registration Fee, Tuition Fee).
        /// </summary>
        public int? PaymentTypeId { get; set; }
        public string? PaymentTypeName { get; set; }
        public string? PaymentTypeCode { get; set; }

        /// <summary>
        /// Installment option chosen for this semester fee:
        /// "A. Proposed by parent" or "B. Equally divided by month".
        /// Null = no installment plan, single full payment.
        /// </summary>
        [MaxLength(100)]
        public string? InstallmentOption { get; set; }

        /// <summary>
        /// Total invoice amount (semester end snapshot of amount to be billed).
        /// </summary>
        [Range(0, double.MaxValue)]
        public decimal InvoiceAmount { get; set; }

        /// <summary>
        /// Outstanding balance for this semester fee after all installments so far.
        /// </summary>
        public decimal OutstandingBalance { get; set; }

        /// <summary>
        /// True if any installment for this semester is already overdue.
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

        /// <summary>
        /// Monthly installments under this semester fee.
        /// </summary>
        public List<StudentSemesterFeeInstallmentDTO> Installments { get; set; } = new List<StudentSemesterFeeInstallmentDTO>();

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }

        /// <summary>
        /// Sum of Completed payment transaction amounts allocated to this semester fee.
        /// Populated by the repository; 0 when the fee was marked Paid/Pending manually with no linked payment.
        /// </summary>
        public decimal AmountPaid { get; set; }

        /// <summary>
        /// Amount still unpaid for this semester: sum of non-closed installments if an installment
        /// plan is used, otherwise the full tuition + misc fee due minus AmountPaid ("Partial"),
        /// the full amount due ("Pending"), or 0 ("Paid").
        /// </summary>
        public decimal UnpaidBalance =>
            Installments != null && Installments.Any()
                ? Installments.Where(i => i.PaymentStatus != "Closed").Sum(i => i.InstallmentAmount)
                : PaymentStatus == "Paid" ? 0
                : PaymentStatus == "Partial" ? Math.Max(0, TuitionFee + MiscFee - AmountPaid)
                : TuitionFee + MiscFee;

        public string SemesterDisplayLabel => $"{SemesterName} (Unpaid: RM {UnpaidBalance:N2})";
    }
}
