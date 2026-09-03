using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS_DataAccess
{
    [Index(nameof(ClubId))]
    [Index(nameof(Status))]
    public class ELEClubEvent
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ClubId { get; set; }
        [ForeignKey("ClubId")]
        public ELEClub Club { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        public string? Description { get; set; }

        public DateTime EventDate { get; set; }
        public TimeSpan? StartTime { get; set; }
        public TimeSpan? EndTime { get; set; }

        [StringLength(200)]
        public string? Venue { get; set; }

        public int? MaxPax { get; set; }

        // Set directly for events not scored under the Participation rubric; when
        // RubricGroupId is set, this becomes the cached result of the rubric lookup
        // (Hours x LearningOutcomeCount against the group's matrix) instead of manual entry.
        public decimal PointsValue { get; set; } = 0;

        public int? RubricGroupId { get; set; }
        [ForeignKey("RubricGroupId")]
        public ELERubricGroup? RubricGroup { get; set; }
        public decimal? Hours { get; set; }
        public int? LearningOutcomeCount { get; set; }

        // "AutoOnAttendance" | "Manual"
        [Required]
        [StringLength(50)]
        public string PointAwardMode { get; set; } = "Manual";

        // "Draft" | "Published" | "Completed" | "Cancelled"
        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "Draft";

        [Required]
        public int CreatedByStudentId { get; set; }
        [ForeignKey("CreatedByStudentId")]
        public Student CreatedByStudent { get; set; }

        public ICollection<ELEClubEventRegistration> ClubEventRegistrations { get; set; }
        public ICollection<ELEClubEventAttendance> ClubEventAttendances { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }
    }
}
