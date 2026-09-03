using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_DataAccess.Data;
using CMS_Models;

namespace CMS_Business.Repository
{
    public class ScholarshipTypeRepository : IScholarshipTypeRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;

        public ScholarshipTypeRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ScholarshipTypeDTO> Create(ScholarshipTypeDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = _mapper.Map<ScholarshipTypeDTO, ScholarshipType>(objDTO);
                obj.CreatedDate = DateTime.UtcNow.AddHours(8);
                var addedObj = _db.ScholarshipTypes.Add(obj);
                await _db.SaveChangesAsync();
                return _mapper.Map<ScholarshipType, ScholarshipTypeDTO>(addedObj.Entity);
            }
        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.ScholarshipTypes.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    _db.ScholarshipTypes.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }
        }

        public async Task<ScholarshipTypeDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.ScholarshipTypes.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    return _mapper.Map<ScholarshipType, ScholarshipTypeDTO>(obj);
                }
                return new ScholarshipTypeDTO();
            }
        }

        public async Task<IEnumerable<ScholarshipTypeDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.ScholarshipTypes
                    .OrderBy(s => s.Name)
                    .ToListAsync();
                return _mapper.Map<IEnumerable<ScholarshipType>, IEnumerable<ScholarshipTypeDTO>>(data);
            }
        }

        public async Task<IEnumerable<ScholarshipTypeDTO>> GetAllActive()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.ScholarshipTypes
                    .Where(s => s.IsActive)
                    .OrderBy(s => s.Name)
                    .ToListAsync();
                return _mapper.Map<IEnumerable<ScholarshipType>, IEnumerable<ScholarshipTypeDTO>>(data);
            }
        }

        public async Task<IEnumerable<ScholarshipTypeLookup>> GetLookup()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.ScholarshipTypes
                    .Where(s => s.IsActive)
                    .OrderBy(s => s.Name)
                    .ToListAsync();
                return _mapper.Map<IEnumerable<ScholarshipType>, IEnumerable<ScholarshipTypeLookup>>(data);
            }
        }

        public async Task<ScholarshipTypeDTO> Update(ScholarshipTypeDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.ScholarshipTypes.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objFromDb.Name = objDTO.Name;
                    objFromDb.Code = objDTO.Code;
                    objFromDb.Description = objDTO.Description;
                    objFromDb.DiscountType = objDTO.DiscountType;
                    objFromDb.IsStackable = objDTO.IsStackable;
                    objFromDb.IsGpaBased = objDTO.IsGpaBased;
                    objFromDb.MinimumGpa = objDTO.MinimumGpa;
                    objFromDb.IsActive = objDTO.IsActive;
                    objFromDb.UpdatedDate = DateTime.UtcNow.AddHours(8);
                    objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;

                    _db.ScholarshipTypes.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<ScholarshipType, ScholarshipTypeDTO>(objFromDb);
                }
                return objDTO;
            }
        }
    }
}
