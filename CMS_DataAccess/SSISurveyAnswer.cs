using System;

namespace CMS_DataAccess
{
    public class SSISurveyAnswer
    {
        public int Id { get; set; }
        public int SSISurveyId { get; set; }
        public int SSIQuestionId { get; set; }
        public int StudentId { get; set; }
        public int? ClassId { get; set; } // For lecturer evaluation
        public Guid? LecturerId { get; set; } // For lecturer evaluation
        public int Rank { get; set; } // 1-5 ranking
        public string? Comment { get; set; } // Optional comment
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? UpdatedByUserId { get; set; }
    }
}
