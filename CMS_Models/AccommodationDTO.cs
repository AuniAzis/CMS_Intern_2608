using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class AccommodationDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter building name.")]
        public string Building { get; set; }

        [Required(ErrorMessage = "Please enter unit number.")]
        public string Unit { get; set; }
        public Guid CreatedByUserId { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? UpdatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);

        [Required(ErrorMessage ="Please enter room type")]
        public string RoomType { get; set; }

        [Required(ErrorMessage = "Please enter capacity")]
        [Range(1, int.MaxValue, ErrorMessage = "Value must be more than 1")]
        public int RoomCapacity { get; set; }
        public int CurrentCapacity { get; set; }
        public string BuildingUnit { get; set; }

        [Required(ErrorMessage = "Please enter price")]
        [Range(1, int.MaxValue, ErrorMessage = "Value must be more than 1")]
        public double? Price { get; set; }
        public string? Facility { get; set; }

        [Required(ErrorMessage = "Please enter deposit")]
        [Range(1, int.MaxValue, ErrorMessage = "Value must be more than 1")]
        public double? Deposit { get; set; }

    }
}
