using System.Collections.Generic;
using System.Threading.Tasks;
using CMS_Models;

namespace CMS_Business.Repository.IRepository
{
    public interface ICombinedClassGroupRepository
    {
        Task<CombinedClassGroupDTO> Create(CombinedClassGroupDTO dto);
        Task<IEnumerable<CombinedClassGroupDTO>> GetAll();
        Task<CombinedClassGroupDTO> Get(int id);
        Task<int> Delete(int id);
        Task<CombinedClassGroupDTO> AddClasses(int groupId, IEnumerable<int> classIds);
    }
}