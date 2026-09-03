using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS_Models
{
    public class CrmLeadDTO
    {
        [Key]
        public int Id { get; set; }

        public string? Market { get; set; }  // College, Training, TVET, Internal

        [Required(ErrorMessage ="Please enter your name")]
        public string FormalName { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? FullName { get; set; }
        public string? ChineseName { get; set; }
        public string? Religion { get; set; }

        //public string Name { get; set; }
        public string? NickName { get; set; }

        [StringLength(1)]
        public string? Gender { get; set; }
        public string? NRIC { get; set; } = null;
        public string? Nationality { get; set; }
        public string? Passport { get; set; }
        [Required(ErrorMessage = "Please enter your contact number")]
        [StringLength(15, MinimumLength =10, ErrorMessage ="Please enter a valid phone number, must be more 10 characters long")]
        public string? Mobile { get; set; }
        public string? SocialMediaIDs { get; set; }
        [Required(ErrorMessage = "Please enter your date of birth")]
        public DateTime? DOB { get; set; }

        //[Required(ErrorMessage = "Please enter your email")]
        [EmailAddress(ErrorMessage ="Please enter a valid email address")]
        public string? Email { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsClosed { get; set; } = false;

        //[Required(ErrorMessage = "Please choose status")]
        public string? Status { get; set; } = "NoStatus";

        // last attended by which counsellor?
        public int? LastAttendedBy { get; set; }
        public DateTime? LastAttendedDate { get; set; }

        public string? ParentsName { get; set; }
        public string? ParentsContact { get; set; }

        // Reference up to CRM School
        public int? CrmSchoolId { get; set; }
        [ForeignKey("CrmSchoolId")]
        public CrmSchoolDTO? CrmSchoolDTO { get; set; }

        // Reference up to CRM School
        public int? CrmEventId { get; set; }
        [ForeignKey("CrmEventId")]
        public CrmEventDTO? CrmEventDTO { get; set; }

        public string? AcademicAchievements { get; set; }

        public string? Remarks { get; set; }

        // Reference down to addresses
        public string? QuickAddress { get; set; }
        public ICollection<CrmLeadAddressDTO>? Addresses { get; set; }

        //public Guid? CreatedBy { get; set; }  // created by who

        public Guid? AssignedToUserId { get; set; }  // assigned to which counsellor
        public Guid? OwnedByUserId { get; set; }  // owned by which counsellor
        public Guid? CreatedByUserId { get; set; }  // Created by which counsellor

        public DateTime? CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public DateTime? UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);

        public int? StudentId { get; set; } // link to student

        //[Required(ErrorMessage = "Please choose category")]
        public string? Category { get; set; } = "Student";
        public bool Attendance { get; set; } = true;

        public int? CrmIssueCount { get; set; } = 0;

        // derive string values for easy display in the page
        public string? CreatedDateString { get; set; }
        public string? UpdatedDateString { get; set; }
        public string? DOBString { get; set; }
        public string? CrmSchoolName { get; set; }
        public string? CrmEventName { get; set; }
        public int? CrmAge { get; set; }
        public bool IsSelected { get; set; }
        public string AreaOfInterest { get; set; }
        public bool HasInvalidNRICDate { get; set; }

    }
}
