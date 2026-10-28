using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class TVETClassAttendanceDTO
    {
        public int Id { get; set; }
        public int TVETScheduleId { get; set; }
        public int TVETStudentId { get; set; }              // the person
        public int? TVETEnrollmentId { get; set; }          // the enrollment (cohort / programme) the row was taken under; set once, when created
        public string Status { get; set; } = "Absent";
        public string? Reasons { get; set; }
        public string? Remarks { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? UpdatedByUserId { get; set; }
        public string StudentName { get; set; }
        public DateTime ClassDate { get; set; }
        public int totalPresent { get; set; }
        public int totalAbsent { get; set; }
        public int totalClass { get; set; }
        public double PercentagePresent { get; set; }
        public double PercentageAbsent { get; set; }
        public string ClassName { get; set; }

    }
}
