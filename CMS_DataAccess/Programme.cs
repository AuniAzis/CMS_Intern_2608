using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    public class Programme
    {
        [Key]
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }

        public string? Description { get; set; }

        // Free-text note to help distinguish programmes that share the same Name (e.g. different intakes/versions).
        public string? Remark { get; set; }

        public int? SchoolId { get; set; }
        [ForeignKey("SchoolId")]
        public School School { get; set; }

        public int? EducationLevelId { get; set; }
        [ForeignKey("EducationLevelId")]
        public EducationLevel? EducationLevel { get; set; }

        // Optional override for the Offer Letter template used by this programme's NORMAL
        // (non-conditional) enrollments - falls back to the global "OfferLetter" template when null.
        public int? DocumentTemplateId { get; set; }
        [ForeignKey("DocumentTemplateId")]
        public DocumentTemplate? DocumentTemplate { get; set; }

        public Guid CreatedByUserId { get; set; }  // Created by which counsellor
        public Guid? UpdatedByUserId { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? HOPId { get; set; }
        public int GradeSchemeId { get; set; }
        public bool IsActive { get; set; }
        public decimal? StudyDuration { get; set; }
    }
}
