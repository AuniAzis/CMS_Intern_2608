using System.Collections.Generic;
using System.Threading.Tasks;
using CMS_Models;

namespace CMS_Business.Repository.IRepository
{
    public interface ILibStockTakeScanRepository
    {
        Task<LibStockTakeScanDTO> Create(LibStockTakeScanDTO dto);
        Task<IEnumerable<LibStockTakeScanDTO>> GetBySession(int sessionId);
        Task<int> GetScanCountForItem(int sessionId, int libItemId);
    }
}
