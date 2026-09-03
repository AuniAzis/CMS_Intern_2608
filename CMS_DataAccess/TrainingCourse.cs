using System;
using System.ComponentModel.DataAnnotations;

namespace CMS_DataAccess
{
    public class TrainingCourse
    {
        [Key]
        public int Id { get; set; }

        public int ExternalId { get; set; } // API training ID

        [StringLength(500)]
        public string? ProgrammeName { get; set; }

        [StringLength(200)]
        public string? CategoryName { get; set; }

        [StringLength(200)]
        public string? TrainingType { get; set; }

        [StringLength(300)]
        public string? Provider { get; set; }

        [StringLength(500)]
        public string? Trainers { get; set; }

        [StringLength(100)]
        public string? Status { get; set; }

        [StringLength(100)]
        public string? ProgressStatus { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public DateTime? RegDue { get; set; }

        public decimal Duration { get; set; }

        [StringLength(200)]
        public string? Venue { get; set; }

        [StringLength(200)]
        public string? Location { get; set; }

        public int MaxPax { get; set; }

        public int StudentMaxPax { get; set; }

        public decimal Cost { get; set; }

        [StringLength(100)]
        public string? CostType { get; set; }

        public DateTime? SessionStart { get; set; }

        public DateTime? SessionEnd { get; set; }

        public DateTime SyncedDate { get; set; } = DateTime.UtcNow.AddHours(8);

        public Guid? SyncedByUserId { get; set; }
    }
}
