using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CMS_DataAccess
{
    [Index(nameof(UserId))]
    [Index(nameof(ObjectId))]
    public class Favorite
    {
        [Key]
        public int Id { get; set; }

        public Guid? UserId { get; set; } 
        public int? ObjectId { get; set; } 
        public string? ObjectTableName { get; set; } // Eg CrmLeads, must match exact table name

        public DateTime? CreatedDate { get; set; } 
    }
}
