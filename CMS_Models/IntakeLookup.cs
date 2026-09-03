using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class IntakeLookup
    {
        public int IntakeId { get; set; } // mapped from Intake.Id
        public string Code { get; set; }
        public string Name { get; set; }
    }
}
