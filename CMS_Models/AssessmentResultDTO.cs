using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class AssessmentResultDTO
    {
        public int Id { get; set; }
        public int ClassId { get; set; }
        public int AssessementId { get; set; }
        public int StudentId { get; set; }
        public double Mark1st { get; set; }
        public double Result1st { get; set; }
        public double Mark2nd { get; set; }
        public double Result2nd { get; set; }
        public double Mark3rd { get; set; }
        public double Result3rd { get; set; }
        public DateTime? CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? UpdatedByUserId { get; set; }
        public string AssessmentTypeName { get; set; }
        public double Percentage { get; set; }
        public double TotalMarks { get; set; }
        public string GradeObtain { get; set; }
        public double GradePointObtain { get; set; }
        public string AssessmentTypes { get; set; }
        public string ClassName { get; set; }
        public string CloCode { get; set; }
        public string PloCode { get; set; }
        public string StudentName { get; set; }
        public string StudentNumber { get; set; }
        public string StudentNumberName { get; set; }
        public double TotalCW { get; set; }
        public double TotalFE { get; set; }
        public bool IsFinalExam { get; set; }
        public bool IsAllowResit { get; set; }
        public double Score { get; set; }
        public double POpercent { get; set; }
        public double CLOpercent { get; set; }
        public int RowSpan { get; set; }
        public double MarkResit { get; set; }
        public double ResultResit { get; set; }
        public double WeightCW { get; set; }
        public double WeightFE { get; set; }
    }

    public class StudentAssessment
    {
        public int StudentId{ get; set; }
        public string StudentName { get; set; }
        public string StudentNumber { get; set; }
        public Dictionary<string, double> Assessments { get; set; } = new Dictionary<string, double>();
        //public string Assessments { get; set; }
        public double TotalCW { get; set; }
        public double TotalFE { get; set; }
        public double AssessmentMark { get; set; }
    }

    public class AssessmentResultTest
    {
        public string StudentName { get; set; }
        public List<AssessmentTest> Assessments { get; set; }
    }

    public class AssessmentTest
    {
        public string AssessmentType { get; set; }
        public double Score { get; set; }
        public double MaxScore { get; set; } // Optional for displaying percentage
    }

    //PLO Pivot
    public class StudentPOAssessment
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public string StudentNumber { get; set; }
        public string PloCode { get; set; }
        public double AveragePO { get; set; }
        public Dictionary<string, double> PLOs { get; set; } = new Dictionary<string, double>();
        //public string Assessments { get; set; }

        public double TotalCW { get; set; }
        public double TotalFE { get; set; }

        public double AssessmentMark { get; set; }
        public int CountPass { get; set; }
        public int CountStudents { get; set; }
        public double OverallPOAttainment { get; set; }
        public double OverallPOAverage{ get; set; }
    }

    //CLO Pivot
    public class StudentCLOAssessment
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public string StudentNumber { get; set; }
        public Dictionary<string, double> CLOs { get; set; } = new Dictionary<string, double>();

    }

    public class CLOAttainment
    {
        public string CLOCode { get; set; }
        public double CLOAverageMarks { get; set; }
        public int StudentPass { get; set; }
        public double PassPercentage { get; set; } = 0.0;
    }

    public class PLOAttainment
    {
        public string PLOCode { get; set; }
        public double PLOAverageMarks { get; set; }
        public int StudentPass { get; set; }
        public double PassPercentage { get; set; } = 0.0;
    }

    //average result
    public class AverageReport
    {
        public string AssessmentTypeName { get; set; }
        public double AverageMarks { get; set; }
        public double AverageResult { get; set; }
        public int TotalStudent { get; set; }
        public double PercentPass { get; set; }
        public int StudentPass { get; set; }

    }
    
    public class PercentageStuPerformance
    {
        public int TotalStudents { get; set; }
        public double MeanTotalCW { get; set; }
        public double MeanTotalFE { get; set; }
        public double MeanTotalMarks { get; set; }
        public double StdDev { get; set; }
        public double PassingRate { get; set; }
        public double MeanTotalCWPer { get; set; }
        public double MeanTotalFEPer { get; set; }
        public double GapCWFE { get; set; }

    }

    //distribution
    public class Distribution
    {
        public string GradeObtain { get; set; }
        public int GradeCount { get; set; }
        public double PercentageFE { get; set; }
        public int TotalStudentCount { get; set; }
    }

    //PLO by semester for each student
    public class StudentPLOBySemester
    {
        public int EnrollmentId { get; set; }
        public int StudentId { get; set; }
        public string StudentNumber { get; set; }
        public string StudentName { get; set; }
        public int PloTypeId { get; set; }
        public string PloCode { get; set; }
        public int SemesterId { get; set; }
        public string SemesterName { get; set; }
        public double PLOPercentage { get; set; }
    }

    //PLO summary by semester (aggregated)
    public class PLOSemesterSummary
    {
        public int PloTypeId { get; set; }
        public string PloCode { get; set; }
        public int SemesterId { get; set; }
        public string SemesterName { get; set; }
        public int TotalStudents { get; set; }
        public int CountPass { get; set; }
        public double AveragePLO { get; set; }
        public double PassPercentage { get; set; }
    }
}
