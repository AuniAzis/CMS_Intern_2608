using System;

namespace CMS_Models
{
    public class ELEClubPointTransactionDTO
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int? ClubId { get; set; }
        public int? ClubEventId { get; set; }
        public decimal Points { get; set; }
        public string AwardMode { get; set; }

        // "EventAttendance" | "LeadershipAward"
        public string Source { get; set; } = "EventAttendance";
        public int? RubricCellId { get; set; }

        public string? Remarks { get; set; }
        public Guid AwardedByUserId { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);

        // Display-only
        public string? StudentName { get; set; }
        public string? ClubName { get; set; }
        public string? ClubEventTitle { get; set; }
    }
}
