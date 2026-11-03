using CMS_DataAccess;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CMS_Models
{
    // A batch (intake) of a TVET programme, as the SKM / DKM Intake tab shows and edits it: a TVETCompanies row with a
    // programme, named after it and its year ("ADI SKM B6/26"), with its head instructor and buddies.
    public class TVETBatchDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please choose the programme")]
        public int? SKMDKMProgrammeId { get; set; }

        [Required(ErrorMessage = "Please enter the batch number")]
        [Range(1, 999, ErrorMessage = "The batch number is a number from 1 to 999")]
        public int? Batch { get; set; }

        public string? Name { get; set; }                   // made from the programme type, batch number and year when saved
        [Range(2000, 2100, ErrorMessage = "Please enter the year")]
        public int Year { get; set; } = DateTime.UtcNow.AddHours(8).Year;
        public string? Shift { get; set; }
        public DateTime? OrientationDate { get; set; }
        [Required(ErrorMessage = "Please enter the start date")]
        public DateTime? StartDate { get; set; }
        [Required(ErrorMessage = "Please enter the end date")]
        public DateTime? EndDate { get; set; }
        [Required(ErrorMessage = "Please choose the head instructor")]
        public Guid? HeadInstructorId { get; set; }
        public List<Guid> BuddyIds { get; set; } = new List<Guid>();
        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }

        // Display only
        public string? ProgrammeName { get; set; }
        public string? ProgrammeType { get; set; }          // SKMDKMConstants.ProgrammeTypes_All
        public int StudentCount { get; set; }               // Active enrollments in the batch
    }
}
