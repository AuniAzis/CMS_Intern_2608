using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS_DataAccess
{
    [Index(nameof(Status))]
    [Index(nameof(ProposedByStudentId))]
    public class ELEClub
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Name { get; set; }

        public string? Description { get; set; }

        // "Pending" | "Approved" | "Rejected" | "Inactive"
        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "Pending";

        [Required]
        public int ProposedByStudentId { get; set; }
        [ForeignKey("ProposedByStudentId")]
        public Student ProposedByStudent { get; set; }

        public Guid? ApprovedByUserId { get; set; }
        public DateTime? ApprovedDate { get; set; }

        public string? RejectionRemarks { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<ELEClubMember> ClubMembers { get; set; }
        public ICollection<ELEClubEvent> ClubEvents { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }
    }
}
