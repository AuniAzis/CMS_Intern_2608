using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    // One student's attendance for one SKMAttendanceSession.
    [Index(nameof(SKMAttendanceSessionId), nameof(SKMStudentId), IsUnique = true)]
    [Index(nameof(SKMStudentId))]
    public class SKMAttendance
    {
        [Key]
        public int Id { get; set; }
        public int SKMAttendanceSessionId { get; set; }
        public int SKMStudentId { get; set; }
        public string? Status { get; set; }                 // SKMConstants.AttendanceStatus_*; NULL = not marked yet
        public string? Remarks { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? UpdatedByUserId { get; set; }
    }
}
