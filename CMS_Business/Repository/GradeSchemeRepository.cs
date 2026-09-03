using AutoMapper;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_DataAccess.Dapper.DataDataAccess;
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
    public class GradeSchemeRepository : IGradeSchemeRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly ISqlDataAccess _db;
        private readonly IMapper _mapper;

        public GradeSchemeRepository(IDbContextFactory<ApplicationDbContext> context, ISqlDataAccess db, IMapper mapper)
        {
            _context = context;
            _db = db;
            _mapper = mapper;
        }

        public async Task<GradeSchemeDTO> Create(GradeSchemeDTO objDTO)
        {
            var obj = _mapper.Map<GradeSchemeDTO, GradeScheme>(objDTO);

            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var addedObj = _db.GradeSchemes.Add(obj);
                await _db.SaveChangesAsync();
                return _mapper.Map<GradeScheme, GradeSchemeDTO>(addedObj.Entity);
            }
        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.GradeSchemes.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    _db.GradeSchemes.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }
        }

        public async Task<GradeSchemeDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {

                var obj = await _db.GradeSchemes.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    return _mapper.Map<GradeScheme, GradeSchemeDTO>(obj);
                }
                return new GradeSchemeDTO();
            }
        }

        public async Task<IEnumerable<GradeSchemeDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.GradeSchemes.ToListAsync();
                return _mapper.Map<IEnumerable<GradeScheme>, IEnumerable<GradeSchemeDTO>>(data);
            }
        }

        public async Task<IEnumerable<GradeSchemeLookup>> GetLookup()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.GradeSchemes.OrderBy(o => o.Code).ToListAsync();
                return _mapper.Map<IEnumerable<GradeScheme>, IEnumerable<GradeSchemeLookup>>(data);
            }
        }

        public async Task<int> ResolveGradeSchemeIdForProgrammeSemester(int programmeId, int semesterId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var programme = await _db.Programmes.FirstOrDefaultAsync(p => p.Id == programmeId);
                if (programme == null)
                    return 0;

                var targetSemester = await _db.Semesters.FirstOrDefaultAsync(s => s.Id == semesterId);
                if (targetSemester == null)
                    return programme.GradeSchemeId;

                var versionedSchemes = await _db.GradeSchemes
                    .Include(g => g.StartingSemester)
                    .Where(g => g.SupersedesGradeSchemeId != null && g.StartingSemesterId != null)
                    .ToListAsync();

                var resolvedId = programme.GradeSchemeId;
                while (true)
                {
                    var next = versionedSchemes
                        .Where(g => g.SupersedesGradeSchemeId == resolvedId && g.StartingSemester.StartDate <= targetSemester.StartDate)
                        .OrderByDescending(g => g.StartingSemester.StartDate)
                        .FirstOrDefault();

                    if (next == null)
                        break;

                    resolvedId = next.Id;
                }

                return resolvedId;
            }
        }

        public async Task<GradeSchemeDTO> Update(GradeSchemeDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.GradeSchemes.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objFromDb.Code = objDTO.Code;
                    objFromDb.ReplaceGPWithLevel = objDTO.ReplaceGPWithLevel;
                    objFromDb.AutoPassBoundry = objDTO.AutoPassBoundry;
                    objFromDb.MinQualifyResitGradeEntryId = objDTO.MinQualifyResitGradeEntryId;
                    objFromDb.StartingSemesterId = objDTO.StartingSemesterId;
                    objFromDb.SupersedesGradeSchemeId = objDTO.SupersedesGradeSchemeId;
                    objFromDb.CreatedByUserId = objDTO.CreatedByUserId;
                    objFromDb.CreatedDate = objDTO.CreatedDate;
                    objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;
                    objFromDb.UpdatedDate = objDTO.UpdatedDate;
                    
                    _db.GradeSchemes.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<GradeScheme, GradeSchemeDTO>(objFromDb);
                }
                return objDTO;
            }
        }
    }
}
