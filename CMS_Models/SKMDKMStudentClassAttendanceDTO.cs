using CMS_DataAccess;
using System;

namespace CMS_Models
{
    // One student's attendance in one SKM or DKM class, as the Student Module Attendance page lists it (like School Related's
    // Student Course Attendance): their sessions of the class held so far and how they were marked.
    public class SKMDKMStudentClassAttendanceDTO
    {
        public string Module { get; set; } = "";            // SKMDKMConstants.Module_SKM or Module_DKM
        public int StudentId { get; set; }                  // SKMStudentId / DKMStudentId: the TVETEnrollments.Id
        public string? StudentNumber { get; set; }
        public string StudentName { get; set; } = "";
        public string? Programme { get; set; }
        public int ClassId { get; set; }
        public string? ClassName { get; set; }
        public string? CourseCode { get; set; }             // none for a class made before courses
        public string? CourseName { get; set; }
        public bool ClassIsActive { get; set; }

        public int Sessions { get; set; }                   // held so far (on or before today) with a row for the student
        public int Present { get; set; }
        public int Late { get; set; }
        public int Absent { get; set; }
        public int OnLeave { get; set; }                    // of the Absent: covered by approved leave
        public int Unmarked => Sessions - Present - Late - Absent;
        public int Marked => Present + Late + Absent;

        // As on the student's My Attendance page: Present and Late out of the marked sessions.
        public double PercentagePresent => Marked == 0 ? 0 : Math.Round((Present + Late) * 100.0 / Marked, 2);
        public double PercentageAbsent => Marked == 0 ? 0 : Math.Round(Absent * 100.0 / Marked, 2);
    }
}
