using System;

namespace CMS_Models
{
    public class ELEClubMemberDTO
    {
        public int Id { get; set; }
        public int ClubId { get; set; }
        public int StudentId { get; set; }
        public string Role { get; set; } = "Member";
        public string Status { get; set; } = "PendingApproval";
        public DateTime RequestedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public int? DecidedByStudentId { get; set; }
        public DateTime? DecidedDate { get; set; }
        public DateTime? LeftDate { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }

        // Display-only
        public string? ClubName { get; set; }
        public string? StudentName { get; set; }
        public string? StudentNumber { get; set; }
        public string? DecidedByStudentName { get; set; }
    }
}
