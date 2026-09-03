using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class AttendanceStudentDTO
    {
        public int Id { get; set; }
        public int AttendanceScheduleId { get; set; }
        public int StudentId { get; set; }
        public string? Status { get; set; }
        public bool WithDoc { get; set; } = false;
        public string? DocFileName { get; set; }
        public string? Comment { get; set; }
        public Guid CreatedByUserId { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid UpdatedByUserId { get; set; }
        public DateTime UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public int totalPresent { get; set; }
        public int totalAbsent { get; set; }
        public int totalClass { get; set; }
        public string ClassType { get; set; }
        
        public DateTime AttendanceDate { get; set; }
        public DateTime TimeStart { get; set; }
        public DateTime TimeEnd { get; set; }

        public EnrollmentClassDTO enrollmentClassDTO { get; set; }

        public string StdName { get; set; }
        public string StudentNumber { get; set; }
        public double PercentagePresent { get; set; }
        public double PercentageAbsent { get; set; }
        public int ClassId { get; set; }
    }
}
