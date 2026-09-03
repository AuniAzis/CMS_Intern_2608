using CMS_Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IProgrammeCustomFieldRepository
    {
        Task<ProgrammeCustomFieldDTO> Create(ProgrammeCustomFieldDTO objDTO);
        Task<ProgrammeCustomFieldDTO> Update(ProgrammeCustomFieldDTO objDTO);
        Task<int> Delete(int id);
        Task<ProgrammeCustomFieldDTO> Get(int id);
        Task<IEnumerable<ProgrammeCustomFieldDTO>> GetAllByProgrammeId(int programmeId);
        Task<IEnumerable<ProgrammeCustomFieldLookup>> GetLookupByProgrammeId(int programmeId);
    }
}
