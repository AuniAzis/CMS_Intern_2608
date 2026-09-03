using System;
using System.ComponentModel.DataAnnotations;

namespace CMS_Models
{
    /// <summary>
    /// DTO for student SSI survey Moodle suspension/unsuspension records
    /// </summary>
    public class StudentSurveySuspensionDTO
    {
        public int Id { get; set; }

        [Required]
        public int StudentId { get; set; }
        public string? StudentName { get; set; }
        public string? StudentNumber { get; set; }

        [Required]
        public int SSISurveyId { get; set; }
        public string? SSISurveyTitle { get; set; }

        /// <summary>
        /// Action type: Suspended, Unsuspended
        /// </summary>
        [MaxLength(20)]
        public string Action { get; set; } = "Suspended";

        public bool MoodleActionSuccess { get; set; }

        [MaxLength(500)]
        public string? Remarks { get; set; }

        public DateTime ActionDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? ActionByUserId { get; set; }
    }
}
