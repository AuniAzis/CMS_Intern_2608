using CMS_DataAccess;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class GuestDTO
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        public string? CompanyName { get; set; }
        public string? NRIC { get; set; }
        public string? Mobile { get; set; }
        public string? Email { get; set; }
        // Reference up to CRM School
        public int? CrmEventId { get; set; }
        [ForeignKey("CrmEventId")]
        public CrmEvent? CrmEvent { get; set; }
    }
}
