using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class VehicleBookingDTO
    {
        public int Id { get; set; }
        public int VehicleDetailId { get; set; }
        public DateTime DateStart { get; set; } = DateTime.UtcNow.AddHours(8);
        public DateTime DateReturn { get; set; } = DateTime.UtcNow.AddHours(8);
        public string Purpose { get; set; }
        public Guid? UserId { get; set; }
        public string? BorrowerVitrox { get; set; }
        public string Status { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public Guid CreatedByUserId { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid UpdatedByUserId { get; set; }
        public DateTime UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public string? Remark { get; set; }
    }
}
