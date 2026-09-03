using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS_DataAccess
{
    [Index(nameof(EnrollmentId), nameof(ProgrammeCustomFieldId), IsUnique = true)]
    public class EnrollmentCustomFieldValue
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int EnrollmentId { get; set; }
        [ForeignKey("EnrollmentId")]
        public Enrollment Enrollment { get; set; }

        [Required]
        public int ProgrammeCustomFieldId { get; set; }
        [ForeignKey("ProgrammeCustomFieldId")]
        public ProgrammeCustomField ProgrammeCustomField { get; set; }

        // Stored as string regardless of the field's type; parsed/formatted by the UI based on ProgrammeCustomField.FieldType
        public string? Value { get; set; }

        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }
    }
}
