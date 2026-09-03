using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class StudentAddressDTO
    {
        public int Id { get; set; }
        public string? Line1 { get; set; }
        public string? Line2 { get; set; }

        public string? PostCode { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; } = "Malaysia";
        public int StudentId { get; set; }

        public StudentDTO? Student { get; set; }

    }
}
