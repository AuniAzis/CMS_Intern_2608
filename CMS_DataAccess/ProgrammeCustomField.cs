using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS_DataAccess
{
    public class ProgrammeCustomField
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ProgrammeId { get; set; }
        [ForeignKey("ProgrammeId")]
        public Programme Programme { get; set; }

        [Required]
        public string FieldName { get; set; }

        // "Text" | "Date" | "Number"
        [Required]
        public string FieldType { get; set; } = "Text";

        public int DisplayOrder { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }
    }
}
