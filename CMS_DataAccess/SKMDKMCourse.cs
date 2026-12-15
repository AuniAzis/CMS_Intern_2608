using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;

namespace CMS_DataAccess
{
    // A course (competency unit) of a TVET programme, set up in the SKM / DKM Course tab, e.g. SKM II & III level 2 C01
    // Technical Drawing, 1 month. A programme with levels (Programme.LevelFrom / LevelTo) gives its courses the code
    // MC-091-<level>:2016-<unit code> (SKMDKMConstants.CourseCodeFormat); a course of a programme without levels has the
    // code the registry types.
    [Index(nameof(Code), IsUnique = true)]
    [Index(nameof(ProgrammeId))]
    public class SKMDKMCourse
    {
        [Key]
        public int Id { get; set; }
        public int ProgrammeId { get; set; }                // Programmes.Id: a TVET programme (Programme.ProgrammeType set)
        public int? Level { get; set; }                    // 2 = SKM II, 3 = SKM III, 4 = DKM
        [MaxLength(SKMDKMConstants.CourseUnitCodeMaxLength)]
        public string? UnitCode { get; set; }               // C01, C02...
        [MaxLength(SKMDKMConstants.CourseCodeMaxLength)]
        public string Code { get; set; }
        public string Name { get; set; }
        public int? DurationMonths { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? UpdatedByUserId { get; set; }
    }
}
