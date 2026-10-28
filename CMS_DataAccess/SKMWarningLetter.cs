using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    // An attendance reminder / warning letter sent to an SKM student, like AttendanceLetter for CMS students.
    // Each level (R1 -> W1 -> W2 -> FW) is sent at most once per student, in order.
    [Index(nameof(SKMStudentId), nameof(LetterType), IsUnique = true)]
    public class SKMWarningLetter
    {
        [Key]
        public int Id { get; set; }
        public int SKMStudentId { get; set; }
        public int? SKMClassId { get; set; }                // the student's class when the letter was sent
        [StringLength(10)]
        public string LetterType { get; set; } = string.Empty;   // SKMConstants.WarningLetter_*
        public double AbsenceDaysAtSend { get; set; }
        public string? MeetingRemarks { get; set; }         // Final Warning only: the meeting about the student's absenteeism
        public DateTime? MeetingDate { get; set; }          // Final Warning only, optional
        [StringLength(200)]
        public string? MeetingVenue { get; set; }           // Final Warning only, optional
        public DateTime SentDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid SentByUserId { get; set; }
        [StringLength(200)]
        public string? StudentEmailSnapshot { get; set; }
        [StringLength(500)]
        public string? CcEmailSnapshot { get; set; }
        // The letter as it was sent: a blob <folder>/<guid>/<name>.pdf (StudentFileNames.AttendanceLetter), which the student
        // opens from their dashboard. Null for letters sent before 2026-10-27, which were only emailed.
        [StringLength(300)]
        public string? PdfFileName { get; set; }
    }
}
