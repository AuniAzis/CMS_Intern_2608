using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    public class SSISurveyQuestion
    {
        public int Id { get; set; }
        public int SSISurveyId { get; set; }
        public int SSICategoryId { get; set; }
        public string Question { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? UpdatedByUserId { get; set; }

    }
}
