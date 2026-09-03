using System;

namespace CMS_Models
{
    public class StudentCourseSelectionDTO
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int EnrollmentId { get; set; }
        public int CourseId { get; set; }
        public string CourseCode { get; set; } = "";
        public string CourseName { get; set; } = "";
        public int CreditHour { get; set; }
        public int SemesterId { get; set; }
        public int ProgrammeId { get; set; }
        public DateTime CreatedDate { get; set; }
        public Guid CreatedByUserId { get; set; }
    }
}
