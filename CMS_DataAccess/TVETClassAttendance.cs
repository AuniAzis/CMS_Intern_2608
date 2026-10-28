using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    public class TVETClassAttendance
    {
        public int Id { get; set; }
        public int TVETScheduleId { get; set; }
        public int TVETStudentId { get; set; }              // the person
        public int? TVETEnrollmentId { get; set; }          // the enrollment they attended under (which cohort / programme)
        public string Status { get; set; }
        public string? Reasons { get; set; }
        public string? Remarks { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? UpdatedByUserId { get; set; }
    }
}
