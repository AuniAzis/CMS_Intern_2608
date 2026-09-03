using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS_DataAccess
{
    /// <summary>
    /// Links students with their entitled scholarships
    /// </summary>
    public class StudentScholarship
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int StudentId { get; set; }
        [ForeignKey("StudentId")]
        public Student Student { get; set; }

        [Required]
        public int ScholarshipTypeId { get; set; }
        [ForeignKey("ScholarshipTypeId")]
        public ScholarshipType ScholarshipType { get; set; }

        /// <summary>
        /// Academic points/merit points that qualified for this scholarship
        /// </summary>
        [Column(TypeName = "decimal(5,2)")]
        public decimal? AcademicPoints { get; set; }

        /// <summary>
        /// Discount value - percentage (0-100) or fixed amount in RM
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountValue { get; set; }

        /// <summary>
        /// Override discount value if different from ScholarshipType default
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal? OverrideDiscountValue { get; set; }

        public string? Remarks { get; set; }

        /// <summary>
        /// Comma-separated list of active semester sequence numbers for GPA-based scholarships.
        /// E.g. "1,2,3,5" means active in semesters 1,2,3,5. Null/empty means all semesters.
        /// </summary>
        [MaxLength(200)]
        public string? ActiveSemesters { get; set; }

        /// <summary>
        /// How a fixed-amount discount is applied across semesters:
        /// "DivideEqually" (default) or "OneTime" (deducted starting from the first semester).
        /// Only applicable when the scholarship type's DiscountType is "FixedAmount".
        /// </summary>
        [MaxLength(20)]
        public string? FixedAmountDistribution { get; set; }

        /// <summary>
        /// Comma-separated list of semester sequence numbers where a "OneTime" fixed-amount discount
        /// should be deducted in full (independently, not a shared/consumed pool) - e.g. "1,3" deducts
        /// the full DiscountValue in semester 1 AND again in full in semester 3. Null/empty falls back
        /// to the legacy behavior of deducting starting from the first semester with balance carry-forward.
        /// </summary>
        [MaxLength(200)]
        public string? OneTimeDeductionSemesters { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }
    }
}
