using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    public class StudentAccommodation
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int AccommodationId { get; set; }
        //public string RoomType { get; set; } //cannot delete migration problem
        //public double? Price { get; set; }
        public DateTime? CheckInDate { get; set; }
        public DateTime? CheckOutDate { get; set; }
        //public string? Facility { get; set; }
        public string? Remark { get; set; }
        public Guid CreatedByUserId { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? UpdatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        //public string? Status { get; set; }
        //public DateTime? AppliedDate { get; set; }
        //public DateTime? ApproveDate { get; set; }
        public string? VehiclePlate { get; set; }
    }
}
