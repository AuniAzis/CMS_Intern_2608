using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_DataAccess.Data;
using CMS_Models;

namespace CMS_Business.Repository
{
    public class ProgrammeConditionRepository : IProgrammeConditionRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;

        public ProgrammeConditionRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ProgrammeConditionDTO> Create(ProgrammeConditionDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = _mapper.Map<ProgrammeConditionDTO, ProgrammeCondition>(objDTO);
                var addedObj = _db.ProgrammeConditions.Add(obj);
                await _db.SaveChangesAsync();
                return _mapper.Map<ProgrammeCondition, ProgrammeConditionDTO>(addedObj.Entity);
            }
        }

        // Returns -1 if the condition is already referenced by an enrollment's offer letter (blocked; toggle IsActive off instead), 0 if not found, otherwise rows affected.
        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.ProgrammeConditions.FirstOrDefaultAsync(u => u.Id == id);
                if (obj == null)
                {
                    return 0;
                }

                bool isInUse = await _db.EnrollmentConditions.AnyAsync(e => e.ProgrammeConditionId == id);
                if (isInUse)
                {
                    return -1;
                }

                _db.ProgrammeConditions.Remove(obj);
                return await _db.SaveChangesAsync();
            }
        }

        public async Task<ProgrammeConditionDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.ProgrammeConditions.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    return _mapper.Map<ProgrammeCondition, ProgrammeConditionDTO>(obj);
                }
                return new ProgrammeConditionDTO();
            }
        }

        public async Task<IEnumerable<ProgrammeConditionDTO>> GetAllByProgrammeId(int programmeId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.ProgrammeConditions
                    .Where(p => p.ProgrammeId == programmeId)
                    .OrderBy(p => p.Description)
                    .ToListAsync();
                return _mapper.Map<IEnumerable<ProgrammeCondition>, IEnumerable<ProgrammeConditionDTO>>(data);
            }
        }

        public async Task<IEnumerable<ProgrammeConditionLookup>> GetLookupByProgrammeId(int programmeId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.ProgrammeConditions
                    .Where(p => p.ProgrammeId == programmeId && p.IsActive)
                    .OrderBy(p => p.Description)
                    .ToListAsync();
                return _mapper.Map<IEnumerable<ProgrammeCondition>, IEnumerable<ProgrammeConditionLookup>>(data);
            }
        }

        public async Task<ProgrammeConditionDTO> Update(ProgrammeConditionDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.ProgrammeConditions.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objFromDb.Description = objDTO.Description;
                    objFromDb.DocumentTemplateId = objDTO.DocumentTemplateId;
                    objFromDb.IsActive = objDTO.IsActive;
                    objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;
                    objFromDb.UpdatedDate = objDTO.UpdatedDate;

                    _db.ProgrammeConditions.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<ProgrammeCondition, ProgrammeConditionDTO>(objFromDb);
                }
                return objDTO;
            }
        }
    }
}
