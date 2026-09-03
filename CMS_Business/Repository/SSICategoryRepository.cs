using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_Models;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS_DataAccess.Data;

namespace CMS_Business.Repository
{
    public class SSICategoryRepository : ISSICategoryRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;
        public SSICategoryRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<SSICategoryDTO> Create(SSICategoryDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            var entity = _mapper.Map<SSICategoryDTO, SSICategory>(objDTO);
            _db.SSICategories.Add(entity);
            await _db.SaveChangesAsync();
            return _mapper.Map<SSICategory, SSICategoryDTO>(entity);
        }

        public async Task<SSICategoryDTO> Update(SSICategoryDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            var entity = await _db.SSICategories.FindAsync(objDTO.Id);
            if (entity == null) return null;
            entity.CategoryName = objDTO.CategoryName;
            entity.CategoryCode = objDTO.CategoryCode;
            entity.Support = objDTO.Support;
            entity.Applicable = objDTO.Applicable;
            entity.CategoryPIC = objDTO.CategoryPIC;
            entity.Sequence = objDTO.Sequence;
            entity.UpdatedDate = objDTO.UpdatedDate ?? System.DateTime.UtcNow.AddHours(8);
            entity.UpdatedByUserId = objDTO.UpdatedByUserId;
            await _db.SaveChangesAsync();
            return _mapper.Map<SSICategory, SSICategoryDTO>(entity);
        }

        public async Task<IEnumerable<SSICategoryDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            var cats = await _db.SSICategories.ToListAsync();
            return _mapper.Map<IEnumerable<SSICategory>, IEnumerable<SSICategoryDTO>>(cats);
        }

        public async Task<SSICategoryDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            var entity = await _db.SSICategories.FindAsync(id);
            return _mapper.Map<SSICategory, SSICategoryDTO>(entity);
        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            var entity = await _db.SSICategories.FindAsync(id);
            if (entity == null) return 0;
            _db.SSICategories.Remove(entity);
            return await _db.SaveChangesAsync();
        }
    }
}
