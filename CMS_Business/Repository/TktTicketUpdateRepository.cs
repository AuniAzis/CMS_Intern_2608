using AutoMapper;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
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
    public class TktTicketUpdateRepository : ITktTicketUpdateRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context; // private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public TktTicketUpdateRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<TktTicketUpdateDTO> Create(TktTicketUpdateDTO objDTO)
        {
            var obj = _mapper.Map<TktTicketUpdateDTO, TktTicketUpdate>(objDTO);
            // set default values here.
            obj.CreatedDate = DateTime.UtcNow.AddHours(8);

            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var addedObj = _db.TktTicketUpdates.Add(obj);
                await _db.SaveChangesAsync();
                return _mapper.Map<TktTicketUpdate, TktTicketUpdateDTO>(addedObj.Entity);
            }
        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.TktTicketUpdates.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    _db.TktTicketUpdates.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }
        }

        public async Task<TktTicketUpdateDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.TktTicketUpdates.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    return _mapper.Map<TktTicketUpdate, TktTicketUpdateDTO>(obj);
                }
                return new TktTicketUpdateDTO();
            }
        }

        public async Task<IEnumerable<TktTicketUpdateDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.TktTicketUpdates.ToListAsync();
                return _mapper.Map<IEnumerable<TktTicketUpdate>, IEnumerable<TktTicketUpdateDTO>>(data);

            }
        }

        public async Task<IEnumerable<TktTicketUpdateDTO>> GetAllWithTktTicketId(int ticketId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.TktTicketUpdates.Where(p => p.TktTicketId == ticketId).ToListAsync();

                return _mapper.Map<IEnumerable<TktTicketUpdate>, IEnumerable<TktTicketUpdateDTO>>(data);
            }
        }

        public async Task<TktTicketUpdateDTO> Update(TktTicketUpdateDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.TktTicketUpdates.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objFromDb.ByUserId = objDTO.ByUserId;
                    objFromDb.TktTicketId = objDTO.TktTicketId;
                    objFromDb.Description = objDTO.Description;
                    objFromDb.TktUpdateRefNum = objDTO.TktUpdateRefNum;

                    objFromDb.CreatedByUserId = objDTO.CreatedByUserId;
                    objFromDb.UpdatedDate = objDTO.UpdatedDate;
                    objFromDb.CreatedDate = objDTO.CreatedDate;

                    _db.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<TktTicketUpdate, TktTicketUpdateDTO>(objFromDb);
                }
                return objDTO;
            }
        }

        public async Task<int> GetNextUpdateId()
        {
            using ApplicationDbContext db = _context.CreateDbContext();
            {
                if (await db.TktTicketUpdates.AnyAsync())
                {
                    return await db.TktTicketUpdates.MaxAsync(u => u.Id) + 1;
                }
                else
                {
                    return 1; // If the table is empty, start with ID 1
                }
            }
        }
    }
}
