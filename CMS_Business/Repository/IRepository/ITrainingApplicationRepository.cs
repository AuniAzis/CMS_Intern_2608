using CMS_Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface ITrainingApplicationRepository
    {
        Task<TrainingApplicationDTO> Create(TrainingApplicationDTO objDTO);
        Task<TrainingApplicationDTO> Update(TrainingApplicationDTO objDTO);
        Task<int> Delete(int id);
        Task<TrainingApplicationDTO> Get(int id);
        Task<IEnumerable<TrainingApplicationDTO>> GetAll();
        Task<IEnumerable<TrainingApplicationDTO>> GetByStudentId(int studentId);
        Task<TrainingApplicationDTO> GetByStudentAndTrainingId(int studentId, int trainingId);
        Task<int> GetActiveCountByTrainingId(int trainingId);
    }
}
