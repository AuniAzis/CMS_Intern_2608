using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class PloProgrammeDTO
    {
        public int Id { get; set; }
        public int PloTypeId { get; set; }
        public int ProgrammeId { get; set; }
        public bool IsActive { get; set; }
        public Guid CreatedByUserId { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? UpdatedByUserId { get; set; }
        public DateTime UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
    }
}
