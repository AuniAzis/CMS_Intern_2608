using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_DataAccess.Data;
using CMS_Models;

namespace CMS_Business.Repository
{
    public class EducationLevelRepository : IEducationLevelRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context; // private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public EducationLevelRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<EducationLevelDTO> Create(EducationLevelDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = _mapper.Map<EducationLevelDTO, EducationLevel>(objDTO);
                var addedObj = _db.EducationLevels.Add(obj);
                await _db.SaveChangesAsync();

                return _mapper.Map<EducationLevel, EducationLevelDTO>(addedObj.Entity);
            }

        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.EducationLevels.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    _db.EducationLevels.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }

        }

        public async Task<EducationLevelDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.EducationLevels.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    return _mapper.Map<EducationLevel, EducationLevelDTO>(obj);
                }
                return new EducationLevelDTO();
            }

        }

        public async Task<IEnumerable<EducationLevelDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.EducationLevels.ToListAsync();
                return _mapper.Map<IEnumerable<EducationLevel>, IEnumerable<EducationLevelDTO>>(data);
            }

        }

        public async Task<IEnumerable<EducationLevelLookup>> GetLookup()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.EducationLevels.OrderBy(o => o.Name).ToListAsync();
                return _mapper.Map<IEnumerable<EducationLevel>, IEnumerable<EducationLevelLookup>>(data);
            }

        }

        public async Task<EducationLevelDTO> Update(EducationLevelDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.EducationLevels.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objFromDb.Code = objDTO.Code;
                    objFromDb.Name = objDTO.Name;
                    objFromDb.Description = objDTO.Description;
                    objFromDb.IsActive = objDTO.IsActive;

                    objFromDb.CreatedByUserId = objDTO.CreatedByUserId;
                    objFromDb.CreatedDate = objDTO.CreatedDate;
                    objFromDb.UpdatedDate = objDTO.UpdatedDate;

                    _db.EducationLevels.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<EducationLevel, EducationLevelDTO>(objFromDb);
                }
                return objDTO;
            }


        }

    }
}
