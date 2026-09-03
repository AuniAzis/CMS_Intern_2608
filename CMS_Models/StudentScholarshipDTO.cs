using System;
using System.ComponentModel.DataAnnotations;

namespace CMS_Models
{
    /// <summary>
    /// DTO for Student Scholarship assignments
    /// </summary>
    public class StudentScholarshipDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please select a student")]
        public int StudentId { get; set; }
        public string? StudentName { get; set; }
        public string? StudentNumber { get; set; }

        [Required(ErrorMessage = "Please select a scholarship type")]
        public int ScholarshipTypeId { get; set; }
        public string? ScholarshipName { get; set; }
        public string? ScholarshipCode { get; set; }
        public string? DiscountType { get; set; }
        public decimal DiscountValue { get; set; }

        /// <summary>
        /// Academic points/merit points that qualified for this scholarship
        /// </summary>
        public decimal? AcademicPoints { get; set; }

        /// <summary>
        /// Override discount value if different from ScholarshipType default
        /// </summary>
        public decimal? OverrideDiscountValue { get; set; }

        public string? Remarks { get; set; }

        /// <summary>
        /// Comma-separated list of active semester sequence numbers for GPA-based scholarships.
        /// E.g. "1,2,3,5" means active in semesters 1,2,3,5. Null/empty means all semesters.
        /// </summary>
        public string? ActiveSemesters { get; set; }

        /// <summary>
        /// How a fixed-amount discount is applied across semesters:
        /// "DivideEqually" (default) or "OneTime" (deducted starting from the first semester).
        /// Only applicable when DiscountType is "FixedAmount".
        /// </summary>
        public string? FixedAmountDistribution { get; set; }

        /// <summary>
        /// Comma-separated list of semester sequence numbers where a "OneTime" fixed-amount discount
        /// should be deducted in full (independently, not a shared/consumed pool) - e.g. "1,3" deducts
        /// the full DiscountValue in semester 1 AND again in full in semester 3. Null/empty falls back
        /// to the legacy behavior of deducting starting from the first semester with balance carry-forward.
        /// </summary>
        public string? OneTimeDeductionSemesters { get; set; }

        /// <summary>
        /// Whether the scholarship type is GPA-based (populated from ScholarshipType)
        /// </summary>
        public bool IsGpaBased { get; set; }

        /// <summary>
        /// Minimum GPA required (populated from ScholarshipType)
        /// </summary>
        public decimal? MinimumGpa { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }

        /// <summary>
        /// Effective discount value (override or default from scholarship type)
        /// </summary>
        public decimal EffectiveDiscountValue => OverrideDiscountValue ?? DiscountValue;

        /// <summary>
        /// Display string for the effective discount
        /// </summary>
        public string EffectiveDiscountDisplay => DiscountType == "Percentage"
            ? $"{EffectiveDiscountValue:N2}%"
            : $"RM {EffectiveDiscountValue:N2}";

        /// <summary>
        /// Display string for the fixed-amount distribution mode
        /// </summary>
        public string FixedAmountDistributionDisplay => FixedAmountDistribution == "OneTime"
            ? "One-time"
            : "Split per sem";
    }

    /// <summary>
    /// DTO for Student Finance Summary view
    /// </summary>
    public class StudentFinanceSummaryDTO
    {
        // Student Information
        public int StudentId { get; set; }
        public string StudentNumber { get; set; }
        public string StudentName { get; set; }
        public string VitroxEmail { get; set; }

        // Intake & Programme Information
        public int? IntakeId { get; set; }
        public string IntakeName { get; set; }
        public int? ProgrammeId { get; set; }
        public string ProgrammeName { get; set; }
        public string ProgrammeCode { get; set; }

        // Enrollment Information
        public int? EnrollmentId { get; set; }
        public int? StartingSemesterId { get; set; }
        public string EnrollmentStatus { get; set; }
        public string ModeOfStudy { get; set; }
        public DateTime? RegistrationDate { get; set; }

        // Tuition Fee Information
        public decimal TuitionFeeAmount { get; set; }

        // Academic Points
        public decimal? AcademicPoints { get; set; }

        // Scholarship Information
        public string EntitledScholarships { get; set; }
        public decimal ScholarshipAmount { get; set; }
        public string ScholarshipDetails { get; set; }

        // Total Calculation
        public decimal TotalTuitionFee => TuitionFeeAmount - ScholarshipAmount;
    }
}
