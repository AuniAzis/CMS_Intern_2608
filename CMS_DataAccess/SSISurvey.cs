using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    public class SSISurvey
    {
        public int Id { get; set; }
        public int SemId { get; set; }
        public string Title { get; set; }
        public DateTime DateStart { get; set; } = DateTime.UtcNow.AddHours(8);
        public DateTime DateEnd { get; set; } = DateTime.UtcNow.AddHours(8);
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? UpdatedByUserId { get; set; }

    }
}
