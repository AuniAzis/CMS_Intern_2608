using System;
using System.Collections.Generic;

namespace CMS_Models
{
    public class LibStockTakeSessionDTO
    {
        public int Id { get; set; }
        public DateTime StartedAt { get; set; } = DateTime.UtcNow.AddHours(8);
        public DateTime? EndedAt { get; set; }
        public Guid StartedByUserId { get; set; }
        public Guid? EndedByUserId { get; set; }
        public string Status { get; set; } = "Active"; // Active / Closed
        public ICollection<LibStockTakeScanDTO>? Scans { get; set; }
    }
}
