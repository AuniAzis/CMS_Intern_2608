using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class TktTicketUpdateDTO
    {
        [Key]
        public int Id { get; set; }
        public string? TktUpdateRefNum { get; set; }
        public Guid? ByUserId { get; set; }  // comment by which counsellor

        // Reference up to Tkt Ticket
        [ForeignKey("TktTicketId")]
        public int? TktTicketId { get; set; }

        //public TktTicket? TktTicket { get; set; }

        [Required]
        public string? Description { get; set; }

        public Guid? CreatedByUserId { get; set; }  // Created by which counsellor
        public DateTime? CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public DateTime? UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
    }
}
