using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    public class ProgrammePlan
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int IntakeId { get; set; }
        [ForeignKey("IntakeId")]
        public Intake Intake { get; set; }

        [Required]
        public int ProgrammeId { get; set; }
        [ForeignKey("ProgrammeId")]
        public Programme Programme { get; set; }

        public int SemSeq { get; set; }

        [Required]
        public int CourseId { get; set; }
        [ForeignKey("CourseId")]
        public Course Course { get; set; }

        public DateTime CreatedDate { get; set; }
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }
        public bool IsElective { get; set; }
        public string? ElectiveGroup { get; set; }
    }
}
