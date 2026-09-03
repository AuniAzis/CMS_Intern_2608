using System;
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
    public class LibStockTakeSessionRepository : ILibStockTakeSessionRepository
    {
        private readonly ApplicationDbContext _db;

        public LibStockTakeSessionRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<LibStockTakeSessionDTO> Create(LibStockTakeSessionDTO dto)
        {
            var entity = new LibStockTakeSession
            {
                StartedAt = dto.StartedAt,
                StartedByUserId = dto.StartedByUserId,
                Status = dto.Status
            };
            _db.LibStockTakeSessions.Add(entity);
            await _db.SaveChangesAsync();
            dto.Id = entity.Id;
            return dto;
        }

        public async Task<LibStockTakeSessionDTO?> GetActive()
        {
            var entity = await _db.LibStockTakeSessions.FirstOrDefaultAsync(s => s.Status == "Active");
            if (entity == null) return null;
            return new LibStockTakeSessionDTO
            {
                Id = entity.Id,
                StartedAt = entity.StartedAt,
                EndedAt = entity.EndedAt,
                StartedByUserId = entity.StartedByUserId,
                EndedByUserId = entity.EndedByUserId,
                Status = entity.Status
            };
        }

        public async Task<LibStockTakeSessionDTO?> Get(int id)
        {
            var entity = await _db.LibStockTakeSessions.FindAsync(id);
            if (entity == null) return null;
            return new LibStockTakeSessionDTO
            {
                Id = entity.Id,
                StartedAt = entity.StartedAt,
                EndedAt = entity.EndedAt,
                StartedByUserId = entity.StartedByUserId,
                EndedByUserId = entity.EndedByUserId,
                Status = entity.Status
            };
        }

        public async Task<LibStockTakeSessionDTO> Close(int id, Guid endedByUserId)
        {
            var entity = await _db.LibStockTakeSessions.FindAsync(id);
            if (entity == null) throw new Exception("Session not found");
            entity.Status = "Closed";
            entity.EndedAt = DateTime.UtcNow.AddHours(8);
            entity.EndedByUserId = endedByUserId;
            _db.LibStockTakeSessions.Update(entity);
            await _db.SaveChangesAsync();
            return new LibStockTakeSessionDTO
            {
                Id = entity.Id,
                StartedAt = entity.StartedAt,
                EndedAt = entity.EndedAt,
                StartedByUserId = entity.StartedByUserId,
                EndedByUserId = entity.EndedByUserId,
                Status = entity.Status
            };
        }

        public async Task<IEnumerable<LibStockTakeSessionDTO>> GetAll()
        {
            var data = await _db.LibStockTakeSessions.OrderByDescending(s => s.StartedAt).ToListAsync();
            return data.Select(entity => new LibStockTakeSessionDTO
            {
                Id = entity.Id,
                StartedAt = entity.StartedAt,
                EndedAt = entity.EndedAt,
                StartedByUserId = entity.StartedByUserId,
                EndedByUserId = entity.EndedByUserId,
                Status = entity.Status
            });
        }

        public async Task<LibStockTakeSessionDTO> Reopen(int id)
        {
            var entity = await _db.LibStockTakeSessions.FindAsync(id);
            if (entity == null) throw new Exception("Session not found");
            entity.Status = "Active";
            entity.EndedAt = null;
            entity.EndedByUserId = null;
            _db.LibStockTakeSessions.Update(entity);
            await _db.SaveChangesAsync();
            return new LibStockTakeSessionDTO
            {
                Id = entity.Id,
                StartedAt = entity.StartedAt,
                EndedAt = entity.EndedAt,
                StartedByUserId = entity.StartedByUserId,
                EndedByUserId = entity.EndedByUserId,
                Status = entity.Status
            };
        }
    }
}
