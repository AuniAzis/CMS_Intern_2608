using System;

namespace CMS_DataAccess
{
    public class StaffBlockedTime
    {
        public int Id { get; set; }
        public Guid LeccturerId { get; set; }
        /// <summary>
        /// Day label: Mon/Tue/Wed/Thu/Fri/Sat/Sun. If null or empty, applies to all days.
        /// </summary>
        public string? Day { get; set; }
        /// <summary>
        /// Time of day when block starts (time-of-day portion used)
        /// </summary>
        public TimeSpan Start { get; set; }
        /// <summary>
        /// Time of day when block ends (time-of-day portion used)
        /// </summary>
        public TimeSpan End { get; set; }

        public DateTime? CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? CreatedByUserId { get; set; }
    }
}
