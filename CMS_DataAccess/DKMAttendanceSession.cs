using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    // One dated class session (Morning or Afternoon). It is both the student's timetable entry and
    // the session attendance is taken for, and leave is applied against it.
    [Index(nameof(DKMClassId), nameof(SessionDate), nameof(Session), IsUnique = true)]
    public class DKMAttendanceSession
    {
        [Key]
        public int Id { get; set; }
        public int DKMClassId { get; set; }
        public DateTime SessionDate { get; set; }           // date only
        public string Session { get; set; }                 // DKMConstants.AttendanceSession_*
        public string? Topic { get; set; }                  // shown on the student timetable
        public string? Venue { get; set; }                  // shown on the student timetable
        public string? Remarks { get; set; }
        public ICollection<DKMAttendance> DKMAttendances { get; set; } = new List<DKMAttendance>();  // lets a session and its rows be saved in one SaveChanges
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? UpdatedByUserId { get; set; }
    }
}
