using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS_DataAccess
{
    // Append-only ledger - a student's total points is SUM(Points); corrections are made
    // by inserting an offsetting row, never by editing or deleting history.
    [Index(nameof(StudentId))]
    [Index(nameof(ClubId))]
    [Index(nameof(ClubEventId))]
    public class ELEClubPointTransaction
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int StudentId { get; set; }
        [ForeignKey("StudentId")]
        public Student Student { get; set; }

        // Null for Leadership awards not tied to any club (e.g. university-wide Student
        // Representative Council posts).
        public int? ClubId { get; set; }
        [ForeignKey("ClubId")]
        public ELEClub? Club { get; set; }

        // Null for Leadership awards not tied to a specific event (e.g. Office Bearer posts).
        public int? ClubEventId { get; set; }
        [ForeignKey("ClubEventId")]
        public ELEClubEvent? ClubEvent { get; set; }

        public decimal Points { get; set; }

        // "Auto" | "Manual"
        [Required]
        [StringLength(50)]
        public string AwardMode { get; set; }

        // "EventAttendance" | "LeadershipAward"
        [Required]
        [StringLength(50)]
        public string Source { get; set; } = "EventAttendance";

        // Traces back to the rubric matrix entry that produced this award, when applicable.
        public int? RubricCellId { get; set; }
        [ForeignKey("RubricCellId")]
        public ELERubricCell? RubricCell { get; set; }

        public string? Remarks { get; set; }

        public Guid AwardedByUserId { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
    }
}
