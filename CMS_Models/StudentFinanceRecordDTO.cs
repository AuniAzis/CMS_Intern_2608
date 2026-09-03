using System;
using System.ComponentModel.DataAnnotations;

namespace CMS_Models
{
    /// <summary>
    /// One-time student-level finance record (Epicor total, sale order, etc.)
    /// </summary>
    public class StudentFinanceRecordDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Student is required")]
        public int StudentId { get; set; }
        public string? StudentName { get; set; }
        public string? StudentNumber { get; set; }

        [Range(0, double.MaxValue)]
        public decimal TotalTuitionFeeInEpicor { get; set; }

        /// <summary>
        /// Total amount the student needs to pay across their whole programme. Read-only in the
        /// UI - always recalculated from StudentSemesterFee records, never hand-edited.
        /// </summary>
        public decimal TotalPayableAmount { get; set; }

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
