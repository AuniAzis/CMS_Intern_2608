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
    public class ProgrammeCustomFieldRepository : IProgrammeCustomFieldRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;

        public ProgrammeCustomFieldRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ProgrammeCustomFieldDTO> Create(ProgrammeCustomFieldDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = _mapper.Map<ProgrammeCustomFieldDTO, ProgrammeCustomField>(objDTO);
                var addedObj = _db.ProgrammeCustomFields.Add(obj);
                await _db.SaveChangesAsync();
                return _mapper.Map<ProgrammeCustomField, ProgrammeCustomFieldDTO>(addedObj.Entity);
            }
        }

        // Returns -1 if the field is already referenced by an enrollment's captured values (blocked; toggle IsActive off instead), 0 if not found, otherwise rows affected.
        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.ProgrammeCustomFields.FirstOrDefaultAsync(u => u.Id == id);
                if (obj == null)
                {
                    return 0;
                }

                // An SKM / DKM programme's fields are rows here too (since 2026-11-12), with their values in the module's table.
                bool isInUse = await _db.EnrollmentCustomFieldValues.AnyAsync(v => v.ProgrammeCustomFieldId == id)
                    || await _db.SKMStudentCustomFieldValues.AnyAsync(v => v.ProgrammeCustomFieldId == id)
                    || await _db.DKMStudentCustomFieldValues.AnyAsync(v => v.ProgrammeCustomFieldId == id);
                if (isInUse)
                {
                    return -1;
                }

                _db.ProgrammeCustomFields.Remove(obj);
                return await _db.SaveChangesAsync();
            }
        }

        public async Task<ProgrammeCustomFieldDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.ProgrammeCustomFields.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    return _mapper.Map<ProgrammeCustomField, ProgrammeCustomFieldDTO>(obj);
                }
                return new ProgrammeCustomFieldDTO();
            }
        }

        public async Task<IEnumerable<ProgrammeCustomFieldDTO>> GetAllByProgrammeId(int programmeId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.ProgrammeCustomFields
                    .Where(p => p.ProgrammeId == programmeId)
                    .OrderBy(p => p.DisplayOrder)
                    .ToListAsync();
                return _mapper.Map<IEnumerable<ProgrammeCustomField>, IEnumerable<ProgrammeCustomFieldDTO>>(data);
            }
        }

        public async Task<IEnumerable<ProgrammeCustomFieldLookup>> GetLookupByProgrammeId(int programmeId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.ProgrammeCustomFields
                    .Where(p => p.ProgrammeId == programmeId && p.IsActive)
                    .OrderBy(p => p.DisplayOrder)
                    .ToListAsync();
                return _mapper.Map<IEnumerable<ProgrammeCustomField>, IEnumerable<ProgrammeCustomFieldLookup>>(data);
            }
        }

        public async Task<ProgrammeCustomFieldDTO> Update(ProgrammeCustomFieldDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.ProgrammeCustomFields.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objFromDb.FieldName = objDTO.FieldName;
                    objFromDb.FieldType = objDTO.FieldType;
                    objFromDb.DisplayOrder = objDTO.DisplayOrder;
                    objFromDb.IsActive = objDTO.IsActive;
                    objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;
                    objFromDb.UpdatedDate = objDTO.UpdatedDate;

                    _db.ProgrammeCustomFields.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<ProgrammeCustomField, ProgrammeCustomFieldDTO>(objFromDb);
                }
                return objDTO;
            }
        }
    }
}
