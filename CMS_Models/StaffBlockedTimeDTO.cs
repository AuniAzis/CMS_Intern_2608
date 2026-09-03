using System;

namespace CMS_Models
{
    public class StaffBlockedTimeDTO
    {
        public int Id { get; set; }
        public Guid LeccturerId { get; set; }
        public string? Day { get; set; }
        public TimeSpan Start { get; set; }
        public TimeSpan End { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? CreatedByUserId { get; set; }
    }
}
