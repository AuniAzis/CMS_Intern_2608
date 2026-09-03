using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class VehicleDetailLookup
    {
        public int VehicleDetailId { get; set; } // mapped from class.Id
        public string VehicleName { get; set; }
        public string TypeName { get; set; }
    }
}
