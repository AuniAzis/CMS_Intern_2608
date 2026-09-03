using CMS_Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface ITrainingCourseRepository
    {
        Task<TrainingCourseDTO> Create(TrainingCourseDTO objDTO);
        Task<TrainingCourseDTO> Update(TrainingCourseDTO objDTO);
        Task<int> Delete(int id);
        Task<TrainingCourseDTO> Get(int id);
        Task<TrainingCourseDTO> GetByExternalId(int externalId);
        Task<IEnumerable<TrainingCourseDTO>> GetAll();
    }
}
