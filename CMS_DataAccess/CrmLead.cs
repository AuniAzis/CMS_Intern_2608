using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    [Index(nameof(NRIC))]
    [Index(nameof(IsActive))]
    [Index(nameof(IsClosed))]
    [Index(nameof(StudentId))]
    [Index(nameof(Market))]
    [Index(nameof(Status))]
    [Index(nameof(CrmEventId))]
    [Index(nameof(CreatedDate))]
    public class CrmLead
    {
        [Key]
        public int Id { get; set; }

        public string? Market { get; set; }  // College, Training, TVET, Internal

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
        public string? NRIC { get; set; }
        public string? Nationality { get; set; }
        public string? Passport { get; set; }
        [StringLength(50)]
        public string? Mobile { get; set; }
        public string? SocialMediaIDs { get; set; }
        public DateTime? DOB { get; set; }
        public string? Email { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsClosed { get; set; } = false;
        public string? Status { get; set; }

        // last attended by which counsellor?
        public int? LastAttendedBy { get; set; }
        public DateTime? LastAttendedDate { get; set; }

        public string? ParentsName { get; set; }
        public string? ParentsContact { get; set; }

        // Reference up to CRM School
        public int? CrmSchoolId { get; set; }
        [ForeignKey("CrmSchoolId")]
        public CrmSchool? CrmSchool { get; set; }

        // Reference up to CRM School
        public int? CrmEventId { get; set; }
        [ForeignKey("CrmEventId")]
        public CrmEvent? CrmEvent { get; set; }

        public string? AcademicAchievements { get; set; }

        public string? Remarks { get; set; }

        // Reference down to addresses
        public string? QuickAddress { get; set; }
        public ICollection<CrmLeadAddress>? Addresses { get; set; }

        // public Guid? CreatedBy { get; set; }  // created by who

        public Guid? AssignedToUserId { get; set; }  // assigned to which counsellor
        public Guid? OwnedByUserId { get; set; }  // owned by which counsellor
        public Guid? CreatedByUserId { get; set; }  // Created by which counsellor

        public DateTime? CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public DateTime? UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);

        public int? StudentId { get; set; } // link to student
        public string? Category { get; set; }
        public bool Attendance { get; set; } = true;
        public string? AreaOfInterest { get; set; }

    }

}
