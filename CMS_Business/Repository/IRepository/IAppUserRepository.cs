using CMS_DataAccess;
using CMS_Models;

namespace CMS_Business.Repository.IRepository
{
    /// <summary>
    /// This repository interface access AppUsers table
    /// </summary>
    public interface IAppUserRepository
    {
        public Task<IEnumerable<AppUser>> GetAll();
        public Task<IEnumerable<AppUser>> Get(Guid aspNetUserId);
    }
}
