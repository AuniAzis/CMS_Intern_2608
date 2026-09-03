using System;
using System.ComponentModel.DataAnnotations;

namespace CMS_Models
{
    public class ELEClubDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter the club name.")]
        [StringLength(200)]
        public string Name { get; set; }

        public string? Description { get; set; }

        public string Status { get; set; } = "Pending";

        public int ProposedByStudentId { get; set; }

        public Guid? ApprovedByUserId { get; set; }
        public DateTime? ApprovedDate { get; set; }

        public string? RejectionRemarks { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }

        // Display-only
        public string? ProposedByStudentName { get; set; }
        public int MemberCount { get; set; }
    }
}
