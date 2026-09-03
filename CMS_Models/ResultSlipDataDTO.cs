using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class ResultSlipDataDTO
    {

        public int Id { get; set; }
        public int SemesterId { get; set; }
        public int StudentId { get; set; }
        public double GPA { get; set; }
        public double? CGPA { get; set; }
        public DateTime? ProbationLetterSentDate { get; set; }

    }

    public class Transcript
    {
        public int StudentId { get; set; }
        public int SemesterId { get; set; }
        public int ProgrammeId { get; set; }
        public int EnrollmentId { get; set; }
    }
}
