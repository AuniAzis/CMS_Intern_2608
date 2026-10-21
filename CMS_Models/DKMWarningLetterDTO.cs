using CMS_DataAccess;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class DKMWarningLetterDTO
    {
        public int Id { get; set; }
        public int DKMStudentId { get; set; }
        public int? DKMClassId { get; set; }
        public string LetterType { get; set; } = string.Empty;
        public double AbsenceDaysAtSend { get; set; }

        [StringLength(2000)]
        public string? MeetingRemarks { get; set; }
        public DateTime? MeetingDate { get; set; }
        [StringLength(200)]
        public string? MeetingVenue { get; set; }

        public DateTime SentDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid SentByUserId { get; set; }
        public string? StudentEmailSnapshot { get; set; }
        public string? CcEmailSnapshot { get; set; }

        // display only
        public string LetterTitle => DKMConstants.WarningLetterTitle(LetterType);
    }
}
