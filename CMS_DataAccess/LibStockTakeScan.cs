using System;
using System.ComponentModel.DataAnnotations;

namespace CMS_DataAccess
{
    public class LibStockTakeScan
    {
        [Key]
        public int Id { get; set; }
        public int SessionId { get; set; }
        public int LibItemId { get; set; }
        public string ISBN { get; set; } = string.Empty;
        public DateTime ScannedAt { get; set; }
        public Guid ScannedByUserId { get; set; }
        public int Sequence { get; set; }
    }
}
