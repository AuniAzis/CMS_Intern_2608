using CMS_Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface ISSICategoryRepository
    {
        Task<SSICategoryDTO> Create(SSICategoryDTO objDTO);
        Task<SSICategoryDTO> Update(SSICategoryDTO objDTO);
        Task<IEnumerable<SSICategoryDTO>> GetAll();
        Task<SSICategoryDTO> Get(int id);
        Task<int> Delete(int id);
    }
}
