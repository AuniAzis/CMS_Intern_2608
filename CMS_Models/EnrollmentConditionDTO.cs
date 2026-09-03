using System;

namespace CMS_Models
{
    public class EnrollmentConditionDTO
    {
        public int Id { get; set; }
        public int EnrollmentId { get; set; }
        public int ProgrammeConditionId { get; set; }
        public string ConditionDescription { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? CreatedByUserId { get; set; }
    }
}
