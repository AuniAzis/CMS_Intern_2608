using System;
using System.ComponentModel.DataAnnotations;

namespace CMS_Models
{
    public class ProgrammeConditionDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please select a programme.")]
        public int ProgrammeId { get; set; }

        [Required(ErrorMessage = "Please enter the condition description.")]
        public string Description { get; set; }

        public int? DocumentTemplateId { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }
    }
}
