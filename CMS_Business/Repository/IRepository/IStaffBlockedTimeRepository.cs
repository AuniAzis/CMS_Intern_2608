using CMS_Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IStaffBlockedTimeRepository
    {
        Task<IEnumerable<StaffBlockedTimeDTO>> GetAllByLeccturerId(Guid LeccturerId);
        Task<StaffBlockedTimeDTO> Create(StaffBlockedTimeDTO dto);
        Task<int> Delete(int id);
    }
}
