using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS_DataAccess
{
    public class StudentStudyPlan
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int StudentId { get; set; }
        [ForeignKey("StudentId")]
        public Student Student { get; set; }

        [Required]
        public int CourseId { get; set; }
        [ForeignKey("CourseId")]
        public Course Course { get; set; }

        /// <summary>
        /// The semester sequence number (1, 2, 3, ...) representing which semester of the student's study this course falls in.
        /// </summary>
        [Required]
        public int SemesterSequence { get; set; }

        /// <summary>
        /// Whether this is an elective course.
        /// </summary>
        public bool IsElective { get; set; }

        /// <summary>
        /// Optional remarks or notes.
        /// </summary>
        [MaxLength(500)]
        public string? Remarks { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }
    }
}
