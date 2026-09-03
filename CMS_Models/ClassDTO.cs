using Microsoft.EntityFrameworkCore.Query.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit.Abstractions;

namespace CMS_Models
{
    public class ClassDTO
    {
        public int Id { get; set; }
        //[Required(ErrorMessage = "Please enter code.")]
        public string? Code { get; set; }
        //[Required(ErrorMessage = "Please enter name.")]
        public string? Name { get; set; }

        public string? Description { get; set; }
        public bool IsFavorites { get; set; }
        public bool IsActive { get; set; } = true;

        [Required(ErrorMessage ="Please select lecturer")]
        public Guid LecturerId { get; set; }
        public Guid? SecondMarkerId { get; set; }
        public Guid? CoachId { get; set; }

        [Required(ErrorMessage = "Please select semester")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select semester")]
        public int SemesterId { get; set; }

        public SemesterDTO Semester { get; set; }
        public UserDTO User { get; set; }

        [Required(ErrorMessage = "Please select course")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select course")]
        public int CourseId { get; set; }

        
        public CourseDTO Course { get; set; }
        public ICollection<CourseDTO>? Courses { get; set; }

        public EnrollmentDTO Enrollment { get; set; }

        public string ClassName { get; set; }
        public int TotalStudent { get; set; }

        //[Required(ErrorMessage = "Please select intake")]
        public string Intake { get; set; }
        public string ProgrameCode { get; set; }
        public string ProgrameName { get; set; }
        public int? SchoolId { get; set; }
        public string SemName { get; set; }
        public DateTime SemResult{ get; set; }
        public DateTime SemStart{ get; set; }
        public DateTime SemEnd{ get; set; }
        public Guid? SecondLecturerId { get; set; }
        public int ProgrammeId { get; set; }
        public string DerivedName { get; set; }
    }
}
