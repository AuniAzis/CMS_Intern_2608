using CMS_Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface ISSISurveyRepository
    {
        Task<SSISurveyDTO> Create(SSISurveyDTO objDTO);
        Task<SSISurveyDTO> Update(SSISurveyDTO objDTO);
        Task<int> Delete(int id);
        Task<IEnumerable<SSISurveyDTO>> GetAll();
        Task<SSISurveyDTO> Get(int id);
    }
}
