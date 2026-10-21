using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    // A programme of the SKM or DKM module, set up by the registry in the SKM / DKM Programme tab. Module says whose
    // students and classes take it. They store its Name (SKMStudent.Programme, DKMClass.Programme...), so a name never
    // changes once it is used, and no two programmes share a name (the name alone says SKM or DKM).
    [Index(nameof(Name), IsUnique = true)]
    public class SKMDKMProgramme
    {
        [Key]
        public int Id { get; set; }
        public string Module { get; set; }                  // SKMDKMConstants.Module_*; never changes
        public string Code { get; set; }
        [MaxLength(SKMDKMConstants.ProgrammeNameMaxLength)]
        public string Name { get; set; }
        public string? Remark { get; set; }
        [Precision(4, 1)]
        public decimal? StudyDuration { get; set; }         // years
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;          // programmes are retired, never deleted
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }
    }
}
