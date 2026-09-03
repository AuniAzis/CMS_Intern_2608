using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS_DataAccess
{
    [Index(nameof(ProgrammeId), IsUnique = true)]
    public class ELEClubPointEligibleProgramme
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ProgrammeId { get; set; }
        [ForeignKey("ProgrammeId")]
        public Programme Programme { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
    }
}
