using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace CMS_Models
{
    public class StudentDTO
    {
        public int Id { get; set; }
        public string? StudentNumber { get; set; }

        [Required(ErrorMessage = "Required")]
        public string FormalName { get; set; }

        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        //public string Name { get; set; }
        public string? NickName { get; set; }
        public string? ChineseName { get; set; }
        public string? Religion { get; set; }
        public string? Nationality { get; set; }
        public string? Race { get; set; }
        public string? MaritalStatus { get; set; }

        [Required(ErrorMessage = "Required")]
        public string? Gender { get; set; }

        public string? NRIC { get; set; }
        public string? Passport { get; set; }

        [Required(ErrorMessage = "Required")]
        public string? Mobile { get; set; }
        public string? HomePhone { get; set; }
        public string? SocialMediaIDs { get; set; }
        //[Range(typeof(DateTime), "01-01-1920", "01-01-9999",
        //ErrorMessage = "Date of Birth Must be valid")]
        public DateTime? DOB { get; set; } = DateTime.Now.AddYears(-18); // to reduce clicks, usually new intakes are 18yo
        public string? PersonalEmail { get; set; }
        public string? ParentEmail { get; set; } // NEW
        public int? SchoolId { get; set; }
        public string? AcademicAchievements { get; set; }


        public bool IsActive { get; set; } = true;
        public string? Remarks { get; set; }
        public ICollection<StudentAddressDTO>? Addresses { get; set; }
        public ICollection<EnrollmentDTO>? Enrollments { get; set; }

        public int? CrmLeadId { get; set; } // link to lead

        public Guid? CreatedByUserId { get; set; }  // Created by which counsellor
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public DateTime? UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);

        public string? BadgeId { get; set; }
        public int? ProgrammeId { get; set; }
        public int? IntakeId { get; set; }
        public string? ImageUrl { get; set; }

        public bool IsVerifyRegistra { get; set; } = false;
        public DateTime? DateVerifyRegsitra { get; set; }
        public bool IsVerifyFinance { get; set; } = false;
        public DateTime? DateVerifyFinance { get; set; }
        public string? ModeOfStudy { get; set; }
        public string? Duration { get; set; }
        public int? StartSemester { get; set; }
        public bool CreditTransfer { get; set; } = false;
        public string? VitroxEmail { get; set; }
        public string? ProgrammeName { get; set; }
        public string? EnrollmentStatus { get; set; }
        public int? EducationLevelId { get; set; }

        // OKU (Orang Kurang Upaya / Person with Disability) fields
        public bool IsOku { get; set; } = false;
        public string? OkuCategory { get; set; }
    }

    public class StudentDetailsDTO
    {
        public int StudentId { get; set; }
        public string Email { get; set; }
        public string FullName { get; set; }
        public string FormalName { get; set; }
        public string ProgrammeName { get; set; }
        public string IntakeName { get; set; }
        public int? EnrollmentId { get; set; }
        public int? ProgrammeId { get; set; }
        public int? IntakeId { get; set; }
    }

}
