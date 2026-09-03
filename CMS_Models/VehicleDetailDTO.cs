using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class VehicleDetailDTO
    {
        public int Id { get; set; }
        public string VehicleType { get; set; }
        public string VehicleName { get; set; }
        public string NumberPlat { get; set; }
        public bool IsAvailable { get; set; }
        public Guid CreatedByUserId { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid UpdatedByUserId { get; set; }
        public DateTime UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public int Capacity { get; set; }
        public string? Remark { get; set; }
        public Guid? PersonInCharge { get; set; }

    }
}
