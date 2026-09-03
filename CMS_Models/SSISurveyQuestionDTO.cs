using System;

namespace CMS_Models
{
    public class SSISurveyQuestionDTO
    {
        public int Id { get; set; }
        public int SSISurveyId { get; set; }
        public int SSICategoryId { get; set; }
        public string Question { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? UpdatedByUserId { get; set; }
    }
}
