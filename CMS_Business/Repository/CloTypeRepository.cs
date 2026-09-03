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
    public class CloTypeRepository : ICloTypeRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly ISqlDataAccess _db;
        private readonly IMapper _mapper;

        public CloTypeRepository(IDbContextFactory<ApplicationDbContext> context, ISqlDataAccess db, IMapper mapper)
        {
            _context = context;
            _db = db;
            _mapper = mapper;
        }

        public async Task<CloTypeDTO> Create(CloTypeDTO objDTO)
        {
            var obj = _mapper.Map<CloTypeDTO, CloType>(objDTO);

            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var addedObj = _db.CloTypes.Add(obj);
                await _db.SaveChangesAsync();
                return _mapper.Map<CloType, CloTypeDTO>(addedObj.Entity);
            }
        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.CloTypes.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    _db.CloTypes.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }
        }

        public async Task<CloTypeDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {

                var obj = await _db.CloTypes.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    return _mapper.Map<CloType, CloTypeDTO>(obj);
                }
                return new CloTypeDTO();
            }
        }

        public async Task<IEnumerable<CloTypeDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.CloTypes.ToListAsync();
                return _mapper.Map<IEnumerable<CloType>, IEnumerable<CloTypeDTO>>(data);
            }
        }

        public async Task<IEnumerable<CloTypeLookup>> GetLookup()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.CloTypes.OrderBy(o => o.Code).ToListAsync();
                return _mapper.Map<IEnumerable<CloType>, IEnumerable<CloTypeLookup>>(data);
            }
        }

        public async Task<CloTypeDTO> Update(CloTypeDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.CloTypes.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objFromDb.Code = objDTO.Code;
                    objFromDb.CreatedByUserId = objDTO.CreatedByUserId;
                    objFromDb.CreatedDate = objDTO.CreatedDate;
                    objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;
                    objFromDb.UpdatedDate = objDTO.UpdatedDate;

                    _db.CloTypes.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<CloType, CloTypeDTO>(objFromDb);
                }
                return objDTO;
            }
        }
    }
}
