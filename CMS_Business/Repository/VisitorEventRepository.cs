using AutoMapper;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_DataAccess.Dapper.DataDataAccess;
using CMS_DataAccess.Data;
using CMS_Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository
{
    public class VisitorEventRepository : IVisitorEventRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;
        private readonly ISqlDataAccess _sql;

        public VisitorEventRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper, ISqlDataAccess sql)
        {
            _context = context;
            _mapper = mapper;
            _sql = sql;
        }
        public async Task<VisitorEventDTO> Create(VisitorEventDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = _mapper.Map<VisitorEventDTO, VisitorEvent>(objDTO);
                var addedObj = _db.VisitorEvents.Add(obj);
                await _db.SaveChangesAsync();

                return _mapper.Map<VisitorEvent, VisitorEventDTO>(addedObj.Entity);
            }
        }

        public Task<int> Delete(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<VisitorEventDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.VisitorEvents.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    return _mapper.Map<VisitorEvent, VisitorEventDTO>(obj);
                }
                return new VisitorEventDTO();
            }
        }

        public async Task<IEnumerable<VisitorEventDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.VisitorEvents.ToListAsync();
                return _mapper.Map<IEnumerable<VisitorEvent>, IEnumerable<VisitorEventDTO>>(data);
            }
        }

        public async Task<Guid> IssueApprovalToken(int visitorEventId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.VisitorEvents.FirstOrDefaultAsync(u => u.Id == visitorEventId);
                if (obj == null)
                {
                    throw new InvalidOperationException($"Visitor event {visitorEventId} not found.");
                }

                var now = DateTime.UtcNow.AddHours(8);
                // Reuse an existing unexpired, unconsumed token so re-sending the email doesn't
                // invalidate a link that's already sitting in the host's inbox.
                if (obj.ApprovalToken == null || obj.ApprovalTokenConsumedUtc != null
                    || obj.ApprovalTokenExpiresUtc == null || obj.ApprovalTokenExpiresUtc < now)
                {
                    obj.ApprovalToken = Guid.NewGuid();
                    obj.ApprovalTokenExpiresUtc = now.AddDays(14);
                    obj.ApprovalTokenConsumedUtc = null;
                    await _db.SaveChangesAsync();
                }

                return obj.ApprovalToken.Value;
            }
        }

        public async Task<VisitorEventDTO> GetByApprovalToken(Guid token)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.VisitorEvents.FirstOrDefaultAsync(u => u.ApprovalToken == token);
                if (obj != null)
                {
                    return _mapper.Map<VisitorEvent, VisitorEventDTO>(obj);
                }
                return new VisitorEventDTO();
            }
        }

        public async Task<VisitorEventDTO> ConsumeApprovalToken(Guid token, int decision)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.VisitorEvents.FirstOrDefaultAsync(u => u.ApprovalToken == token);
                if (obj == null)
                {
                    throw new InvalidOperationException("This approval link is invalid.");
                }

                var now = DateTime.UtcNow.AddHours(8);
                if (obj.ApprovalTokenConsumedUtc != null)
                {
                    throw new InvalidOperationException("This visitor request has already been processed.");
                }
                if (obj.ApprovalTokenExpiresUtc == null || obj.ApprovalTokenExpiresUtc < now)
                {
                    throw new InvalidOperationException("This approval link has expired.");
                }
                if (obj.Status != 0)
                {
                    throw new InvalidOperationException("This visitor request has already been processed.");
                }
                if (decision != 1 && decision != 2)
                {
                    throw new InvalidOperationException("Invalid decision.");
                }

                obj.Status = decision == 1 ? 1 : 2;
                obj.ApprovalDate = now;
                obj.ApprovalTokenConsumedUtc = now;
                await _db.SaveChangesAsync();
                return _mapper.Map<VisitorEvent, VisitorEventDTO>(obj);
            }
        }
        
        public async Task<IEnumerable<VisitorEventDTO>> GetAllPending()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.VisitorEvents.Where(x => x.Status == 0).ToListAsync();
                return _mapper.Map<IEnumerable<VisitorEvent>, IEnumerable<VisitorEventDTO>>(data);
            }
        }

        public async Task<VisitorEventDTO> Update(VisitorEventDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.VisitorEvents.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objFromDb.VisitorEventName = objDTO.VisitorEventName;
                    objFromDb.LevelId = objDTO.LevelId;
                    objFromDb.StartDate = objDTO.StartDate;
                    objFromDb.EndDate = objDTO.EndDate;
                    objFromDb.TimeFrame = objDTO.TimeFrame;
                    objFromDb.VisitPurpose = objDTO.VisitPurpose;
                    objFromDb.Status = objDTO.Status;
                    objFromDb.ApproverId = objDTO.ApproverId;
                    objFromDb.ApprovalDate = objDTO.ApprovalDate;
                    objFromDb.CreatedByUserId = objDTO.CreatedByUserId;
                    objFromDb.CreatedTime = objDTO.CreatedTime;
                    objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;
                    objFromDb.UpdatedTime = objDTO.UpdatedTime;
                    objFromDb.VRSupdate = objDTO.VRSupdate;
                    
                    _db.VisitorEvents.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<VisitorEvent, VisitorEventDTO>(objFromDb);
                }
                return objDTO;
            }
        }
    }
}
