using System;
using System.ComponentModel.DataAnnotations;

namespace CMS_Models
{
    public class ELERubricAxisDTO
    {
        public int Id { get; set; }
        public int GroupId { get; set; }

        [Required]
        public string AxisRole { get; set; }

        [Required(ErrorMessage = "Please enter the axis name.")]
        [StringLength(200)]
        public string Name { get; set; }

        [Required]
        public string MatchMode { get; set; } = "ExactSelect";

        public int DisplayOrder { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }
    }
}
