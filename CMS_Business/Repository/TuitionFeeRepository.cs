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
    public class TuitionFeeRepository : ITuitionFeeRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;

        public TuitionFeeRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<TuitionFeeDTO> Create(TuitionFeeDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = _mapper.Map<TuitionFeeDTO, TuitionFee>(objDTO);
                var addedObj = _db.TuitionFees.Add(obj);
                await _db.SaveChangesAsync();
                return _mapper.Map<TuitionFee, TuitionFeeDTO>(addedObj.Entity);
            }
        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.TuitionFees.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    _db.TuitionFees.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }
        }

        public async Task<TuitionFeeDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.TuitionFees
                    .Include(t => t.Programme)
                    .Include(t => t.StartingSemester)
                    .FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    var dto = _mapper.Map<TuitionFee, TuitionFeeDTO>(obj);
                    dto.ProgrammeName = obj.Programme?.Name;
                    dto.ProgrammeCode = obj.Programme?.Code;
                    dto.StartingSemesterName = obj.StartingSemester?.Name;
                    dto.EffectiveDate = obj.EffectiveDate;
                    return dto;
                }
                return new TuitionFeeDTO();
            }
        }

        public async Task<IEnumerable<TuitionFeeDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.TuitionFees
                    .Include(t => t.Programme)
                    .Include(t => t.StartingSemester)
                    .OrderBy(t => t.Programme.Name)
                    .ThenByDescending(t => t.StartingSemester != null ? t.StartingSemester.StartDate : DateTime.MinValue)
                    .ThenByDescending(t => t.EffectiveDate)
                    .ToListAsync();

                var dtos = new List<TuitionFeeDTO>();
                foreach (var item in data)
                {
                    var dto = _mapper.Map<TuitionFee, TuitionFeeDTO>(item);
                    dto.ProgrammeName = item.Programme?.Name;
                    dto.ProgrammeCode = item.Programme?.Code;
                    dto.StartingSemesterName = item.StartingSemester?.Name;
                    dto.EffectiveDate = item.EffectiveDate;
                    dtos.Add(dto);
                }
                return dtos;
            }
        }

        public async Task<IEnumerable<TuitionFeeDTO>> GetAllActive()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.TuitionFees
                    .Include(t => t.Programme)
                    .Include(t => t.StartingSemester)
                    .Where(t => t.IsActive)
                    .OrderBy(t => t.Programme.Name)
                    .ThenByDescending(t => t.StartingSemester != null ? t.StartingSemester.StartDate : DateTime.MinValue)
                    .ThenByDescending(t => t.EffectiveDate)
                    .ToListAsync();

                var dtos = new List<TuitionFeeDTO>();
                foreach (var item in data)
                {
                    var dto = _mapper.Map<TuitionFee, TuitionFeeDTO>(item);
                    dto.ProgrammeName = item.Programme?.Name;
                    dto.ProgrammeCode = item.Programme?.Code;
                    dto.StartingSemesterName = item.StartingSemester?.Name;
                    dto.EffectiveDate = item.EffectiveDate;
                    dtos.Add(dto);
                }
                return dtos;
            }
        }

        public async Task<IEnumerable<TuitionFeeDTO>> GetByProgrammeId(int programmeId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.TuitionFees
                    .Include(t => t.Programme)
                    .Include(t => t.StartingSemester)
                    .Where(t => t.ProgrammeId == programmeId)
                    .OrderByDescending(t => t.StartingSemester != null ? t.StartingSemester.StartDate : DateTime.MinValue)
                    .ThenByDescending(t => t.EffectiveDate)
                    .ToListAsync();

                var dtos = new List<TuitionFeeDTO>();
                foreach (var item in data)
                {
                    var dto = _mapper.Map<TuitionFee, TuitionFeeDTO>(item);
                    dto.ProgrammeName = item.Programme?.Name;
                    dto.ProgrammeCode = item.Programme?.Code;
                    dto.StartingSemesterName = item.StartingSemester?.Name;
                    dto.EffectiveDate = item.EffectiveDate;
                    dtos.Add(dto);
                }
                return dtos;
            }
        }

        public async Task<TuitionFeeDTO> GetByProgrammeAndSemester(int programmeId, int semesterId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.TuitionFees
                    .Include(t => t.Programme)
                    .Include(t => t.StartingSemester)
                    .FirstOrDefaultAsync(t => t.ProgrammeId == programmeId && t.StartingSemesterId == semesterId);

                if (obj != null)
                {
                    var dto = _mapper.Map<TuitionFee, TuitionFeeDTO>(obj);
                    dto.ProgrammeName = obj.Programme?.Name;
                    dto.ProgrammeCode = obj.Programme?.Code;
                    dto.StartingSemesterName = obj.StartingSemester?.Name;
                    return dto;
                }
                return new TuitionFeeDTO();
            }
        }

        public async Task<IEnumerable<TuitionFeeLookup>> GetLookup()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.TuitionFees
                    .Include(t => t.Programme)
                    .Where(t => t.IsActive)
                    .OrderBy(t => t.Programme.Name)
                    .ToListAsync();

                return data.Select(t => new TuitionFeeLookup
                {
                    TuitionFeeId = t.Id,
                    ProgrammeName = t.Programme?.Name ?? "",
                    FeeAmount = t.FeeAmount
                });
            }
        }

        public async Task<TuitionFeeDTO> Update(TuitionFeeDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.TuitionFees.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objFromDb.ProgrammeId = objDTO.ProgrammeId;
                    objFromDb.StartingSemesterId = objDTO.StartingSemesterId;
                    objFromDb.EffectiveDate = objDTO.EffectiveDate;
                    objFromDb.FeeAmount = objDTO.FeeAmount;
                    objFromDb.FeePerCredit = objDTO.FeePerCredit;
                    objFromDb.Description = objDTO.Description;
                    objFromDb.IsActive = objDTO.IsActive;
                    objFromDb.UpdatedDate = DateTime.UtcNow.AddHours(8);
                    objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;

                    _db.TuitionFees.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<TuitionFee, TuitionFeeDTO>(objFromDb);
                }
                return objDTO;
            }
        }
    }
}
