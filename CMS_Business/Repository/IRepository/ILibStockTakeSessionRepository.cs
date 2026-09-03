using System.Collections.Generic;
using System.Threading.Tasks;
using CMS_Models;

namespace CMS_Business.Repository.IRepository
{
    public interface ILibStockTakeSessionRepository
    {
        Task<LibStockTakeSessionDTO> Create(LibStockTakeSessionDTO dto);
        Task<LibStockTakeSessionDTO?> GetActive();
        Task<LibStockTakeSessionDTO?> Get(int id);
        Task<LibStockTakeSessionDTO> Close(int id, Guid endedByUserId);
        Task<IEnumerable<LibStockTakeSessionDTO>> GetAll();
        Task<LibStockTakeSessionDTO> Reopen(int id);
    }
}
