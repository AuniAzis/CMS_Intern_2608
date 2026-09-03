using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace CMS_DataAccess
{

    public class CrmSchool
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = String.Empty;
        public string? State { get; set; }

        public string? District { get; set; }
        public string? Type { get; set; }
        public string? NoOfStudents { get; set; }
        public string? NoOfTeachers { get; set; }
        public string? UrbanOrRural { get; set; } // urban or rurual, Bandar/Luar Bandar
        public string? City { get; set; }
        public string? AidedMode { get; set; } // SK or SBK
        public string? Telephone { get; set; }
        public string? Email { get; set; }
        public string? Fax { get; set; }
        public string? Postcode { get; set; }
        public string? ContactPersonName { get; set; }
        public string? ContactPersonPhone { get; set; }
        public bool? IsPartnerSchool { get; set; }

        public Guid? AssignedToUserId { get; set; }  // assigned to which counsellor
        public Guid? OwnedByUserId { get; set; }  // owned by which counsellor
        public Guid? CreatedByUserId { get; set; }  // Created by which counsellor
        public Guid? UpdatedByUserId { get; set; }  // Updated by which counsellor

        public DateTime? CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public DateTime? UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);

    }
}
