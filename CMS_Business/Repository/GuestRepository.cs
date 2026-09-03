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
    public class GuestRepository : IGuestRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly ISqlDataAccess _db;
        private readonly IMapper _mapper;

        public GuestRepository(IDbContextFactory<ApplicationDbContext> context, ISqlDataAccess db, IMapper mapper)
        {
            _context = context;
            _db = db;
            _mapper = mapper;
        }

        public async Task<GuestDTO> Create(GuestDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = _mapper.Map<GuestDTO, Guest>(objDTO);
                var addedObj = _db.Guests.Add(obj);
                await _db.SaveChangesAsync();

                return _mapper.Map<Guest, GuestDTO>(addedObj.Entity);
            }
        }

        public async Task<GuestDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.Guests.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    return _mapper.Map<Guest, GuestDTO>(obj);
                }
                return new GuestDTO();
            }
        }

        public async Task<IEnumerable<GuestDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.Guests.ToListAsync();
                return _mapper.Map<IEnumerable<Guest>, IEnumerable<GuestDTO>>(data);
            }
        }

        public async Task<IEnumerable<GuestDTO>> GetAllWithEventId(int eventId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.Guests.Where(e=> e.CrmEventId == eventId).ToListAsync();
                return _mapper.Map<IEnumerable<Guest>, IEnumerable<GuestDTO>>(data);
            }
        }
    }
}
