using System;
using System.ComponentModel.DataAnnotations;

namespace CMS_Models
{
    public class ELEClubPointEligibleProgrammeDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please select a programme.")]
        public int ProgrammeId { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }

        // Display-only
        public string? ProgrammeName { get; set; }
        public string? ProgrammeCode { get; set; }
    }
}
