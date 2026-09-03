using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS_DataAccess
{
    /// <summary>
    /// Records when a student is disabled/suspended due to pending payment.
    /// Tracks both system disable and Moodle suspension actions.
    /// </summary>
    public class StudentFinanceSuspension
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int StudentId { get; set; }
        [ForeignKey("StudentId")]
        public Student Student { get; set; }

        [Required]
        public int SemesterId { get; set; }
        [ForeignKey("SemesterId")]
        public Semester Semester { get; set; }

        /// <summary>
        /// Action type: Suspended, Unsuspended
        /// </summary>
        [Required]
        [MaxLength(20)]
        public string Action { get; set; } = "Suspended";

        /// <summary>
        /// Whether the student was disabled in the CMS system
        /// </summary>
        public bool IsSystemDisabled { get; set; }

        /// <summary>
        /// Whether the student was suspended in Moodle
        /// </summary>
        public bool IsMoodleSuspended { get; set; }

        /// <summary>
        /// Result of the Moodle suspension API call
        /// </summary>
        public bool MoodleActionSuccess { get; set; }

        [MaxLength(500)]
        public string? Remarks { get; set; }

        public DateTime ActionDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? ActionByUserId { get; set; }
    }
}
