using System;
using System.ComponentModel.DataAnnotations;

namespace CMS_Models
{
    public class ELEClubEventDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please select a club.")]
        public int ClubId { get; set; }

        [Required(ErrorMessage = "Please enter the event title.")]
        [StringLength(200)]
        public string Title { get; set; }

        public string? Description { get; set; }

        [Required(ErrorMessage = "Please enter the event date.")]
        public DateTime EventDate { get; set; }
        public TimeSpan? StartTime { get; set; }
        public TimeSpan? EndTime { get; set; }

        public string? Venue { get; set; }

        public int? MaxPax { get; set; }

        public decimal PointsValue { get; set; } = 0;

        public int? RubricGroupId { get; set; }
        public decimal? Hours { get; set; }
        public int? LearningOutcomeCount { get; set; }

        public string PointAwardMode { get; set; } = "Manual";

        public string Status { get; set; } = "Draft";

        public int CreatedByStudentId { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }

        // Display-only
        public string? ClubName { get; set; }
        public string? CreatedByStudentName { get; set; }
        public int RegisteredCount { get; set; }
        public string? RubricGroupName { get; set; }
    }
}
