using System;

namespace CMS_Models
{
    public class LibStockTakeScanDTO
    {
        public int Id { get; set; }
        public int SessionId { get; set; }
        public int LibItemId { get; set; }
        public string ISBN { get; set; } = string.Empty;
        public DateTime ScannedAt { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid ScannedByUserId { get; set; }
        public int Sequence { get; set; } // nth scan for this item in session
    }
}
