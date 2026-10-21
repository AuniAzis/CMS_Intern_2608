using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    // One student's attendance for one DKMAttendanceSession.
    [Index(nameof(DKMAttendanceSessionId), nameof(DKMStudentId), IsUnique = true)]
    [Index(nameof(DKMStudentId))]
    public class DKMAttendance
    {
        [Key]
        public int Id { get; set; }
        public int DKMAttendanceSessionId { get; set; }
        public int DKMStudentId { get; set; }
        public string? Status { get; set; }                 // DKMConstants.AttendanceStatus_*; NULL = not marked yet
        public string? Remarks { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? UpdatedByUserId { get; set; }
    }
}
