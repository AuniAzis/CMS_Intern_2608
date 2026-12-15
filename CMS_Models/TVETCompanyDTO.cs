using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class TVETCompanyDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int? Batch { get; set; }
        public string? Shift { get; set; }
        public int Year { get; set; }
        // Set for a batch of a TVET programme (SKM / DKM / K-Youth), which only SKM / DKM > Batch changes; null for an older
        // TVET cohort. Read only here: the company page never sets it.
        public int? ProgrammeId { get; set; }
        public Guid CreatedByUserId { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? UpdatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
    }
}
