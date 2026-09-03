using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS_Models
{
    public class TuitionFeeDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please select a programme")]
        public int ProgrammeId { get; set; }
        public string? ProgrammeName { get; set; }
        public string? ProgrammeCode { get; set; }

        public int? StartingSemesterId { get; set; }
        public string? StartingSemesterName { get; set; }

        public DateTime? EffectiveDate { get; set; }

        [Required(ErrorMessage = "Please enter the fee amount")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Fee amount must be greater than 0")]
        public decimal FeeAmount { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Fee per credit must be greater than 0")]
        public decimal? FeePerCredit { get; set; }

        [MaxLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Display name for dropdowns (e.g. "DMTE - June 2023 (RM 19,783.40)")
        /// </summary>
        public string? DisplayName { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }
    }

    public class TuitionFeeLookup
    {
        public int TuitionFeeId { get; set; }
        public string ProgrammeName { get; set; }
        public decimal FeeAmount { get; set; }
    }
}
