using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_DataAccess.Data;
using CMS_Models;
using CMS_DataAccess.Dapper.DataDataAccess;
using Microsoft.Data.SqlClient.Server;
using Microsoft.SqlServer.Server;

namespace CMS_Business.Repository
{
    public class CrmEventRepository : ICrmEventRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context; // private readonly ApplicationDbContext _db;
        private readonly ISqlDataAccess _db;
        private readonly IMapper _mapper;

        public CrmEventRepository(IDbContextFactory<ApplicationDbContext> context, ISqlDataAccess db, IMapper mapper)
        {
            _context = context;
            _db = db;
            _mapper = mapper;
        }


        public async Task<CrmEventDTO> Create(CrmEventDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = _mapper.Map<CrmEventDTO, CrmEvent>(objDTO);
                // set default values here.
                // obj.CreatedDate = DateTime.UtcNow.AddHours(8);

                var addedObj =  _db.CrmEvents.Add(obj);
                await _db.SaveChangesAsync();

               return _mapper.Map<CrmEvent, CrmEventDTO>(addedObj.Entity);
            }

        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.CrmEvents.FirstOrDefaultAsync(u => u.Id==id);
                if (obj!=null)
                {
                    _db.CrmEvents.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }

        }

        public async Task<CrmEventDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.CrmEvents.FirstOrDefaultAsync(u => u.Id==id);
                if (obj!=null)
                {
                   return _mapper.Map<CrmEvent, CrmEventDTO>(obj);
                }
                return new CrmEventDTO();
            }

        }

        public async Task<IEnumerable<CrmEventDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.CrmEvents.ToListAsync();
                return _mapper.Map<IEnumerable<CrmEvent>, IEnumerable<CrmEventDTO>>(data);
            }

        }

        public async Task<IEnumerable<CrmEventDTO>> GetAllWithCategoryId(int categoryId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.CrmEvents.Where(p => p.CrmEventCategoryId == categoryId).ToListAsync();
                return _mapper.Map<IEnumerable<CrmEvent>, IEnumerable<CrmEventDTO>>(data);
            }
        }

        public async Task<CrmEventDTO> GetIdByName(string name)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.CrmEvents.FirstOrDefaultAsync(u => u.Name.ToLower() == name.ToLower());
                if (obj != null)
                {
                    return _mapper.Map<CrmEvent, CrmEventDTO>(obj);
                }
                return new CrmEventDTO();
            }
        }

        public async Task<CrmEventDTO> GetLatestEvent(DateTime date)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.CrmEvents.FirstOrDefaultAsync(u => u.EventDate == date);
                if (obj != null)
                {
                    return _mapper.Map<CrmEvent, CrmEventDTO>(obj);
                }
                return new CrmEventDTO();
            }
        }

        public async Task<CrmEventDTO> GetLatestOpenDay()
        {
                using ApplicationDbContext _db = _context.CreateDbContext();
                {
                    var obj = await _db.CrmEvents.OrderByDescending(x => x.CreatedDate).FirstOrDefaultAsync();
                    if (obj != null)
                    {
                        return _mapper.Map<CrmEvent, CrmEventDTO>(obj);
                    }
                    return new CrmEventDTO();
                }

        }



        //public async Task<IEnumerable<CrmEventLookup>> GetLookup()
        //{
        //    using ApplicationDbContext _db = _context.CreateDbContext();
        //    {
        //        var data = await _db.CrmEvents.OrderBy(o => o.Name).ToListAsync();
        //        return _mapper.Map<IEnumerable<CrmEvent>, IEnumerable<CrmEventLookup>>(data);
        //    }

        //}


        public async Task<IEnumerable<CrmEventLookup>> GetLookup() =>
            await _db.LoadDataSQL<CrmEventLookup>(
                //@"SELECT Id AS CrmEventId, Name + ' on ' + FORMAT(EventDate, 'dd/M/yyyy ') AS Name
                @"SELECT Id AS CrmEventId, ISNULL(Name + ' on ' + FORMAT(EventDate, 'dd/M/yyyy '),Name) AS Name
                FROM  dbo.CrmEvents
                ORDER BY Name"
        );

        public async Task<CrmEventDTO> Update(CrmEventDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.CrmEvents.FirstOrDefaultAsync(u => u.Id==objDTO.Id);
                if (objFromDb!=null)
                {
                    objFromDb.Name=objDTO.Name;
                    objFromDb.CrmEventCategoryId = objDTO.CrmEventCategoryId;
                    objFromDb.EventDate = objDTO.EventDate;

                    objFromDb.EventEndDate = objDTO.EventEndDate;

                    objFromDb.CreatedByUserId = objDTO.CreatedByUserId;
                    objFromDb.CreatedDate = objDTO.CreatedDate;
                    objFromDb.UpdatedDate = objDTO.UpdatedDate;

                    _db.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<CrmEvent, CrmEventDTO>(objFromDb);
                }
                return objDTO;
            }


        }
    }
}
