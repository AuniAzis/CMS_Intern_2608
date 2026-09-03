using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    public class PublicHoliday
    {
        public int Id { get; set; }
        public string HolidayName { get; set; }
        public string Day { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public Guid CreatedByUserId { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? UpdatedByUserId { get; set; } 
        public DateTime? UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
    }
}
