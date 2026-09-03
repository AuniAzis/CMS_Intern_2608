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

namespace CMS_Business.Repository
{
    public class SchoolRepository : ISchoolRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context; // private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public SchoolRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<SchoolDTO> Create(SchoolDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = _mapper.Map<SchoolDTO, School>(objDTO);
                var addedObj =  _db.Schools.Add(obj);
                await _db.SaveChangesAsync();

                return _mapper.Map<School, SchoolDTO>(addedObj.Entity);
            }

        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.Schools.FirstOrDefaultAsync(u => u.Id==id);
                if (obj!=null)
                {
                    _db.Schools.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }

        }

        public async Task<SchoolDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.Schools.FirstOrDefaultAsync(u => u.Id==id);
                if (obj!=null)
                {
                   return _mapper.Map<School, SchoolDTO>(obj);
                }
                return new SchoolDTO();
            }

        }

        public async Task<string?> GetSchoolNameById(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.Schools.FirstOrDefaultAsync(u => u.Id == id);
                return obj?.Name; 
            }
        }

        public async Task<IEnumerable<SchoolDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.Schools.ToListAsync();
                return _mapper.Map<IEnumerable<School>, IEnumerable<SchoolDTO>>(data);
            }

        }

        public async Task<IEnumerable<SchoolLookup>> GetLookup()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.Schools.OrderBy(o => o.Name).ToListAsync();
                return _mapper.Map<IEnumerable<School>, IEnumerable<SchoolLookup>>(data);
            }

        }

        public async Task<SchoolDTO> Update(SchoolDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.Schools.FirstOrDefaultAsync(u => u.Id==objDTO.Id);
                if (objFromDb!=null)
                {
                    objFromDb.Code=objDTO.Code;
                    objFromDb.Name = objDTO.Name;
                    objFromDb.Description = objDTO.Description;
                    objFromDb.IsActive = objDTO.IsActive;
                    objFromDb.HOSId = objDTO.HOSId;
                    
                    objFromDb.CreatedByUserId = objDTO.CreatedByUserId;
                    objFromDb.CreatedDate = objDTO.CreatedDate;
                    objFromDb.UpdatedDate = objDTO.UpdatedDate;

                    _db.Schools.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<School, SchoolDTO>(objFromDb);
                }
                return objDTO;
            }


        }

    }
}
