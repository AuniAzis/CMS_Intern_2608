using System;
using System.ComponentModel.DataAnnotations;

namespace CMS_Models
{
    /// <summary>
    /// DTO for default semester breakdown of a tuition fee record.
    /// </summary>
    public class TuitionFeeBreakdownDTO
    {
        public int Id { get; set; }

        [Required]
        public int TuitionFeeId { get; set; }

        [Required(ErrorMessage = "Intake is required")]
        public int IntakeId { get; set; }
        public string? IntakeName { get; set; }

        [Required(ErrorMessage = "Semester number is required")]
        [Range(1, 10, ErrorMessage = "Semester number must be between 1 and 10")]
        public int SemesterNumber { get; set; }

        [Range(0, double.MaxValue)]
        public decimal SemesterTuitionFee { get; set; }

        [Range(0, double.MaxValue)]
        public decimal SemesterMiscFee { get; set; }

        /// <summary>
        /// Display label e.g. "Semester 1"
        /// </summary>
        public string SemesterLabel => $"Semester {SemesterNumber}";

        /// <summary>
        /// Total for this semester (tuition + misc)
        /// </summary>
        public decimal SemesterTotal => SemesterTuitionFee + SemesterMiscFee;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }
    }
}
