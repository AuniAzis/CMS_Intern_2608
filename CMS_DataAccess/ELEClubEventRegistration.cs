using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS_DataAccess
{
    [Index(nameof(ClubEventId), nameof(StudentId), IsUnique = true)]
    [Index(nameof(StudentId))]
    public class ELEClubEventRegistration
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ClubEventId { get; set; }
        [ForeignKey("ClubEventId")]
        public ELEClubEvent ClubEvent { get; set; }

        [Required]
        public int StudentId { get; set; }
        [ForeignKey("StudentId")]
        public Student Student { get; set; }

        // "Registered" | "Cancelled"
        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "Registered";

        public DateTime RegisteredDate { get; set; } = DateTime.UtcNow.AddHours(8);

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }
    }
}
