using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class SKMClassDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter class name")]
        public string Name { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select programme")]
        public int ProgrammeId { get; set; }                // Programmes.Id: the class's programme

        public Guid InstructorId { get; set; }
        public Guid? SecondInstructorId { get; set; }
        public int? TVETCompanyId { get; set; }             // the intake (batch); fixed once the class is created
        public int? SKMDKMCourseId { get; set; }            // the course; fixed once the class is created
        public bool IsActive { get; set; } = true;
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? UpdatedByUserId { get; set; }

        // display only, filled by queries
        public int StudentCount { get; set; }
        public string? IntakeName { get; set; }
        public string? CourseCode { get; set; }
        public string? CourseName { get; set; }
        public string? Programme { get; set; }              // the programme's name
    }
}
