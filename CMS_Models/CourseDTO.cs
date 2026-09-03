using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class CourseDTO
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Please enter code.")]
        public string Code { get; set; }
        
        [Required(ErrorMessage = "Please enter name.")]
        public string Name { get; set; }
        public string? Description { get; set; }
        public bool IsFavorites { get; set; }
        public string? ImageUrl { get; set; }

        [Required(ErrorMessage = "Please enter credit hour")]
        [Range(1, int.MaxValue, ErrorMessage = "Please enter credit hour")]
        public int CreditHour { get; set; }
        public bool IsActive { get; set; } = true;

        [Required(ErrorMessage = "Please select programme")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select programme")]
        public int ProgrammeId { get; set; }
        [ForeignKey("ProgrammeId")]
        public ProgrammeDTO Programme { get; set; }
        public Guid LecturerId { get; set; }
        public Guid? SecondMarkerId { get; set; }
        public Guid? CoachId { get; set; }
        public string CourseProg { get; set; }

        // Prerequisite course
        public int? PrerequisiteCourseId { get; set; }

    }
}
