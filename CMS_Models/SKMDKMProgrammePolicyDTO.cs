using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CMS_Models
{
    // An SKM or DKM programme's leave and attendance-letter rules, edited on the Programme page. A blank value follows the
    // module's default. Read and saved through SKMDKMProgrammeRepository.GetPolicy / SavePolicy.
    public class SKMDKMProgrammePolicyDTO
    {
        public int SKMDKMProgrammeId { get; set; }
        public string Module { get; set; } = string.Empty;      // SKM or DKM
        public string ProgrammeName { get; set; } = string.Empty;   // display only

        [Range(0, 60, ErrorMessage = "The leave quota must be between 0 and 60 days")]
        public double? LeaveQuota { get; set; }                  // days per student; null = DefaultLeaveQuota
        public double DefaultLeaveQuota { get; set; }            // display only

        // One per letter of the module, in the order they are sent.
        public List<SKMDKMLetterThresholdDTO> Letters { get; set; } = new List<SKMDKMLetterThresholdDTO>();

        public Guid? UpdatedByUserId { get; set; }
    }

    // When one attendance letter becomes due for the programme's students.
    public class SKMDKMLetterThresholdDTO
    {
        public string LetterType { get; set; } = string.Empty;   // SKMConstants / DKMConstants.WarningLetter_*
        public string Title { get; set; } = string.Empty;        // display only, e.g. First Warning
        public double? Days { get; set; }                        // days of absence; null = DefaultDays
        public double DefaultDays { get; set; }                  // display only
        public double EffectiveDays => Days ?? DefaultDays;
    }
}
