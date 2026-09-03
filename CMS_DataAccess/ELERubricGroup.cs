using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS_DataAccess
{
    [Index(nameof(CategoryId))]
    [Index(nameof(IsActive))]
    public class ELERubricGroup
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int CategoryId { get; set; }
        [ForeignKey("CategoryId")]
        public ELERubricCategory Category { get; set; }

        [Required]
        [StringLength(200)]
        public string Name { get; set; }

        public int DisplayOrder { get; set; }

        // "Points" - cell value is awarded directly | "Multiplier" - cell value scales an event's PointsValue
        [Required]
        [StringLength(50)]
        public string ValueMode { get; set; } = "Points";

        public bool IsActive { get; set; } = true;

        public ICollection<ELERubricAxis> Axes { get; set; }
        public ICollection<ELERubricCell> Cells { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }
    }
}
