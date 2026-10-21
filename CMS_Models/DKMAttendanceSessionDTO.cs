using CMS_DataAccess;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class DKMAttendanceSessionDTO
    {
        public int Id { get; set; }
        public int DKMClassId { get; set; }

        [Required(ErrorMessage = "Please select the session date")]
        public DateTime? SessionDate { get; set; } = DateTime.UtcNow.AddHours(8).Date;

        [Required(ErrorMessage = "Please select session")]
        public string Session { get; set; } = DKMConstants.AttendanceSession_Morning;

        public string? Topic { get; set; }
        public string? Venue { get; set; }
        public string? Remarks { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? UpdatedByUserId { get; set; }

        // display only, filled by queries
        public int TotalStudents { get; set; }
        public int TotalMarked { get; set; }
        public int TotalPresent { get; set; }
        public int TotalLate { get; set; }
        public int TotalAbsent { get; set; }
    }
}
