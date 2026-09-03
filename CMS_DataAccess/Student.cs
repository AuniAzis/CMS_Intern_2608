using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    [Index(nameof(NRIC))]
    [Index(nameof(IsActive))]
    [Index(nameof(BadgeId))]
    [Index(nameof(SchoolId))]
    [Index(nameof(ProgrammeId))]
    [Index(nameof(IntakeId))]
    [Index(nameof(CrmLeadId))]
    public class Student
    {
        [Key]
        public int Id { get; set; }
        public string? StudentNumber { get; set; }

        public string FormalName { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? FullName { get; set; }
        public string? ChineseName { get; set; }
        public string? Religion { get; set; }
        public string? Nationality { get; set; }
        public string? Race { get; set; }
        public string? MaritalStatus { get; set; }
        //public string Name { get; set; }
        public string? NickName { get; set; }
        [StringLength(1)]
        public string? Gender { get; set; }
        public string? NRIC { get; set; }
        public string? Passport { get; set; }
        [StringLength(50)]
        public string? Mobile { get; set; }
        [StringLength(50)]
        public string? HomePhone { get; set; }
        public string? SocialMediaIDs { get; set; }
        public DateTime? DOB { get; set; }
        public string? PersonalEmail { get; set; }
        public string? ParentEmail { get; set; } // NEW: parent/guardian email
        public bool IsActive { get; set; } = true;

        public int? SchoolId { get; set; }
        public string? AcademicAchievements { get; set; }
        public string? Remarks { get; set; }
        public string? QuickAddress { get; set; }
        public string? VitroxEmail { get; set; }

        public ICollection<StudentAddress>? Addresses { get; set; }
        public ICollection<Enrollment>? Enrollments { get; set; }

        public int? CrmLeadId { get; set; } // link to lead

        public Guid? CreatedByUserId { get; set; }  // Created by which counsellor
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }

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

        // OKU (Orang Kurang Upaya / Person with Disability) fields
        public bool IsOku { get; set; } = false;
        public string? OkuCategory { get; set; }

    }

    //INSERT INTO dbo.Students(FirstName, LastName, NickName, Gender, NRIC, Passport, Mobile, SocialMediaIDs, DOB, Email, IsActive, SchoolId) VALUES
    //('Student 1', 'Low', 'Janaka', 'M', '601234576455', 'A1023123', '0161111111', 'janakalow', '19680312', 'janaka.low@gmail.com', 1, 1)

}
