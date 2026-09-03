using CMS_Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface ITrainingAttendanceRepository
    {
        Task<TrainingAttendanceDTO> Create(TrainingAttendanceDTO objDTO);
        Task<TrainingAttendanceDTO> Update(TrainingAttendanceDTO objDTO);
        Task<int> Delete(int id);
        Task<TrainingAttendanceDTO> Get(int id);
        Task<IEnumerable<TrainingAttendanceDTO>> GetAll();
        Task<IEnumerable<TrainingAttendanceDTO>> GetByTrainingId(int trainingId);
        Task<TrainingAttendanceDTO> GetByStudentAndTrainingId(int studentId, int trainingId);
    }
}
