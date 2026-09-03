using CMS_DataAccess;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS_Models
{
    [Index(nameof(IsExpired))]
    public class AnnouncementDTO
    {
        [Key] public int Id { get; set; }
        public string? Title { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
        public bool? IsPublicAnnouncement { get; set; } = false;

        public DateTime? ExpiryDate { get; set; } = DateTime.UtcNow.AddMonths(3);
        public bool? IsExpired { get; set; } = false;

        public DateTime DateCreated { get; set; } = DateTime.UtcNow.AddHours(8);
        public DateTime? DateUpdated { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? CreatedByUserId { get; set; }
    }
}
