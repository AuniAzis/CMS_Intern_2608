using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class StudentLookup
    {
        public int StudentId { get; set; }
        public string FormalName { get; set; }
        public string? StudentNumber { get; set; }
        public string? VitroxEmail { get; set; }
        public string NRIC { get; set; }
        public string SearchLabel => string.IsNullOrWhiteSpace(StudentNumber) ? FormalName : $"{StudentNumber} - {FormalName}";
    }
}
