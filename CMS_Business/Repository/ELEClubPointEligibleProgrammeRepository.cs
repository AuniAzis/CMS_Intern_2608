using AutoMapper;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_DataAccess.Data;
using CMS_Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CMS_Business.Repository
{
    public class ELEClubPointEligibleProgrammeRepository : IELEClubPointEligibleProgrammeRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;

        public ELEClubPointEligibleProgrammeRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ELEClubPointEligibleProgrammeDTO> Create(ELEClubPointEligibleProgrammeDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var existing = await _db.ELEClubPointEligibleProgrammes.FirstOrDefaultAsync(p => p.ProgrammeId == objDTO.ProgrammeId);
                if (existing != null)
                {
                    existing.IsActive = true;
                    await _db.SaveChangesAsync();
                    return await MapWithDisplay(_db, existing);
                }

                var obj = _mapper.Map<ELEClubPointEligibleProgrammeDTO, ELEClubPointEligibleProgramme>(objDTO);
                var addedObj = _db.ELEClubPointEligibleProgrammes.Add(obj);
                await _db.SaveChangesAsync();
                return await MapWithDisplay(_db, addedObj.Entity);
            }
        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.ELEClubPointEligibleProgrammes.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    _db.ELEClubPointEligibleProgrammes.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }
        }

        public async Task<IEnumerable<ELEClubPointEligibleProgrammeDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.ELEClubPointEligibleProgrammes.ToListAsync();
                var programmeIds = data.Select(p => p.ProgrammeId).ToList();
                var programmes = await _db.Programmes.Where(p => programmeIds.Contains(p.Id)).ToListAsync();

                var result = new List<ELEClubPointEligibleProgrammeDTO>();
                foreach (var obj in data)
                {
                    var dto = _mapper.Map<ELEClubPointEligibleProgramme, ELEClubPointEligibleProgrammeDTO>(obj);
                    var programme = programmes.FirstOrDefault(p => p.Id == obj.ProgrammeId);
                    dto.ProgrammeName = programme?.Name;
                    dto.ProgrammeCode = programme?.Code;
                    result.Add(dto);
                }
                return result.OrderBy(d => d.ProgrammeName);
            }
        }

        public async Task<bool> IsProgrammeEligible(int programmeId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                return await _db.ELEClubPointEligibleProgrammes.AnyAsync(p => p.ProgrammeId == programmeId && p.IsActive);
            }
        }

        private async Task<ELEClubPointEligibleProgrammeDTO> MapWithDisplay(ApplicationDbContext db, ELEClubPointEligibleProgramme obj)
        {
            var dto = _mapper.Map<ELEClubPointEligibleProgramme, ELEClubPointEligibleProgrammeDTO>(obj);
            var programme = await db.Programmes.FirstOrDefaultAsync(p => p.Id == obj.ProgrammeId);
            dto.ProgrammeName = programme?.Name;
            dto.ProgrammeCode = programme?.Code;
            return dto;
        }
    }
}
