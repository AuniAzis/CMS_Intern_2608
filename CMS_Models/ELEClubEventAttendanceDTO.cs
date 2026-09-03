using System;

namespace CMS_Models
{
    public class ELEClubEventAttendanceDTO
    {
        public int Id { get; set; }
        public int ClubEventId { get; set; }
        public int StudentId { get; set; }
        public string Status { get; set; } = "Attended";
        public DateTime? CheckedInDate { get; set; }
        public bool PointsAwarded { get; set; } = false;
        public DateTime? PointsAwardedDate { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }

        // Display-only
        public string? StudentName { get; set; }
        public string? StudentNumber { get; set; }
        public bool IsProgrammeEligible { get; set; }
    }
}
