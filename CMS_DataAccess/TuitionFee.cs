using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS_DataAccess
{
    public class TuitionFee
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ProgrammeId { get; set; }
        [ForeignKey("ProgrammeId")]
        public Programme Programme { get; set; }

        public int? StartingSemesterId { get; set; }
        public Semester StartingSemester { get; set; }

        public DateTime? EffectiveDate { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal FeeAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? FeePerCredit { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }
    }
}
