using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS_DataAccess
{
    /// <summary>
    /// Records when a student's Moodle access is suspended/unsuspended due to an
    /// incomplete SSI Survey. Unlike StudentFinanceSuspension, this only ever
    /// affects Moodle access - the student's CMS login stays open so they can
    /// still log in and submit the survey themselves.
    /// </summary>
    public class StudentSurveySuspension
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int StudentId { get; set; }
        [ForeignKey("StudentId")]
        public Student Student { get; set; }

        [Required]
        public int SSISurveyId { get; set; }
        [ForeignKey("SSISurveyId")]
        public SSISurvey SSISurvey { get; set; }

        /// <summary>
        /// Action type: Suspended, Unsuspended
        /// </summary>
        [Required]
        [MaxLength(20)]
        public string Action { get; set; } = "Suspended";

        /// <summary>
        /// Result of the Moodle suspension/unsuspension API call
        /// </summary>
        public bool MoodleActionSuccess { get; set; }

        [MaxLength(500)]
        public string? Remarks { get; set; }

        public DateTime ActionDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? ActionByUserId { get; set; }
    }
}
