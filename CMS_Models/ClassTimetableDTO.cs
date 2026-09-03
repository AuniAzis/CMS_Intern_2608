using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class ClassTimetableDTO
    {
        public int Id { get; set; }
        public int ClassId { get; set; }
        public string Day { get; set; }
        public DateTime TimeStart { get; set; } = DateTime.UtcNow.AddHours(8);
        public DateTime TimeEnd { get; set; } = DateTime.UtcNow.AddHours(8);
        public string ClassType { get; set; }
        public Guid CreatedByUserId { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? UpdatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public int? RoomId { get; set; }
    }
}
