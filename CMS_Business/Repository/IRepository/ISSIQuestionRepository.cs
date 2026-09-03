using CMS_Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface ISSIQuestionRepository
    {
        Task<SSIQuestionDTO> Create(SSIQuestionDTO objDTO);
        Task<SSIQuestionDTO> Update(SSIQuestionDTO objDTO);
        Task<int> Delete(int id);
        Task<IEnumerable<SSIQuestionDTO>> GetAll();
        Task<SSIQuestionDTO> Get(int id);
    }
}
