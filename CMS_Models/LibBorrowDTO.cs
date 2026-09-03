using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class LibBorrowDTO
    {
        [Key]
        public int Id { get; set; }
        public int LibItemId { get; set; }
        public DateTime? DateOfBorrow { get; set; }
        public DateTime? DateOfReturn { get; set; }
        public DateTime? DueDate { get; set; } = DateTime.UtcNow.AddHours(8).AddDays(14);
        public Guid? UserId { get; set; }
        public string BorrowerType { get; set; }
        public string? BorrowerName { get; set; }
        public string? BorrowerEmail { get; set; }
        public string? BorrowerEmpId { get; set; }
        public string? Copy { get; set; }
        public Guid CreatedByUserId { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid UpdatedByUserId { get; set; }
        public DateTime UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public string? Remarks { get; set; }
        public string? Status { get; set; }
        public DateTime? DateApplied { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public int? CopyScanned { get; set; } // used in stock take report transiently
    }
}
