using AutoMapper;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_DataAccess.Data;
using CMS_Models;
using Microsoft.EntityFrameworkCore;

namespace CMS_Business.Repository
{
    public class FinDocsCategoryRepository: IFinDocsCategoryRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context; // private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public FinDocsCategoryRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<FinDocsCategoryDTO> Create(FinDocsCategoryDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = _mapper.Map<FinDocsCategoryDTO, FinDocsCategory>(objDTO);
                obj.CreatedDate = DateTime.UtcNow.AddHours(8);
                var addedObj = _db.FinDocsCategories.Add(obj);
                await _db.SaveChangesAsync();

                return _mapper.Map<FinDocsCategory, FinDocsCategoryDTO>(addedObj.Entity);
            }
        }

        public async Task<FinDocsCategoryDTO> Update(FinDocsCategoryDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.FinDocsCategories.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objFromDb.DocTypeName = objDTO.DocTypeName;
                    objFromDb.CreatedDate = objDTO.CreatedDate;
                    objFromDb.CreatedByUserId = objDTO.CreatedByUserId;
                    objFromDb.UpdatedDate = objDTO.UpdatedDate;

                    _db.FinDocsCategories.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<FinDocsCategory, FinDocsCategoryDTO>(objFromDb);
                }
                return objDTO;
            }
        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.FinDocsCategories.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    _db.FinDocsCategories.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }
        }

        public async Task<FinDocsCategoryDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.FinDocsCategories.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    return _mapper.Map<FinDocsCategory, FinDocsCategoryDTO>(obj);
                }
                return new FinDocsCategoryDTO();
            }
        }

        public async Task<IEnumerable<FinDocsCategoryDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.FinDocsCategories.ToListAsync();
                return _mapper.Map<IEnumerable<FinDocsCategory>, IEnumerable<FinDocsCategoryDTO>>(data);

                //return _mapper.Map<IEnumerable<LibItemType>, IEnumerable<LibItemTypeDTO>>(_db.LibItemTypes);
            };
        }

        public async Task<IEnumerable<FinDocsCategoryLookup>> GetLookup()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.FinDocsCategories.OrderBy(o => o.DocTypeName).ToListAsync();
                return _mapper.Map<IEnumerable<FinDocsCategory>, IEnumerable<FinDocsCategoryLookup>>(data);
            }
        }
    }
}
