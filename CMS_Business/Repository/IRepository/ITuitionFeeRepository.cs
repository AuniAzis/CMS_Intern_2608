using System.Collections.Generic;
using System.Threading.Tasks;
using CMS_Models;

namespace CMS_Business.Repository.IRepository
{
    public interface ITuitionFeeRepository
    {
        Task<TuitionFeeDTO> Create(TuitionFeeDTO objDTO);
        Task<TuitionFeeDTO> Update(TuitionFeeDTO objDTO);
        Task<int> Delete(int id);
        Task<TuitionFeeDTO> Get(int id);
        Task<IEnumerable<TuitionFeeDTO>> GetAll();
        Task<IEnumerable<TuitionFeeDTO>> GetAllActive();
        Task<IEnumerable<TuitionFeeDTO>> GetByProgrammeId(int programmeId);
        Task<TuitionFeeDTO> GetByProgrammeAndSemester(int programmeId, int semesterId);
        Task<IEnumerable<TuitionFeeLookup>> GetLookup();
    }
}
