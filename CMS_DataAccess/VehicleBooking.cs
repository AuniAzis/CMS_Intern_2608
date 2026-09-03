using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    public class VehicleBooking
    {
        public int Id { get; set; }
        public int VehicleDetailId { get; set; }
        public DateTime DateStart { get; set; }
        public DateTime DateReturn { get; set; }
        public string Purpose { get; set; }
        public Guid? UserId { get; set; } //borrower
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
