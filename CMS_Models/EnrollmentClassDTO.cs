using CMS_DataAccess;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class EnrollmentClassDTO
    {
        public int Id { get; set; }
        public int EnrollmentId { get; set; }
        [ForeignKey("EnrollmentId")]
        public Enrollment Enrollment { get; set; }
        public int StudentId { get; set; }
        public string StudentNumber { get; set; }
        public int ClassId { get; set; }
        public int SemesterId { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedBy { get; set; }
        public double TotalScore { get; set; }
        public AttendanceStudentDTO attendanceStudent { get; set; }
        public PloResultDTO PloResult { get; set; }
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public string CourseCode { get; set; }
        public string GradeObtain { get; set; }
        public double GradePointObtain { get; set; }
        public double FinalScore { get; set; }
        public int CreditHour { get; set; }
        public double GPxCH { get; set; }
        public string ClassName { get; set; }
        public string Code { get; set; }
        public string Remarks { get; set; }
        public bool IsTransfered { get; set; }
        public int? OldClassId { get; set; }
        public bool IsRetakeClass { get; set; }
        public double FinalMarks { get; set; }
        public bool IsResit { get; set; }
        public bool IsRetake { get; set; }
        public string? SubGroup { get; set; }
    }
}
