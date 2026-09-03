using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS_DataAccess
{
    [Index(nameof(StudentId), IsUnique = true)]
    public class StudentEmployment
    {
        [Key]
        public int Id { get; set; }

        public int StudentId { get; set; }

        [ForeignKey(nameof(StudentId))]
        public Student? Student { get; set; }

        [StringLength(50)]
        public string EmploymentStatus { get; set; } = "Unknown";

        public DateTime UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
    }
}
