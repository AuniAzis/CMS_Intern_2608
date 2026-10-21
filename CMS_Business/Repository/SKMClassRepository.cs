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
    public class SKMClassRepository : ISKMClassRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;

        public SKMClassRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<SKMClassDTO> Create(SKMClassDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = _mapper.Map<SKMClassDTO, SKMClass>(objDTO);
                obj.CreatedDate = DateTime.UtcNow.AddHours(8);
                var addedObj = _db.SKMClasses.Add(obj);
                await _db.SaveChangesAsync();

                return _mapper.Map<SKMClass, SKMClassDTO>(addedObj.Entity);
            }
        }

        public async Task<SKMClassDTO> Update(SKMClassDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.SKMClasses.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    // Copy every editable field. A field missing here is silently never saved.
                    objFromDb.Name = objDTO.Name;
                    objFromDb.Programme = objDTO.Programme;
                    objFromDb.InstructorId = objDTO.InstructorId;
                    objFromDb.IsActive = objDTO.IsActive;
                    objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;
                    objFromDb.UpdatedDate = DateTime.UtcNow.AddHours(8);

                    _db.SKMClasses.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<SKMClass, SKMClassDTO>(objFromDb);
                }
                return objDTO;
            }
        }

        public async Task<SKMClassDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.SKMClasses.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    return _mapper.Map<SKMClass, SKMClassDTO>(obj);
                }
                return new SKMClassDTO();
            }
        }

        public async Task<IEnumerable<SKMClassDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.SKMClasses.OrderByDescending(c => c.IsActive).ThenBy(c => c.Name).ToListAsync();
                var result = _mapper.Map<IEnumerable<SKMClass>, IEnumerable<SKMClassDTO>>(data).ToList();
                await FillStudentCounts(_db, result);
                return result;
            }
        }

        public async Task<IEnumerable<SKMClassDTO>> GetAllByInstructor(Guid instructorId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.SKMClasses
                    .Where(c => c.InstructorId == instructorId)
                    .OrderByDescending(c => c.IsActive).ThenBy(c => c.Name)
                    .ToListAsync();
                var result = _mapper.Map<IEnumerable<SKMClass>, IEnumerable<SKMClassDTO>>(data).ToList();
                await FillStudentCounts(_db, result);
                return result;
            }
        }

        public async Task<IEnumerable<SKMClassLookup>> GetLookup()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.SKMClasses.Where(c => c.IsActive).OrderBy(c => c.Name).ToListAsync();
                return _mapper.Map<IEnumerable<SKMClass>, IEnumerable<SKMClassLookup>>(data);
            }
        }

        // Number of Active students in each class, for the class list.
        private static async Task FillStudentCounts(ApplicationDbContext _db, List<SKMClassDTO> classes)
        {
            var classIds = classes.Select(c => c.Id).ToList();
            var counts = await _db.SKMStudents
                .Where(s => s.SKMClassId != null && classIds.Contains(s.SKMClassId.Value) && s.Status == SKMConstants.StudentStatus_Active)
                .GroupBy(s => s.SKMClassId)
                .Select(g => new { SKMClassId = g.Key, Count = g.Count() })
                .ToListAsync();

            foreach (var c in classes)
            {
                c.StudentCount = counts.FirstOrDefault(x => x.SKMClassId == c.Id)?.Count ?? 0;
            }
        }
    }
}
