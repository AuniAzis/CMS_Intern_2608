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
    public class DKMClassRepository : IDKMClassRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;

        public DKMClassRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<DKMClassDTO> Create(DKMClassDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = _mapper.Map<DKMClassDTO, DKMClass>(objDTO);
                obj.CreatedDate = DateTime.UtcNow.AddHours(8);
                var addedObj = _db.DKMClasses.Add(obj);
                await _db.SaveChangesAsync();

                return _mapper.Map<DKMClass, DKMClassDTO>(addedObj.Entity);
            }
        }

        public async Task<DKMClassDTO> Update(DKMClassDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.DKMClasses.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    // Copy every editable field. A field missing here is silently never saved.
                    objFromDb.Name = objDTO.Name;
                    objFromDb.Programme = objDTO.Programme;
                    objFromDb.InstructorId = objDTO.InstructorId;
                    objFromDb.IsActive = objDTO.IsActive;
                    objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;
                    objFromDb.UpdatedDate = DateTime.UtcNow.AddHours(8);

                    _db.DKMClasses.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<DKMClass, DKMClassDTO>(objFromDb);
                }
                return objDTO;
            }
        }

        public async Task<DKMClassDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.DKMClasses.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    return _mapper.Map<DKMClass, DKMClassDTO>(obj);
                }
                return new DKMClassDTO();
            }
        }

        public async Task<IEnumerable<DKMClassDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.DKMClasses.OrderByDescending(c => c.IsActive).ThenBy(c => c.Name).ToListAsync();
                var result = _mapper.Map<IEnumerable<DKMClass>, IEnumerable<DKMClassDTO>>(data).ToList();
                await FillStudentCounts(_db, result);
                return result;
            }
        }

        public async Task<IEnumerable<DKMClassDTO>> GetAllByInstructor(Guid instructorId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.DKMClasses
                    .Where(c => c.InstructorId == instructorId)
                    .OrderByDescending(c => c.IsActive).ThenBy(c => c.Name)
                    .ToListAsync();
                var result = _mapper.Map<IEnumerable<DKMClass>, IEnumerable<DKMClassDTO>>(data).ToList();
                await FillStudentCounts(_db, result);
                return result;
            }
        }

        public async Task<IEnumerable<DKMClassLookup>> GetLookup()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.DKMClasses.Where(c => c.IsActive).OrderBy(c => c.Name).ToListAsync();
                return _mapper.Map<IEnumerable<DKMClass>, IEnumerable<DKMClassLookup>>(data);
            }
        }

        // Number of Active students in each class, for the class list.
        private static async Task FillStudentCounts(ApplicationDbContext _db, List<DKMClassDTO> classes)
        {
            var classIds = classes.Select(c => c.Id).ToList();
            var counts = await _db.DKMStudents
                .Where(s => s.DKMClassId != null && classIds.Contains(s.DKMClassId.Value) && s.Status == DKMConstants.StudentStatus_Active)
                .GroupBy(s => s.DKMClassId)
                .Select(g => new { DKMClassId = g.Key, Count = g.Count() })
                .ToListAsync();

            foreach (var c in classes)
            {
                c.StudentCount = counts.FirstOrDefault(x => x.DKMClassId == c.Id)?.Count ?? 0;
            }
        }
    }
}
