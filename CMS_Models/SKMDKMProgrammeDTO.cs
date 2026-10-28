using CMS_DataAccess;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class SKMDKMProgrammeDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please choose the programme type (K-Youth, SKM or DKM)")]
        public string Module { get; set; }

        [Required(ErrorMessage = "Please enter the programme code")]
        public string Code { get; set; }

        [Required(ErrorMessage = "Please enter the programme name")]
        [StringLength(SKMDKMConstants.ProgrammeNameMaxLength, ErrorMessage = "The programme name can be at most 200 characters")]
        public string Name { get; set; }

        public string? Remark { get; set; }
        public decimal? StudyDuration { get; set; }
        public string? Description { get; set; }
        [Range(SKMDKMConstants.LevelMin, SKMDKMConstants.LevelMax, ErrorMessage = "A level is a number from 1 to 8")]
        public int? LevelFrom { get; set; }
        [Range(SKMDKMConstants.LevelMin, SKMDKMConstants.LevelMax, ErrorMessage = "A level is a number from 1 to 8")]
        public int? LevelTo { get; set; }
        public bool IsActive { get; set; } = true;
        public double? LeaveQuota { get; set; }             // read only here: set with the leave and letter rules (SavePolicy)
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }
    }
}
