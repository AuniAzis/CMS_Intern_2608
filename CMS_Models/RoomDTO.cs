using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class RoomDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage ="Please enter code.")]
        public string Code { get; set; }

        [Required(ErrorMessage = "Please enter name.")]
        public string Name { get; set; }

        [Required(ErrorMessage ="Please enter capacity")]
        public int? MaxCapacity { get; set; }
        public int? ExamCapacity { get; set; }
        public int? ExamStartNumber { get; set; }
        public string? NotifyRole { get; set; } // Role to notify for bookings (e.g., "Facility", "Registry")
        public bool AllowStudentBook { get; set; } = false; // Whether students can book this room
        public bool IsActive { get; set; } = true;
        public Guid CreatedByUserId { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid UpdatedByUserId { get; set; }
        public DateTime UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
    }
}
