using CMS_Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IProgrammeConditionRepository
    {
        Task<ProgrammeConditionDTO> Create(ProgrammeConditionDTO objDTO);
        Task<ProgrammeConditionDTO> Update(ProgrammeConditionDTO objDTO);
        Task<int> Delete(int id);
        Task<ProgrammeConditionDTO> Get(int id);
        Task<IEnumerable<ProgrammeConditionDTO>> GetAllByProgrammeId(int programmeId);
        Task<IEnumerable<ProgrammeConditionLookup>> GetLookupByProgrammeId(int programmeId);
    }
}
