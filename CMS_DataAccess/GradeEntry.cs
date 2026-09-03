using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    public class GradeEntry
    {
        [Key]
        public int Id { get; set; }
        public int GradeSchemeId { get; set; }
        public int Sequance { get; set; }
        public string Lettter { get; set; }
        public double LowerBoundry { get; set; }
        public double? GradePoint { get; set; }
        public string? Achievement { get; set; }
        public string? Remark { get; set; }
        public Guid CreatedByUserId { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? UpdatedByUserId { get; set; }
        public DateTime UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);

    }
}
