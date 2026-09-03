using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS_Models
{
    public class CrmLeadAddressDTO
    {
        [Key]
        public int Id { get; set; }
        public string Line1 { get; set; }
        public string Line2 { get; set; }
        //public string Name { get; set; }
        [StringLength(10)]
        public string PostCode { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Country { get; set; }

        // Reference to CRM Lead
        public int CrmLeadId { get; set; }
        [ForeignKey("CrmLeadId")]
        public CrmLeadDTO? CrmLead { get; set; }

    }
}
