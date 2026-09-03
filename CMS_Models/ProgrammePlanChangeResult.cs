using System.Collections.Generic;

namespace CMS_Models
{
    public class ProgrammePlanChangeResult
    {
        public bool Success { get; set; }
        public bool ConflictExists { get; set; }
        public int MovedCount { get; set; }
        public List<string> DroppedCourseCodes { get; set; } = new List<string>();
    }
}
