using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;

namespace CMS_DataAccess
{
    [Index(nameof(StudentId))]
    public class TrainingApplication
    {
        [Key]
        public int Id { get; set; }

        public int StudentId { get; set; }

        public int TrainingId { get; set; } // External training ID from API

        [StringLength(500)]
        public string? ProgrammeName { get; set; }

        [StringLength(200)]
        public string? TrainingType { get; set; }

        [StringLength(200)]
        public string? Provider { get; set; }

        public DateTime? TrainingStartDate { get; set; }

        public DateTime? TrainingEndDate { get; set; }

        [StringLength(200)]
        public string? Venue { get; set; }

        [StringLength(100)]
        public string? Status { get; set; } // Applied, Approved, Rejected, Cancelled

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);

        public Guid? CreatedByUserId { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public Guid? UpdatedByUserId { get; set; }
    }
}
