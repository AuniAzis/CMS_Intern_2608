using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS_DataAccess
{
    [Index(nameof(GroupId), nameof(RowAxisValueId), nameof(ColumnAxisValueId), IsUnique = true)]
    public class ELERubricCell
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int GroupId { get; set; }
        [ForeignKey("GroupId")]
        public ELERubricGroup Group { get; set; }

        [Required]
        public int RowAxisValueId { get; set; }
        [ForeignKey("RowAxisValueId")]
        public ELERubricAxisValue RowAxisValue { get; set; }

        // Null when the group has only a single (Row) axis, e.g. Organising Committee.
        public int? ColumnAxisValueId { get; set; }
        [ForeignKey("ColumnAxisValueId")]
        public ELERubricAxisValue? ColumnAxisValue { get; set; }

        // Points or Multiplier depending on the owning Group's ValueMode.
        public decimal Value { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }
    }
}
