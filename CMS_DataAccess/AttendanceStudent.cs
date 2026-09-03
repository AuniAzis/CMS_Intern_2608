using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    [Index(nameof(AttendanceScheduleId))]
    [Index(nameof(StudentId))]
    public class AttendanceStudent
    {
        [Key]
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

    }
}
