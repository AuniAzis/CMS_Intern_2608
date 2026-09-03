using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class RoomBookingDTO
    {
        public int Id { get; set; }
        public int RoomId { get; set; }
        public DateTime DateUse { get; set; } = DateTime.UtcNow.AddHours(8).AddDays(3);
        [Required(ErrorMessage = "Time Start is required")]
        public DateTime? TimeStart { get; set; }
        [Required(ErrorMessage = "Time End is required")]
        public DateTime? TimeEnd { get; set; }
        public string EventName { get; set; }
        public bool IsWholeDay { get; set; }
        public string Status { get; set; }
        public string? Remark { get; set; }
        public Guid CreatedByUserId { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid UpdatedByUserId { get; set; }
        public DateTime UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
    }
}
