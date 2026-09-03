using AutoMapper;
using Microsoft.EntityFrameworkCore;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_DataAccess.Data;
using CMS_Models;

namespace CMS_Business.Repository
{
    public class CrmEventCategoryRepository : ICrmEventCategoryRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context; // private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public CrmEventCategoryRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<CrmEventCategoryDTO> Create(CrmEventCategoryDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = _mapper.Map<CrmEventCategoryDTO, CrmEventCategory>(objDTO);
                // set default value here.
                obj.CreatedDate = DateTime.UtcNow.AddHours(8);
                //obj.UpdatedDate = DateTime.UtcNow.AddHours(8);

                var addedObj =  _db.CrmEventCategories.Add(obj);
                await _db.SaveChangesAsync();

               return _mapper.Map<CrmEventCategory, CrmEventCategoryDTO>(addedObj.Entity);
            }

        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.CrmEventCategories.FirstOrDefaultAsync(u => u.Id==id);
                if (obj!=null)
                {
                    _db.CrmEventCategories.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }
        }

        public async Task<CrmEventCategoryDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.CrmEventCategories.FirstOrDefaultAsync(u => u.Id==id);
                if (obj!=null)
                {
                   return _mapper.Map<CrmEventCategory, CrmEventCategoryDTO>(obj);
                }
                return new CrmEventCategoryDTO();
            }
        }

        public async Task<IEnumerable<CrmEventCategoryDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.CrmEventCategories.ToListAsync();
                return _mapper.Map<IEnumerable<CrmEventCategory>, IEnumerable<CrmEventCategoryDTO>>(data);
            }

        }

        public async Task<IEnumerable<CrmEventCategoryLookup>> GetLookup()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                return _mapper.Map<IEnumerable<CrmEventCategory>, IEnumerable<CrmEventCategoryLookup>>(
                    _db.CrmEventCategories.OrderBy(o => o.Name)
                    );
            }
        }

        public async Task<CrmEventCategoryDTO> Update(CrmEventCategoryDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.CrmEventCategories.FirstOrDefaultAsync(u => u.Id==objDTO.Id);
                if (objFromDb!=null)
                {
                    objFromDb.Name=objDTO.Name;
                    objFromDb.CreatedDate = objDTO.CreatedDate;

                    objFromDb.CreatedByUserId = objDTO.CreatedByUserId;
                    objFromDb.UpdatedDate = objDTO.UpdatedDate;

                    _db.CrmEventCategories.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<CrmEventCategory, CrmEventCategoryDTO>(objFromDb);
                }
                return objDTO;
            }


        }
    }
}
