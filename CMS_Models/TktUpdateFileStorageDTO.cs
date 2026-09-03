using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace CMS_Models
{
    public class TktUpdateFileStorageDTO
    {
        [Key]
        public int Id { get; set; }
        public string? TKtUpdateFileName { get; set; }
        public int? TktUpdateId { get; set; }
        public DateTime DateCreated { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }

    }
}
