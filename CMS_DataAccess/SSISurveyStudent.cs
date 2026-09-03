using System;

namespace CMS_DataAccess
{
    public class SSISurveyStudent
    {
        public int Id { get; set; }
        public int SSISurveyId { get; set; }
        public int StudentId { get; set; }
        public int? ClassId { get; set; } // For lecturer evaluation
        public Guid? LecturerId { get; set; } // For lecturer evaluation
        public DateTime CompletedDate { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? UpdatedByUserId { get; set; }
    }
}
