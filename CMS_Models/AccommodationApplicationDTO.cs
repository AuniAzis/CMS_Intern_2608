using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class AccommodationApplicationDTO
    {
        public int Id { get; set; }
        public int AccommodationId { get; set; }
        public int StudentId { get; set; }
        public string? Status { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public DateTime? ApprovedDate { get; set; }
        public Guid? ApprovedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedBy { get; set; }
        public string? Reason { get; set; }

    }
}
