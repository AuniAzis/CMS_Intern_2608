using CMS_DataAccess;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Xunit.Abstractions;

namespace CMS_Models
{
    //public class EnrollmentDTO
    //{
    //    public int Id { get; set; }
    //    public int StudentId { get; set; }
    //    public int? SchoolId { get; set; }
    //    public int? ProgrammeId { get; set; }
    //    public string ProgrammeName { get; set; } // Added for Programme.Name
    //    public int? SemesterId { get; set; }
    //    public string SemesterName { get; set; } // Added for Semester.Name
    //    public int? ClassId { get; set; }
    //    public string ClassName { get; set; } // Added for Class.Name
    //    public string Status { get; set; } = "Pending";
    //    public string? Remarks { get; set; }
    //    public DateTime? CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
    //    public Guid? CreatedByUserId { get; set; }
    //    public DateTime? UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
    //    public Guid? UpdatedByUserId { get; set; }
    //    public DateTime? AcceptanceDate { get; set; }

    //    //class attendance related
    //    public string AttendanceStatus { get; set; }
    //    public string? ModeOfStudy { get; set; }
    //    public string? Duration { get; set; }
    //    public int? IntakeId { get; set; }
    //    public string? StudentNumber { get; set; }
    //    public string FormalName { get; set; }
    //}
    public class SemesterGroup
    {
        public int? SemesterId { get; set; } // Use this if you need to reference the ID
        public string SemesterName { get; set; }
        public DateTime? SemesterStartDate { get; set; } // Used to order real semesters chronologically
        public IEnumerable<ClassInfo> Classes { get; set; }
    }

    public class ClassInfo
    {
        public int ClassId { get; set; } // Use this if you need to reference the ID
        public string ClassName { get; set; }
        public int CourseId { get; set; } // Added so actual enrolled courses can be matched against Study Plan / Programme Plan entries
        public string CourseName { get; set; } // Added property for actual course name
        public string CourseCode { get; set; }
        public int CreditHour { get; set; }
        // Add other class-related properties here if needed
    }

    public class EnrollmentDTO
    {
        public int Id { get; set; }
        public int StudentId { get; set; }

        [Required(ErrorMessage = "School is required")]
        public int? SchoolId { get; set; }

        [Required(ErrorMessage = "Programme is required")]
        public int? ProgrammeId { get; set; }
        [ForeignKey("ProgrammeId")]
        public Programme Programme { get; set; }
        public string ProgrammeName { get; set; }
        public string? ProgrammeCode { get; set; }
        public string? ProgrammeRemark { get; set; }
        public string ProgrammeCodeWithRemark => string.IsNullOrWhiteSpace(ProgrammeRemark) ? ProgrammeCode : $"{ProgrammeCode} ({ProgrammeRemark})";

        [Required(ErrorMessage = "Starting semester is required")]
        public int? SemesterId { get; set; }
        public string SemesterName { get; set; }

        public int? ClassId { get; set; }
        public string ClassName { get; set; }

        public string Status { get; set; } = "Pending";
        public string? EnrollmentType { get; set; } = "Normal";
        public string? Remarks { get; set; }
        public DateTime? CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? UpdatedByUserId { get; set; }
        public DateTime? AcceptanceDate { get; set; }
        public string AttendanceStatus { get; set; }

        [Required(ErrorMessage = "Mode of study is required")]
        public string? ModeOfStudy { get; set; } = "Full-time";
        [Required(ErrorMessage = "Duration is required")]
        public double? Duration { get; set; } = 2.5;
        public int? IntakeId { get; set; }
        [ForeignKey("IntakeId")]
        public Intake Intake { get; set; }

        [Required(ErrorMessage = "Student Id is required")]
        public string? StudentNumber { get; set; }
        public string FormalName { get; set; } // Assuming this is the student's formal name

        public bool IsVerifyRegistra { get; set; } = false;
        public DateTime? DateVerifyRegsitra { get; set; }
        public bool IsVerifyFinance { get; set; } = false;
        public DateTime? DateVerifyFinance { get; set; }
        public DateTime? OfferLetterDate { get; set; }

        // Prospect self-registration: EA confirmation step, ordered before Finance/Registry verification.
        public bool IsSelfRegistered { get; set; } = false;
        public string? RegistrationCode { get; set; }
        public Guid? PicEAUserId { get; set; }
        public bool IsVerifyEA { get; set; } = false;
        public DateTime? DateVerifyEA { get; set; }


        // Add this to group classes by semester
        public IEnumerable<SemesterGroup> ClassesGroupedBySemester { get; set; }

        //transcript
        public string CourseName { get; set; }
        public string CourseCode { get; set; }
        public int CreditHour { get; set; }
        public string Grade { get; set; }
        public double GradePoint { get; set; }
        public double GPA { get; set; }
        public double CGPA { get; set; }
        public bool HoldResult { get; set; } = false;
        public DateTime? RegistrationDate { get; set; }
        public DateTime? GraduatedDate { get; set; }
        public string? SerialNo { get; set; }

        public Guid? AcceptanceToken { get; set; }
        public DateTime? AcceptanceTokenExpiresUtc { get; set; }
        public DateTime? AcceptanceTokenConsumedUtc { get; set; }
    }

}
