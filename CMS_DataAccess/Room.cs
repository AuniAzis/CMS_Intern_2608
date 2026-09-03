using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    public class Room
    {
        [Key]
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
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
