using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    [Index(nameof(RoomId))]
    public class RoomBooking
    {
        public int Id { get; set; }
        public int RoomId { get; set; }
        public DateTime DateUse { get; set; } = DateTime.UtcNow.AddHours(8);
        public DateTime? TimeStart { get; set; } = DateTime.UtcNow.AddHours(8);
        public DateTime? TimeEnd { get; set; } = DateTime.UtcNow.AddHours(8); 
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
