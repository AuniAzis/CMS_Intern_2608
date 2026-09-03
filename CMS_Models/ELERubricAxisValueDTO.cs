using System;
using System.ComponentModel.DataAnnotations;

namespace CMS_Models
{
    public class ELERubricAxisValueDTO
    {
        public int Id { get; set; }
        public int AxisId { get; set; }

        [Required(ErrorMessage = "Please enter a label.")]
        [StringLength(200)]
        public string Label { get; set; }

        public decimal? MinValue { get; set; }
        public decimal? MaxValue { get; set; }

        public int DisplayOrder { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
    }
}
