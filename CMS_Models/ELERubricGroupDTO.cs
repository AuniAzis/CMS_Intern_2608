using System;
using System.ComponentModel.DataAnnotations;

namespace CMS_Models
{
    public class ELERubricGroupDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please select a category.")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Please enter the group name.")]
        [StringLength(200)]
        public string Name { get; set; }

        public int DisplayOrder { get; set; }

        [Required]
        public string ValueMode { get; set; } = "Points";

        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }

        // Display-only
        public string? CategoryName { get; set; }
    }
}
