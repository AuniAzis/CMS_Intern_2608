using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class InventoryDTO
    {
        public int Id { get; set; }

        public string? Item { get; set; }
        public int Quantity { get; set; }

        public int CurrentQuantity { get; set; }
        ///   public double Price { get; set; }
        //   public string? Description { get; set; }
        //  public string? Status { get; set; }
        public Guid? CreatedByUserId { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }

    }
}
