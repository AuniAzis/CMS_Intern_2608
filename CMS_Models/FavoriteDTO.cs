using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class FavoriteDTO
    {
        public int Id { get; set; }

        public Guid? UserId { get; set; }
        public int? ObjectId { get; set; }
        public string? ObjectTableName { get; set; } // Eg CrmLeads, must match exact table name

        public DateTime? CreatedDate { get; set; }

        // derived properties
        public string? UserName { get; set; }
        public string? ObjectCaption { get; set; }

    }

}
