using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CMS_DataAccess
{
    public class LibStockTakeSession
    {
        [Key]
        public int Id { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime? EndedAt { get; set; }
        public Guid StartedByUserId { get; set; }
        public Guid? EndedByUserId { get; set; }
        public string Status { get; set; } = "Active";
        public ICollection<LibStockTakeScan>? Scans { get; set; }
    }
}
