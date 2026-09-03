using CMS_Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IELEClubEventRepository
    {
        Task<ELEClubEventDTO> Create(ELEClubEventDTO objDTO);
        Task<ELEClubEventDTO> Update(ELEClubEventDTO objDTO);
        Task<int> Delete(int id);
        Task<ELEClubEventDTO> Get(int id);
        Task<IEnumerable<ELEClubEventDTO>> GetAllByClubId(int clubId);
        Task<IEnumerable<ELEClubEventDTO>> GetUpcomingPublished();
        Task<ELEClubEventDTO> Publish(int id);
        Task<ELEClubEventDTO> Cancel(int id);
    }
}
