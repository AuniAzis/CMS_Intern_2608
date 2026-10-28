using CMS_Models;
using Microsoft.AspNetCore.Identity;

namespace CMS_Business.Repository.IRepository
{
    /// <summary>
    /// This repository interface access AspNetUser information through ASP.NET built-in APIs.
    /// </summary>
    public interface IUserRepository
    {
        public List<UserLookup> GetAllUsers();
        public Task<List<UserLookup>> GetAllLecturerAsync();
        public Task<List<UserLookup>> GetAllInstructor();
        public List<UserRoleLookup> GetAllRoles();
        public Task<string> GetDerivedName(Guid userId);
        public Task<string> GetEmail(Guid userId);
        public Task<string> GetInitialEmail(Guid userId);
        public Task<IEnumerable<UserRoleDTO>> GetAllUserRoleDTO();
        public Task Create(Guid userId, Guid roleId);
        public Task CreateWithDapper(UserRoleDTO dto);
        public Task Delete(Guid userId, string roleName);
        public Task<Guid> GetGuidByEmail(string userEmail);
        public List<IdentityUser> GetAllActiveUser();
        public Task<string> GetUserNameById(Guid userId);
        public Task<List<UserLookup>> GetAllTVETBatchStaffAsync();   // head instructors and buddies of a batch (Intake tab)
        public Task<List<UserLookup>> GetAllTVETLecturerAsync();
        public Task<List<UserLookup>> GetAllHOSAsync();
        public Task<List<UserLookup>> GetAllVisitingFacultyAsync();
        public Task<List<UserLookup>> GetAllSKMInstructorAsync();
        public Task<List<UserLookup>> GetAllDKMInstructorAsync();
        public Task SetUserLockout(Guid userId, bool lockout);
    }
}
