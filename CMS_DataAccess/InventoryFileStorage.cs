using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    public class InventoryFileStorage
    {
        [Key]
        public int Id { get; set; }
        public int InventoryListId { get; set; }
        public int InventoryRecordId { get; set; }
        public string? FileName { get; set; }

        public double Price { get; set; }
        public string? Status { get; set; }
        public DateTime DateCreated { get; set; } = DateTime.Now;
        public Guid CreatedByUserId { get; set; }
    }
}
