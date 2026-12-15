using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace CMS_DataAccess
{
    // The days of absence at which one attendance letter becomes due for the students of one SKM or DKM programme, set on
    // the Programme page. A letter type without a row is due at its module's default (SKMConstants / DKMConstants
    // .WarningLetterThresholdDays). One row per letter type, so a letter type added to a module needs no new column.
    [Index(nameof(ProgrammeId), nameof(LetterType), IsUnique = true)]
    public class SKMDKMProgrammeLetterThreshold
    {
        [Key]
        public int Id { get; set; }
        public int ProgrammeId { get; set; }                // Programmes.Id: an SKM or DKM programme
        [StringLength(10)]
        public string LetterType { get; set; } = string.Empty;  // SKMConstants / DKMConstants.WarningLetter_*
        public double Days { get; set; }
    }
}
