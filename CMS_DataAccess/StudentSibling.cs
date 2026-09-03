using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS_DataAccess
{
    public class StudentSibling
    {
        [Key]
        public int Id { get; set; }
        
        public int StudentId { get; set; }
        
        [ForeignKey("StudentId")]
        public Student? Student { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;
        
        [StringLength(50)]
        public string? Relationship { get; set; } // e.g., Brother, Sister, Step-brother, Step-sister
        
        public int? Age { get; set; }
        
        [StringLength(200)]
        public string? SchoolOrCompanyName { get; set; } // Name of School/Company

        public int? LinkedStudentId { get; set; }

        [ForeignKey("LinkedStudentId")]
        public Student? LinkedStudent { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        
        public Guid? CreatedByUserId { get; set; }
        
        public DateTime? UpdatedDate { get; set; }
        
        public Guid? UpdatedByUserId { get; set; }
    }
}
