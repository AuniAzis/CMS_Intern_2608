using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS_DataAccess
{
    [Index(nameof(ClubEventId), nameof(StudentId), IsUnique = true)]
    [Index(nameof(StudentId))]
    public class ELEClubEventAttendance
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

        // "Attended" | "NoShow"
        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "Attended";

        public DateTime? CheckedInDate { get; set; }

        // Guards against double-awarding points when auto-award mode fires more than once.
        public bool PointsAwarded { get; set; } = false;
        public DateTime? PointsAwardedDate { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }
    }
}
