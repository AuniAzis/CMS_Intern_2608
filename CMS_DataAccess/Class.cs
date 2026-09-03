using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    public class Class
    {
        [Key]
        public int Id { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public bool IsFavorites { get; set; }

        public bool IsActive { get; set; } = true;
        public Guid LecturerId { get; set; }
        public Guid? SecondMarkerId { get; set; }
        public Guid? CoachId { get; set; }
        public int SemesterId { get; set; }
        [ForeignKey("SemesterId")]
        public Semester Semester { get; set; }

        public int CourseId { get; set; }
        [ForeignKey("CourseId")]
        public Course Course { get; set; }
        public string Intake { get; set; }
        public Guid? SecondLecturerId { get; set; }

    }
}
