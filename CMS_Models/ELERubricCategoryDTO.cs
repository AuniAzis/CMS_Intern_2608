using System;
using System.ComponentModel.DataAnnotations;

namespace CMS_Models
{
    public class ELERubricCategoryDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter the category name.")]
        [StringLength(200)]
        public string Name { get; set; }

        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }

        // Display-only
        public int GroupCount { get; set; }
    }
}
