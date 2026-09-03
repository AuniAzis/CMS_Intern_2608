using System;

namespace CMS_Models
{
    public class ELEClubEventRegistrationDTO
    {
        public int Id { get; set; }
        public int ClubEventId { get; set; }
        public int StudentId { get; set; }
        public string Status { get; set; } = "Registered";
        public DateTime RegisteredDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }

        // Display-only
        public string? StudentName { get; set; }
        public string? StudentNumber { get; set; }
        public string? EventTitle { get; set; }
    }
}
