using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    public class VisitorDetail
    {
        [Key]
        public int Id { get; set; }
        public int VisitorEventId { get; set; }
        public string Name { get; set; }
        public string Identity { get; set; }
        public string Company { get; set; }
        public string Email { get; set; }
        public string? CarPlate { get; set; }
        public string? Remark { get; set; }
        public DateTime CreatedTime { get; set; }
        public DateTime UpdatedTime { get; set; }
        public Guid CreatedByUserId { get; set; }
        public Guid UpdatedByUserId { get; set; }
    }
}
