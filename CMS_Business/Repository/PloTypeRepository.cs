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
    public class PloTypeRepository : IPloTypeRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly ISqlDataAccess _db;
        private readonly IMapper _mapper;

        public PloTypeRepository(IDbContextFactory<ApplicationDbContext> context, ISqlDataAccess db, IMapper mapper)
        {
            _context = context;
            _db = db;
            _mapper = mapper;
        }

        public async Task<PloTypeDTO> Create(PloTypeDTO objDTO)
        {
            var obj = _mapper.Map<PloTypeDTO, PloType>(objDTO);

            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var addedObj = _db.PloTypes.Add(obj);
                await _db.SaveChangesAsync();
                return _mapper.Map<PloType, PloTypeDTO>(addedObj.Entity);
            }
        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.PloTypes.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    _db.PloTypes.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }
        }

        public async Task<PloTypeDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {

                var obj = await _db.PloTypes.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    return _mapper.Map<PloType, PloTypeDTO>(obj);
                }
                return new PloTypeDTO();
            }
        }

        public async Task<IEnumerable<PloTypeDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.PloTypes.ToListAsync();
                return _mapper.Map<IEnumerable<PloType>, IEnumerable<PloTypeDTO>>(data);
            }
        }

        public async Task<IEnumerable<PloTypeLookup>> GetLookup()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.PloTypes.OrderBy(o => o.Id).ToListAsync();
                return _mapper.Map<IEnumerable<PloType>, IEnumerable<PloTypeLookup>>(data);
            }
        }

              

        public async Task<PloTypeDTO> Update(PloTypeDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.PloTypes.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objFromDb.Name = objDTO.Name;
                    objFromDb.Code = objDTO.Code;
                    objFromDb.CreatedByUserId = objDTO.CreatedByUserId;
                    objFromDb.CreatedDate = objDTO.CreatedDate;
                    objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;
                    objFromDb.UpdatedDate = objDTO.UpdatedDate;

                    _db.PloTypes.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<PloType, PloTypeDTO>(objFromDb);
                }
                return objDTO;
            }
        }

        public async Task<PloTypeDTO> GetByCode(string plocode)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.PloTypes.FirstOrDefaultAsync(u => u.Code == plocode);
                if (obj != null)
                {
                    return _mapper.Map<PloType, PloTypeDTO>(obj);
                }
                return new PloTypeDTO();
            }
        }
    }
}
