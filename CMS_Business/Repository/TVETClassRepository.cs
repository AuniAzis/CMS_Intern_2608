using AutoMapper;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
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
    public class TVETClassRepository : ITVETClassRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context; // private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public TVETClassRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<TVETClassDTO> Create(TVETClassDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = _mapper.Map<TVETClassDTO, TVETClass>(objDTO);
                var addedObj = _db.TVETClasses.Add(obj);
                await _db.SaveChangesAsync();

                return _mapper.Map<TVETClass, TVETClassDTO>(addedObj.Entity);
            }
        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.TVETClasses.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    _db.TVETClasses.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }
        }

        public async Task<IEnumerable<TVETClassDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.TVETClasses.ToListAsync();
                return _mapper.Map<IEnumerable<TVETClass>, IEnumerable<TVETClassDTO>>(data);
            }
        }
        
        public async Task<IEnumerable<TVETClassDTO>> GetAllActive()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.TVETClasses.Where(x => x.IsActive == true).ToListAsync();
                return _mapper.Map<IEnumerable<TVETClass>, IEnumerable<TVETClassDTO>>(data);
            }
        }

        public async Task<TVETClassDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.TVETClasses.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    return _mapper.Map<TVETClass, TVETClassDTO>(obj);
                }
                return new TVETClassDTO();
            }
        }

        public async Task<TVETClassDTO> Update(TVETClassDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.TVETClasses.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objFromDb.Name = objDTO.Name;
                    objFromDb.InstructorId = objDTO.InstructorId;
                    objFromDb.TVETCompanyId = objDTO.TVETCompanyId;
                    objFromDb.CreatedDate = objDTO.CreatedDate;
                    objFromDb.CreatedByUserId = objDTO.CreatedByUserId;
                    objFromDb.UpdatedDate = objDTO.UpdatedDate;
                    objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;
                    objFromDb.IsActive = objDTO.IsActive;

                    _db.TVETClasses.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<TVETClass, TVETClassDTO>(objFromDb);
                }
                return objDTO;
            }
        }

        public async Task<IEnumerable<TVETClassDTO>> GetAllClassInstructor(Guid instructorId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.TVETClasses.Where(c => c.InstructorId == instructorId).ToListAsync();

                var result = data.Select(d => new TVETClassDTO
                {
                    Id = d.Id,
                    Name = d.Name,
                    InstructorId = d.InstructorId
                });
            return result.ToList();
        }
        }
    }
}
