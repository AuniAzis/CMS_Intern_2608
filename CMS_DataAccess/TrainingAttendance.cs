using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;

namespace CMS_DataAccess
{
    [Index(nameof(StudentId))]
    public class TrainingAttendance
    {
        [Key]
        public int Id { get; set; }

        public int TrainingId { get; set; } // External training ID from API

        public int StudentId { get; set; }

        [StringLength(100)]
        public string? Status { get; set; } // Present, Absent, Absent with reason

        [StringLength(500)]
        public string? Comment { get; set; }

        [StringLength(500)]
        public string? ProgrammeName { get; set; }

        public DateTime? TrainingDate { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);

        public Guid? CreatedByUserId { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public Guid? UpdatedByUserId { get; set; }
    }
}
