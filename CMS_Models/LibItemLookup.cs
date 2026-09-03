using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class LibItemLookup
    {
        public int LibItemId { get; set; } // mapped from Shcool.Id
        public string Title { get; set; }
        public string ISBN { get; set; }
    }
}
