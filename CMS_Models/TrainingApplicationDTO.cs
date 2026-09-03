using System;

namespace CMS_Models
{
    public class TrainingApplicationDTO
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int TrainingId { get; set; }
        public string? ProgrammeName { get; set; }
        public string? TrainingType { get; set; }
        public string? Provider { get; set; }
        public DateTime? TrainingStartDate { get; set; }
        public DateTime? TrainingEndDate { get; set; }
        public string? Venue { get; set; }
        public string? Status { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }

        // Display-only
        public string? StudentName { get; set; }
        public string? StudentNumber { get; set; }
    }
}
