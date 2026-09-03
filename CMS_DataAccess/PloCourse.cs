using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    public class PloCourse
    {
        public int Id { get; set; }
        public int PLOTypeId { get; set; }
        public int CourseId { get; set; }
        public double Weightage { get; set; }
        public bool IsActive { get; set; }
        public Guid CreatedByUserId { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? UpdatedByUserId { get; set; }
        public DateTime UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
    }
}
