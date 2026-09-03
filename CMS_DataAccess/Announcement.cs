using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS_DataAccess
{
    [Index(nameof(IsExpired))]
    public class Announcement
    {
        [Key] public int Id { get; set; }
        public string? Title { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
        public bool? IsPublicAnnouncement { get; set; } = false;

        public DateTime? ExpiryDate { get; set; } 
        public bool? IsExpired { get; set; } = false;

        public DateTime DateCreated { get; set; } = DateTime.UtcNow.AddHours(8);
        public DateTime? DateUpdated { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? CreatedByUserId { get; set; }
    }
}
