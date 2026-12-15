using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    public class Programme
    {
        [Key]
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }

        public string? Description { get; set; }

        // Free-text note to help distinguish programmes that share the same Name (e.g. different intakes/versions).
        public string? Remark { get; set; }

        public int? SchoolId { get; set; }
        [ForeignKey("SchoolId")]
        public School School { get; set; }

        public int? EducationLevelId { get; set; }
        [ForeignKey("EducationLevelId")]
        public EducationLevel? EducationLevel { get; set; }

        // Optional override for the Offer Letter template used by this programme's NORMAL
        // (non-conditional) enrollments - falls back to the global "OfferLetter" template when null.
        public int? DocumentTemplateId { get; set; }
        [ForeignKey("DocumentTemplateId")]
        public DocumentTemplate? DocumentTemplate { get; set; }

        public Guid CreatedByUserId { get; set; }  // Created by which counsellor
        public Guid? UpdatedByUserId { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? HOPId { get; set; }
        public int GradeSchemeId { get; set; }
        public bool IsActive { get; set; }
        public decimal? StudyDuration { get; set; }

        // ----- TVET programmes only (K-Youth, SKM II & III, DKM...); null for every other programme -----
        // Since 2026-11-11 these are the programmes of SKM / DKM > Programme (SKMDKMProgrammeRepository), which had their
        // own SKMDKMProgrammes table before. ProgrammeType says which module's students and classes take the programme;
        // it is set once and never changes. A TVET programme's name is unique among all programmes; SKM / DKM classes
        // point at the programme by id (SKMClass.ProgrammeId; they stored its name until 2026-11-12).
        [MaxLength(20)]
        public string? ProgrammeType { get; set; }          // SKMDKMConstants.ProgrammeTypes_All: K-Youth, SKM, DKM
        public int? LevelFrom { get; set; }                 // education levels covered, e.g. 2 to 3 for SKM II & III, 4 to 4 for DKM;
        public int? LevelTo { get; set; }                   // a CU's code carries its level (SKMDKMConstants.CourseCodeFormat)
        // Days of leave each student of an SKM / DKM programme gets; null = the module's DefaultLeaveQuota. A student follows
        // it unless they have a quota of their own (TVETEnrollment.LeaveQuota). The days of absence at which each attendance
        // letter is due are in SKMDKMProgrammeLetterThresholds. Both are set on the Programme page (SKMDKMAttendancePolicy).
        public double? LeaveQuota { get; set; }
    }
}
