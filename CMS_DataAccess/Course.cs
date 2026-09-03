using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    public class Course
    {
        [Key]
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public bool IsFavorites { get; set; }
        public string? ImageUrl { get; set; }
        public int CreditHour { get; set; }
        public bool IsActive { get; set; } = true;
        public Guid LecturerId { get; set; }
        public Guid? SecondMarkerId { get; set; }
        public Guid? CoachId { get; set; }

        // Prerequisite course
        public int? PrerequisiteCourseId { get; set; }
        [ForeignKey("PrerequisiteCourseId")]
        public Course? PrerequisiteCourse { get; set; }

        // Link to parent table
        public int ProgrammeId { get; set; }
        [ForeignKey("ProgrammeId")]
        public Programme Programme { get; set; }

    }
}
