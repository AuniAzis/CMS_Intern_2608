using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    // Audit trail of the 2026-10 move to one row per person (Migrations/Scripts/TVET_Enrollments_Data.sql): one row per
    // merged-away TVET student row, combined enrollment, replaced value and moved SKM / DKM student, keeping the old
    // values as JSON. Since 2026-11-11 also of the move of SKMDKMProgrammes into Programmes (SKMDKM_MergeProgrammes_Data.sql:
    // Kind SKMDKMProgrammeMerged and EnrollmentProgrammeMoved). Written only by those scripts; the app never reads it.
    [Index(nameof(Kind), nameof(SourceId))]
    public class TVETStudentMerge
    {
        [Key]
        public int Id { get; set; }
        [MaxLength(50)]
        public string Kind { get; set; }                    // e.g. "PersonMerged", "EnrollmentCombined", "SKMStudentMoved"
        public int? SourceId { get; set; }                  // the old row's id (TVETStudents, TVETEnrollments, SKMStudents...)
        public int? TargetId { get; set; }                  // the row it went into
        public string? OldValues { get; set; }              // JSON
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
    }
}
