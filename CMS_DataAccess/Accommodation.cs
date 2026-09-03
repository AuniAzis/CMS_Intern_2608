using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    public class Accommodation
    {
        public int Id { get; set; }
        public string Building { get; set; }
        public string Unit { get; set; }
        public Guid CreatedByUserId { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? UpdatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public string RoomType { get; set; }
        public int RoomCapacity { get; set; }
        public int CurrentCapacity { get; set; }
        public double? Price { get; set; }
        public string? Facility { get; set; }
        public double? Deposit { get; set; }

    }
}
