using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    public class GradeScheme
    {
        [Key]
        public int Id { get; set; }
        public string Code { get; set; }
        public bool ReplaceGPWithLevel { get; set; }
        public double? AutoPassBoundry { get; set; }
        public int? MinQualifyResitGradeEntryId { get; set; }

        // Semester this version takes effect from. Null on the original/base scheme.
        public int? StartingSemesterId { get; set; }
        [ForeignKey("StartingSemesterId")]
        public Semester? StartingSemester { get; set; }

        // The scheme this version replaces. Any programme pointing (directly or via an earlier
        // successor) at the superseded scheme picks up this version once StartingSemester is reached.
        public int? SupersedesGradeSchemeId { get; set; }
        [ForeignKey("SupersedesGradeSchemeId")]
        public GradeScheme? SupersedesGradeScheme { get; set; }

        public Guid CreatedByUserId { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid UpdatedByUserId { get; set; }
        public DateTime UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
    }
}
