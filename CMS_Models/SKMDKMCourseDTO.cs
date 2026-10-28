using CMS_DataAccess;
using System;
using System.ComponentModel.DataAnnotations;

namespace CMS_Models
{
    // A course (competency unit) of a TVET programme, as the SKM / DKM Course tab shows and edits it.
    public class SKMDKMCourseDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please choose the programme")]
        public int? SKMDKMProgrammeId { get; set; }

        public int? Level { get; set; }                     // required when the programme has levels
        [StringLength(SKMDKMConstants.CourseUnitCodeMaxLength, ErrorMessage = "The unit code can be at most 10 characters")]
        public string? UnitCode { get; set; }               // C01...; required when the programme has levels
        [StringLength(SKMDKMConstants.CourseCodeMaxLength, ErrorMessage = "The CU code can be at most 50 characters")]
        public string? Code { get; set; }                   // made from the level and unit code when the programme has levels

        [Required(ErrorMessage = "Please enter the competency unit (CU) name")]
        public string Name { get; set; }

        [Range(0, 120, ErrorMessage = "The duration is a number of months from 0 to 120")]
        public int? DurationMonths { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }

        // Display only
        public string? ProgrammeName { get; set; }
        public string? ProgrammeType { get; set; }
    }
}
