using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS_DataAccess
{
    [Index(nameof(ClubId), nameof(StudentId), IsUnique = true)]
    [Index(nameof(StudentId))]
    public class ELEClubMember
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ClubId { get; set; }
        [ForeignKey("ClubId")]
        public ELEClub Club { get; set; }

        [Required]
        public int StudentId { get; set; }
        [ForeignKey("StudentId")]
        public Student Student { get; set; }

        // "Leader" | "Officer" | "Member"
        [Required]
        [StringLength(50)]
        public string Role { get; set; } = "Member";

        // "PendingApproval" | "Active" | "Rejected" | "Left" | "Removed"
        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "PendingApproval";

        public DateTime RequestedDate { get; set; } = DateTime.UtcNow.AddHours(8);

        public int? DecidedByStudentId { get; set; }
        [ForeignKey("DecidedByStudentId")]
        public Student? DecidedByStudent { get; set; }
        public DateTime? DecidedDate { get; set; }

        public DateTime? LeftDate { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }
    }
}
