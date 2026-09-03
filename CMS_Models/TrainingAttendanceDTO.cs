using System;

namespace CMS_Models
{
    public class TrainingAttendanceDTO
    {
        public int Id { get; set; }
        public int TrainingId { get; set; }
        public int StudentId { get; set; }
        public string? Status { get; set; }
        public string? Comment { get; set; }
        public string? ProgrammeName { get; set; }
        public DateTime? TrainingDate { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }

        // Display-only
        public string? StudentName { get; set; }
        public string? StudentNumber { get; set; }
        public string? BadgeId { get; set; }
    }
}
