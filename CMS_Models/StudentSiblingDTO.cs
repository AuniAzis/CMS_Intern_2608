using System;
using System.ComponentModel.DataAnnotations;

namespace CMS_Models
{
    public class StudentSiblingDTO
    {
        public int Id { get; set; }
        
        public int StudentId { get; set; }
        
        [Required(ErrorMessage = "Name is required")]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;
        
        [StringLength(50)]
        public string? Relationship { get; set; } // e.g., Brother, Sister, Step-brother, Step-sister
        
        public int? Age { get; set; }
        
        [StringLength(200)]
        public string? SchoolOrCompanyName { get; set; } // Name of School/Company

        public int? LinkedStudentId { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        
        public Guid? CreatedByUserId { get; set; }
        
        public DateTime? UpdatedDate { get; set; }
        
        public Guid? UpdatedByUserId { get; set; }
    }
}
