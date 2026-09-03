using System;

namespace CMS_Models
{
    public class TrainingCourseDTO
    {
        public int Id { get; set; }
        public int ExternalId { get; set; }
        public string? ProgrammeName { get; set; }
        public string? CategoryName { get; set; }
        public string? TrainingType { get; set; }
        public string? Provider { get; set; }
        public string? Trainers { get; set; }
        public string? Status { get; set; }
        public string? ProgressStatus { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? RegDue { get; set; }
        public decimal Duration { get; set; }
        public string? Venue { get; set; }
        public string? Location { get; set; }
        public int MaxPax { get; set; }
        public int StudentMaxPax { get; set; }
        public decimal Cost { get; set; }
        public string? CostType { get; set; }
        public DateTime? SessionStart { get; set; }
        public DateTime? SessionEnd { get; set; }
        public DateTime SyncedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? SyncedByUserId { get; set; }
    }
}
