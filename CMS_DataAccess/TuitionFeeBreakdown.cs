using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS_DataAccess
{
    /// <summary>
    /// Default semester-by-semester breakdown for a TuitionFee record, per intake.
    /// E.g. Semester 1 Tuition = 4688, Semester 1 MISC = 1140, Semester 2 Tuition = 2637, etc.
    /// </summary>
    public class TuitionFeeBreakdown
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int TuitionFeeId { get; set; }
        [ForeignKey("TuitionFeeId")]
        public TuitionFee TuitionFee { get; set; }

        [Required]
        public int IntakeId { get; set; }
        [ForeignKey("IntakeId")]
        public Intake Intake { get; set; }

        /// <summary>
        /// Semester sequence number (1, 2, 3, 4, 5...)
        /// </summary>
        [Required]
        public int SemesterNumber { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal SemesterTuitionFee { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal SemesterMiscFee { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }
    }
}
