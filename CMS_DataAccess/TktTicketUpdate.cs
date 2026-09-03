using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    [Index(nameof(ByUserId))]
    [Index(nameof(TktTicketId))]
    [Index(nameof(CreatedByUserId))]
    public class TktTicketUpdate
    {
        [Key]
        public int Id { get; set; }
        public string? TktUpdateRefNum { get; set; }
        public Guid? ByUserId { get; set; }  

        
        [ForeignKey("TktTicketId")]
        public int? TktTicketId { get; set; }
        public string? Description { get; set; }

        public Guid? CreatedByUserId { get; set; }  
        public DateTime? CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public DateTime? UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
    }
}
