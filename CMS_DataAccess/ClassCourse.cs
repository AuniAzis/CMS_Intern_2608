using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    public class ClassCourse
    {
        public int Id { get; set; }

        [ForeignKey("ClassId")]
        public int ClassId { get; set; }

        [ForeignKey("CourseId")]
        public int CourseId { get; set; }

        [ForeignKey("ProgrammeId")]
        public int ProgrammeId { get; set; }
        public DateTime CreatedDate { get; set; }
        public Guid CreatedByUserId { get; set; }
        public DateTime UpdateDate { get; set; }
        public Guid UpdatedByUserId { get; set; }

        public Class Class { get; set; }
        public Course Course { get; set; }
        
        [ForeignKey("IntakeId")]
        public int IntakeId { get; set; }
    }
}
