using System;
using System.ComponentModel.DataAnnotations;

namespace CMS_Models
{
    public class StudentEmploymentDTO
    {
        public int Id { get; set; }

        public int StudentId { get; set; }

        [StringLength(50)]
        public string EmploymentStatus { get; set; } = "Unknown";

        public DateTime UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
    }
}
