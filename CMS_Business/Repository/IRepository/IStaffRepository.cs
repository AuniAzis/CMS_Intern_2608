using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IStaffRepository
    {
        public Task<StaffDTO> Create(StaffDTO objDTO);
        public Task<StaffDTO> Update(StaffDTO objDTO);
        public Task<int> Delete(int id);
        public Task<StaffDTO> Get(int id);
        public Task<IEnumerable<StaffDTO>> GetAll();
        public Task<IEnumerable<StaffLookup>> GetLookup();
        public Task<Guid> GetManagerEmail(Guid userID);
        public Task<StaffDTO> GetManagerEmail2(Guid userID);
        public Task<StaffDTO> GetStaffByCurrentUserId(Guid currentUserId);
        public Task<string?> GetStaffNameById(Guid userId);

    }
}
