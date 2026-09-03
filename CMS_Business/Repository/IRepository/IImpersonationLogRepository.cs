using CMS_DataAccess;

namespace CMS_Business.Repository.IRepository
{
    public interface IImpersonationLogRepository
    {
        Task<int> LogStart(Guid adminUserId, string adminEmail, string adminName, Guid targetUserId, string targetEmail, string targetName);
        Task LogEnd(int logId);
        Task<List<ImpersonationLog>> GetAll();
    }
}
