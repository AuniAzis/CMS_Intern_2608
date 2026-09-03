using System;
using System.ComponentModel.DataAnnotations;

namespace CMS_Models
{
    public class ProgrammeCustomFieldDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please select a programme.")]
        public int ProgrammeId { get; set; }

        [Required(ErrorMessage = "Please enter the field name.")]
        public string FieldName { get; set; }

        [Required(ErrorMessage = "Please select the field type.")]
        public string FieldType { get; set; } = "Text";

        public int DisplayOrder { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }
    }
}
