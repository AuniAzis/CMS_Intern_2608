using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class InventoryRecordDTO
    {
        [Key]
        public int Id { get; set; }
        public int InventoryListId { get; set; }
        public int QuantityUsed { get; set; }
        public int QuantityAdded { get; set; }
        public string? Description { get; set; }
        public DateTime DateCreated { get; set; } = DateTime.Now;
        public Guid CreatedByUserId { get; set; }
        public Guid? UpdatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        //    public string? TypeOfRecord { get; set; }

        public bool isUsedItem { get; set; } = false;

        public bool isAddItem { get; set; } = false;
    }
}
