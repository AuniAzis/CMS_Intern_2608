using CMS_Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IELEClubPointEligibleProgrammeRepository
    {
        Task<ELEClubPointEligibleProgrammeDTO> Create(ELEClubPointEligibleProgrammeDTO objDTO);
        Task<int> Delete(int id);
        Task<IEnumerable<ELEClubPointEligibleProgrammeDTO>> GetAll();
        Task<bool> IsProgrammeEligible(int programmeId);
    }
}
