using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class ClassCourseDTO
    {
        public int Id { get; set; }
        public int ClassId { get; set; }
        public int CourseId { get; set; }
        public int ProgrammeId { get; set; }
        public DateTime CreatedDate { get; set; }
        public Guid CreatedByUserId { get; set; }
        public DateTime UpdateDate { get; set; }
        public Guid UpdatedByUserId { get; set; }

        //from class
        public int SemesterId { get; set; }
        public Guid LecturerId { get; set; }
        public string ClassName { get; set; }
        public int IntakeId { get; set; }



    }
}
