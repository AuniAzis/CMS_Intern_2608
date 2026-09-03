using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class StudentAccommodationDTO
    {
        public int Id { get; set; }
        
        [Required]
        public int StudentId { get; set; }

        [Required]
        public int AccommodationId { get; set; }
        //public string RoomType { get; set; }
        //public double? Price { get; set; }
        public DateTime? CheckInDate { get; set; }
        public DateTime? CheckOutDate { get; set; }
        //public string? Facility { get; set; }
        public string? Remark { get; set; }
        public Guid CreatedByUserId { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? UpdatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public string? Status { get; set; }
        public DateTime? AppliedDate { get; set; }
        public DateTime? ApproveDate { get; set; }
        public string? VehiclePlate { get; set; }
        public bool TermnCondition { get; set; } = false;
        public bool HaveVechicle { get; set; } = false;
    }
}
