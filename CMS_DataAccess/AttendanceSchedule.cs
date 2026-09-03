using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    public class AttendanceSchedule
    {
        [Key]
        public int Id{ get; set; }
        public int? RoomId { get; set; }
        public int ClassId { get; set; }
        public DateTime AttendanceDate { get; set; }
        public DateTime TimeStart { get; set; }
        public DateTime TimeEnd { get; set; }
        public string ClassType { get; set; }
        public string? Description { get; set; }
        public Guid CreatedByUserId { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid UpdatedByUserId { get; set; }
        public DateTime UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public int? ClassTimetableId { get; set; }
        public bool CalculateAttendance { get; set; }
        public string? SubGroup { get; set; }
    }
}
