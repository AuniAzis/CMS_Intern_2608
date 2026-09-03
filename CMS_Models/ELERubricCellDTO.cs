using System;

namespace CMS_Models
{
    public class ELERubricCellDTO
    {
        public int Id { get; set; }
        public int GroupId { get; set; }
        public int RowAxisValueId { get; set; }
        public int? ColumnAxisValueId { get; set; }
        public decimal Value { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }
    }
}
