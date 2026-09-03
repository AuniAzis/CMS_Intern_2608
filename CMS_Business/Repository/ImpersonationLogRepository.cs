using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_DataAccess.Data;
using Microsoft.EntityFrameworkCore;

namespace CMS_Business.Repository
{
    public class ImpersonationLogRepository : IImpersonationLogRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

        public ImpersonationLogRepository(IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<int> LogStart(Guid adminUserId, string adminEmail, string adminName, Guid targetUserId, string targetEmail, string targetName)
        {
            using var context = _contextFactory.CreateDbContext();
            var log = new ImpersonationLog
            {
                AdminUserId = adminUserId,
                AdminEmail = adminEmail,
                AdminName = adminName,
                TargetUserId = targetUserId,
                TargetEmail = targetEmail,
                TargetName = targetName,
                StartedAt = DateTime.UtcNow.AddHours(8)
            };
            context.ImpersonationLogs.Add(log);
            await context.SaveChangesAsync();
            return log.Id;
        }

        public async Task LogEnd(int logId)
        {
            using var context = _contextFactory.CreateDbContext();
            var log = await context.ImpersonationLogs.FirstOrDefaultAsync(l => l.Id == logId);
            if (log != null && log.EndedAt == null)
            {
                log.EndedAt = DateTime.UtcNow.AddHours(8);
                await context.SaveChangesAsync();
            }
        }

        public async Task<List<ImpersonationLog>> GetAll()
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.ImpersonationLogs.OrderByDescending(l => l.StartedAt).ToListAsync();
        }
    }
}
