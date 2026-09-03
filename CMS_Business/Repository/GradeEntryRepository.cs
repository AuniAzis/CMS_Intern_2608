using CMS_Business.Repository.IRepository;
using CMS_DataAccess.Data;
using CMS_DataAccess;
using CMS_Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CMS_DataAccess.Dapper.DataDataAccess;

namespace CMS_Business.Repository
{
    public class GradeEntryRepository : IGradeEntryRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly ISqlDataAccess _db;
        private readonly IMapper _mapper;

        public GradeEntryRepository(IDbContextFactory<ApplicationDbContext> context, ISqlDataAccess db, IMapper mapper)
        {
            _context = context;
            _db = db;
            _mapper = mapper;
        }

        public async Task<GradeEntryDTO> Create(GradeEntryDTO objDTO)
        {
            var obj = _mapper.Map<GradeEntryDTO, GradeEntry>(objDTO);

            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var addedObj = _db.GradeEntries.Add(obj);
                await _db.SaveChangesAsync();
                return _mapper.Map<GradeEntry, GradeEntryDTO>(addedObj.Entity);
            }
        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.GradeEntries.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    _db.GradeEntries.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }
        }

        public async Task<GradeEntryDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.GradeEntries.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    return _mapper.Map<GradeEntry, GradeEntryDTO>(obj);
                }
                return new GradeEntryDTO();
            }
        }

        public async Task<IEnumerable<GradeEntryDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.GradeEntries.ToListAsync();
                return _mapper.Map<IEnumerable<GradeEntry>, IEnumerable<GradeEntryDTO>>(data);
            }
        }

        public async Task<IEnumerable<GradeEntryDTO>> GetAllByGradeSchemeId(int gradeSchemeId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.GradeEntries.Where(p => p.GradeSchemeId == gradeSchemeId).OrderBy(x=>x.Sequance).ToListAsync();
                return _mapper.Map<IEnumerable<GradeEntry>, IEnumerable<GradeEntryDTO>>(data);
            }
        }

        public async Task<IEnumerable<GradeEntryDTO>> DuplicateToGradeScheme(int sourceGradeSchemeId, int targetGradeSchemeId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var sourceEntries = await _db.GradeEntries.Where(e => e.GradeSchemeId == sourceGradeSchemeId).ToListAsync();
                if (!sourceEntries.Any())
                {
                    return new List<GradeEntryDTO>();
                }

                var existingLetters = new HashSet<string>(
                    await _db.GradeEntries.Where(e => e.GradeSchemeId == targetGradeSchemeId).Select(e => e.Lettter).ToListAsync(),
                    StringComparer.OrdinalIgnoreCase);

                var entriesToDuplicate = sourceEntries.Where(e => !existingLetters.Contains(e.Lettter)).ToList();
                if (!entriesToDuplicate.Any())
                {
                    return new List<GradeEntryDTO>();
                }

                var newEntries = entriesToDuplicate.Select(e => new GradeEntry
                {
                    GradeSchemeId = targetGradeSchemeId,
                    Sequance = e.Sequance,
                    Lettter = e.Lettter,
                    LowerBoundry = e.LowerBoundry,
                    GradePoint = e.GradePoint,
                    Achievement = e.Achievement,
                    Remark = e.Remark,
                }).ToList();

                _db.GradeEntries.AddRange(newEntries);
                await _db.SaveChangesAsync();

                return _mapper.Map<IEnumerable<GradeEntry>, IEnumerable<GradeEntryDTO>>(newEntries);
            }
        }

        public async Task<GradeEntryDTO> Update(GradeEntryDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.GradeEntries.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objFromDb.GradeSchemeId = objDTO.GradeSchemeId;
                    objFromDb.Sequance = objDTO.Sequance;
                    objFromDb.Lettter = objDTO.Lettter;
                    objFromDb.LowerBoundry = objDTO.LowerBoundry;
                    objFromDb.GradePoint = objDTO.GradePoint;
                    objFromDb.Achievement = objDTO.Achievement;
                    objFromDb.Remark = objDTO.Remark;                    
                    objFromDb.CreatedByUserId = objDTO.CreatedByUserId;
                    objFromDb.CreatedDate = objDTO.CreatedDate;
                    objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;
                    objFromDb.UpdatedDate = objDTO.UpdatedDate;

                    _db.GradeEntries.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<GradeEntry, GradeEntryDTO>(objFromDb);
                }
                return objDTO;
            }
        }
    }
}
