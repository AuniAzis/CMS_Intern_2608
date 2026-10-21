using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class SKMAttendanceDTO
    {
        public int Id { get; set; }
        public int SKMAttendanceSessionId { get; set; }
        public int SKMStudentId { get; set; }
        public string? Status { get; set; }
        public string? Remarks { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? UpdatedByUserId { get; set; }

        // display only, filled by queries
        public string? StudentName { get; set; }
        public string? StudentNumber { get; set; }
        public DateTime? SessionDate { get; set; }
        public string? Session { get; set; }
        public string? ClassName { get; set; }
        public bool OnApprovedLeave { get; set; }
    }
}
