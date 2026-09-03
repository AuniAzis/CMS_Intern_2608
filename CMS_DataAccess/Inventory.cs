using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    public class Inventory
    {
        [Key]
        public int Id { get; set; }

        public string? Item { get; set; }
        public int Quantity { get; set; } //initial quantity
        public int CurrentQuantity { get; set; }

        public Guid? CreatedByUserId { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }

    }
}
