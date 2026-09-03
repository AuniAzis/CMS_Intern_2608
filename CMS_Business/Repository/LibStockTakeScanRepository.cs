using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_DataAccess.Data;
using CMS_Models;
using Microsoft.EntityFrameworkCore;

namespace CMS_Business.Repository
{
    public class LibStockTakeScanRepository : ILibStockTakeScanRepository
    {
        private readonly ApplicationDbContext _db;

        public LibStockTakeScanRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<LibStockTakeScanDTO> Create(LibStockTakeScanDTO dto)
        {
            var sequence = await _db.LibStockTakeScans.CountAsync(s => s.SessionId == dto.SessionId && s.LibItemId == dto.LibItemId) + 1;
            var entity = new LibStockTakeScan
            {
                SessionId = dto.SessionId,
                LibItemId = dto.LibItemId,
                ISBN = dto.ISBN,
                ScannedAt = dto.ScannedAt,
                ScannedByUserId = dto.ScannedByUserId,
                Sequence = sequence
            };
            _db.LibStockTakeScans.Add(entity);
            await _db.SaveChangesAsync();
            dto.Id = entity.Id;
            dto.Sequence = sequence;
            return dto;
        }

        public async Task<IEnumerable<LibStockTakeScanDTO>> GetBySession(int sessionId)
        {
            var data = await _db.LibStockTakeScans.Where(s => s.SessionId == sessionId).ToListAsync();
            return data.Select(entity => new LibStockTakeScanDTO
            {
                Id = entity.Id,
                SessionId = entity.SessionId,
                LibItemId = entity.LibItemId,
                ISBN = entity.ISBN,
                ScannedAt = entity.ScannedAt,
                ScannedByUserId = entity.ScannedByUserId,
                Sequence = entity.Sequence
            });
        }

        public async Task<int> GetScanCountForItem(int sessionId, int libItemId)
        {
            return await _db.LibStockTakeScans.CountAsync(s => s.SessionId == sessionId && s.LibItemId == libItemId);
        }
    }
}
