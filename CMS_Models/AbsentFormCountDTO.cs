using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class AbsentFormCountDTO
    {
        public int AttendanceScheduleId { get; set; }
        public int TotalCount { get; set; }
        public int PendingCount { get; set; }
    }
}
