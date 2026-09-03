using System;
using System.ComponentModel.DataAnnotations;

namespace CMS_Models
{
    /// <summary>
    /// DTO for student finance suspension/unsuspension records
    /// </summary>
    public class StudentFinanceSuspensionDTO
    {
        public int Id { get; set; }

        [Required]
        public int StudentId { get; set; }
        public string? StudentName { get; set; }
        public string? StudentNumber { get; set; }

        [Required]
        public int SemesterId { get; set; }
        public string? SemesterName { get; set; }

        /// <summary>
        /// Action type: Suspended, Unsuspended
        /// </summary>
        [MaxLength(20)]
        public string Action { get; set; } = "Suspended";

        public bool IsSystemDisabled { get; set; }
        public bool IsMoodleSuspended { get; set; }
        public bool MoodleActionSuccess { get; set; }

        [MaxLength(500)]
        public string? Remarks { get; set; }

        public DateTime ActionDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? ActionByUserId { get; set; }
    }
}
