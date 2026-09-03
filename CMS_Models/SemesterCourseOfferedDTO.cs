using System;

namespace CMS_Models
{
    public class SemesterCourseOfferedDTO
    {
        public int Id { get; set; }
        public int ProgrammeId { get; set; }
        public string ProgrammeName { get; set; }
        public int SemesterId { get; set; }
        public string SemesterName { get; set; }
        public int CourseId { get; set; }
        public string CourseCode { get; set; }
        public string CourseName { get; set; }
        public int CreditHour { get; set; }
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
