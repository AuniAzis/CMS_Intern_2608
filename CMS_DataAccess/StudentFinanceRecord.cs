using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS_DataAccess
{
    /// <summary>
    /// One-time student-level finance record (Epicor total, sale order, etc.)
    /// </summary>
    public class StudentFinanceRecord
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int StudentId { get; set; }
        [ForeignKey("StudentId")]
        public Student Student { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalTuitionFeeInEpicor { get; set; }

        /// <summary>
        /// Total amount the student needs to pay across their whole programme (sum of
        /// StudentSemesterFee.InvoiceAmount across all semesters). Recalculated automatically
        /// by StudentSemesterFeeRepository whenever a semester fee changes - never hand-edited.
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPayableAmount { get; set; }

        /// <summary>
        /// True for a record auto-created solely to hold TotalPayableAmount for a student who
        /// has no Epicor history entry yet. Excluded from the Epicor/Sale Order history list.
        /// </summary>
        public bool IsSystemGenerated { get; set; } = false;

        [MaxLength(100)]
        public string? SaleOrderNo { get; set; }

        [MaxLength(500)]
        public string? Remarks { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }
    }
}
