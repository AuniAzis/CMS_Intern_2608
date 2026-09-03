using System.ComponentModel.DataAnnotations;

namespace CMS_DataAccess
{
    public class ImpersonationLog
    {
        [Key] public int Id { get; set; }
        public Guid AdminUserId { get; set; }
        public string AdminEmail { get; set; } = string.Empty;
        public string AdminName { get; set; } = string.Empty;
        public Guid TargetUserId { get; set; }
        public string TargetEmail { get; set; } = string.Empty;
        public string TargetName { get; set; } = string.Empty;
        public DateTime StartedAt { get; set; } = DateTime.UtcNow.AddHours(8);
        public DateTime? EndedAt { get; set; }
    }
}
