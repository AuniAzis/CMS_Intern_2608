using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class LibImageStorageDTO
    {
        [Key]
        public int Id { get; set; }
        public int LibItemId { get; set; }
        public string? FileName { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public Guid CreatedByUserId { get; set; }
    }
}
