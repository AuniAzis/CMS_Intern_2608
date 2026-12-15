using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class ProgrammeDTO
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Please enter code.")]
        public string Code { get; set; }
        [Required(ErrorMessage ="Please enter name.")]
        public string Name { get; set; }

        public string? Description { get; set; }

        public string? Remark { get; set; }

        [Required(ErrorMessage ="Please select school")]
        public int? SchoolId { get; set; }
        [ForeignKey("SchoolId")]


        public SchoolDTO School { get; set; }

        public int? EducationLevelId { get; set; }

        // Optional override for the Offer Letter template used by this programme's NORMAL
        // (non-conditional) enrollments - falls back to the global "OfferLetter" template when null.
        public int? DocumentTemplateId { get; set; }

        public Guid CreatedByUserId { get; set; }  // Created by which counsellor
        public Guid? UpdatedByUserId { get; set; } 
        public DateTime? CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public DateTime? UpdatedDate { get; set; }
        public Guid? HOPId { get; set; }

        [Required(ErrorMessage = "Please select grade scheme")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a grade scheme")]
        public int GradeSchemeId { get; set; }
        public bool IsActive { get; set; } = true;
        public decimal? StudyDuration { get; set; }

        // Display only: K-Youth, SKM or DKM for a TVET programme, which is changed on SKM / DKM > Programme instead of the
        // CMS Programme page (ProgrammeRepository.Update never saves it). Null for every other programme.
        public string? ProgrammeType { get; set; }
    }

}
