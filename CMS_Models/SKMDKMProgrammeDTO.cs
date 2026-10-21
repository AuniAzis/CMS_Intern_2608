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

        [Required(ErrorMessage = "Please choose whether the programme is SKM or DKM")]
        public string Module { get; set; }

        [Required(ErrorMessage = "Please enter the programme code")]
        public string Code { get; set; }

        [Required(ErrorMessage = "Please enter the programme name")]
        [StringLength(SKMDKMConstants.ProgrammeNameMaxLength, ErrorMessage = "The programme name can be at most 200 characters")]
        public string Name { get; set; }

        public string? Remark { get; set; }
        public decimal? StudyDuration { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }
    }
}
