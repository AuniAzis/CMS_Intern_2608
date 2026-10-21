using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class TVETClassScheduleDTO
    {
        public int Id { get; set; }
        public int ClassId { get; set; }
        public int RoomId { get; set; }
        public DateTime ClassDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public DateTime ClassStart { get; set; } = DateTime.UtcNow.AddHours(8);
        public DateTime ClassEnd { get; set; } = DateTime.UtcNow.AddHours(8);
        public bool IsFullDay { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? UpdatedByUserId { get; set; }

        public string ClassName { get; set; }
        public int TotalRecords { get; set; }
        public int TotalPresent { get; set; }
        public int TotalAbsent { get; set; }
        public decimal PercentagePresent { get; set; }
        public decimal PercentageAbsent { get; set; }
        public string AttendanceStatus { get; set; }
        public string Reasons { get; set; }

    }
}
