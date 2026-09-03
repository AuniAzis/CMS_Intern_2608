using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    [Index(nameof(TicketId))]
    public class TktFileStorage
    {
        [Key]
        public int Id { get; set; }
        public string FileName { get; set; }
        public int TicketId { get; set; }
        public DateTime DateCreated { get; set; } 
        public Guid CreatedByUserId { get; set; }
    }
}
