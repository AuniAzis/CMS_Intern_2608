using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS_DataAccess
{
    public class SemesterCourseOffered
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ProgrammeId { get; set; }
        [ForeignKey("ProgrammeId")]
        public Programme Programme { get; set; }

        [Required]
        public int SemesterId { get; set; }
        [ForeignKey("SemesterId")]
        public Semester Semester { get; set; }

        [Required]
        public int CourseId { get; set; }
        [ForeignKey("CourseId")]
        public Course Course { get; set; }

        public DateTime CreatedDate { get; set; }
        public Guid CreatedByUserId { get; set; }

        // HOP scheduling fields
        public Guid? LecturerId { get; set; }
        public Guid? SecondLecturerId { get; set; }
        public int NumStudents { get; set; }
        public int LectureSessions { get; set; }
        public int TutorialSessions { get; set; }
        public int PracticalSessions { get; set; }
        public string? Remark { get; set; }
        public string? IntakeIds { get; set; } // Comma-separated intake IDs selected by HOP
    }
}
