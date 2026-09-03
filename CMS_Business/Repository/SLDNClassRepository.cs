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
    public class SLDNClassRepository : ISLDNClassRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context; // private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public SLDNClassRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<SLDNClassDTO> Create(SLDNClassDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = _mapper.Map<SLDNClassDTO, SLDNClass>(objDTO);
                var addedObj = _db.SLDNClasses.Add(obj);
                await _db.SaveChangesAsync();

                return _mapper.Map<SLDNClass, SLDNClassDTO>(addedObj.Entity);
            }
        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.SLDNClasses.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    _db.SLDNClasses.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }
        }

        public async Task<IEnumerable<SLDNClassDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.SLDNClasses.ToListAsync();
                return _mapper.Map<IEnumerable<SLDNClass>, IEnumerable<SLDNClassDTO>>(data);
            }
        }
        
        public async Task<IEnumerable<SLDNClassDTO>> GetAllActive()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.SLDNClasses.Where(x => x.IsActive == true).ToListAsync();
                return _mapper.Map<IEnumerable<SLDNClass>, IEnumerable<SLDNClassDTO>>(data);
            }
        }

        public async Task<SLDNClassDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.SLDNClasses.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    return _mapper.Map<SLDNClass, SLDNClassDTO>(obj);
                }
                return new SLDNClassDTO();
            }
        }

        public async Task<SLDNClassDTO> Update(SLDNClassDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.SLDNClasses.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objFromDb.Name = objDTO.Name;
                    objFromDb.InstructorId = objDTO.InstructorId;
                    objFromDb.SLDNCompanyId = objDTO.SLDNCompanyId;
                    objFromDb.CreatedDate = objDTO.CreatedDate;
                    objFromDb.CreatedByUserId = objDTO.CreatedByUserId;
                    objFromDb.UpdatedDate = objDTO.UpdatedDate;
                    objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;
                    objFromDb.IsActive = objDTO.IsActive;

                    _db.SLDNClasses.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<SLDNClass, SLDNClassDTO>(objFromDb);
                }
                return objDTO;
            }
        }

        public async Task<IEnumerable<SLDNClassDTO>> GetAllClassInstructor(Guid instructorId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.SLDNClasses.Where(c => c.InstructorId == instructorId).ToListAsync();

                var result = data.Select(d => new SLDNClassDTO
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
