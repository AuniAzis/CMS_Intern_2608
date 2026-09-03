using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class FinalResultDTO
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int ClassId { get; set; }
        public double FinalCW { get; set; }
        public double FinalFE { get; set; }
        public double FinalMarks { get; set; }
        public string Grade { get; set; }
        public double GradePoint { get; set; }
        public bool IsResit { get; set; } = false;
        public bool IsRetake { get; set; } = false ;
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }
        public double GPxCH { get; set; }
        public string CourseName { get; set; }
        public string CourseCode { get; set; }
        public int CreditHour { get; set; }
        public int CourseId { get; set; }
        public string StudentName { get; set; }
        public string StudentNumber { get; set; }
        public int ProgrammeId { get; set; }
        public double CGPA { get; set; }
        public double GPA { get; set; }
        public double TotalGP { get; set; }
        public int IntakeId { get; set; }

    }

    public class StudentResultFinal
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public string StudentNumber { get; set; }
        public Dictionary<string, ResultDetail> CourseCode { get; set; } = new Dictionary<string, ResultDetail>();
        //public string Assessments { get; set; }
        public double TotalCW { get; set; }
        public double TotalFE { get; set; }
        public double AssessmentMark { get; set; }
        public double CGPA { get; set; }
        public double GPA { get; set; }
        public double TotalGP { get; set; }
    }

    public class ResultDetail
    {
        public double FinalMarks { get; set; }
        public string GradeObtain { get; set; }
        public double GradePointObtain { get; set; }
        public double GPxCH { get; set; }
    }


}
