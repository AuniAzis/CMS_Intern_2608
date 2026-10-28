using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    // A TVET programme, set up by the registry in the SKM / DKM Programme tab: K-Youth, SKM II & III or DKM. Module (the
    // Programme Type) says which: an SKM or DKM programme's students and classes are in that module's pages; a K-Youth
    // programme is listed for its batches and courses. Enrollments and batches point at it by id
    // (TVETEnrollment.SKMDKMProgrammeId, TVETCompany.SKMDKMProgrammeId); classes store its Name (SKMClass.Programme,
    // DKMClass.Programme), so a name never changes once a class uses it. No two programmes share a name, so the name alone
    // says which module.
    [Index(nameof(Name), IsUnique = true)]
    public class SKMDKMProgramme
    {
        [Key]
        public int Id { get; set; }
        public string Module { get; set; }                  // SKMDKMConstants.ProgrammeTypes_All; never changes
        public string Code { get; set; }
        [MaxLength(SKMDKMConstants.ProgrammeNameMaxLength)]
        public string Name { get; set; }
        public string? Remark { get; set; }
        [Precision(4, 1)]
        public decimal? StudyDuration { get; set; }         // years
        public string? Description { get; set; }
        public int? LevelFrom { get; set; }                 // education levels covered, e.g. 2 to 3 for SKM II & III, 4 to 4 for DKM;
        public int? LevelTo { get; set; }                   // a course's code carries its level (SKMDKMConstants.CourseCodeFormat)
        // Days of leave each student of the programme gets; null = the module's DefaultLeaveQuota. A student follows it
        // unless they have a quota of their own (TVETEnrollment.LeaveQuota). The days of absence at which each attendance
        // letter is due are in SKMDKMProgrammeLetterThresholds. Both are set on the Programme page (SKMDKMAttendancePolicy).
        public double? LeaveQuota { get; set; }
        public bool IsActive { get; set; } = true;          // programmes are retired, never deleted
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }
    }
}
