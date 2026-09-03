using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class TktFileStorageDTO
    {
        [Key]
        public int Id { get; set; }
        public string FileName { get; set; }
        public int TicketId { get; set; }
        public DateTime DateCreated { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public List<TktFileStorageDTO> Attachments { get; set; } = new List<TktFileStorageDTO>();
    }
}
