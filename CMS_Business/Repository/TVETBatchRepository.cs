using AutoMapper;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_DataAccess.Data;
using CMS_Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CMS_Business.Repository
{
    // Batches (intakes) are TVETCompanies rows with a programme, so the cohort a student is enrolled in and the batch the
    // registry sets up are the same record. The rules live here: the name comes from the programme type, the batch number
    // and the year ("ADI SKM B1/26"), so a batch number is used once per programme type and year (B1/26 and B1/27), a
    // batch has a head instructor and at most two other buddies, and its programme is fixed once students are enrolled in it.
    public class TVETBatchRepository : ITVETBatchRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;

        public TVETBatchRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // e.g. "ADI SKM B1/26": the batch number, then the last two digits of the year (since 2026-10-28; "ADI SKM B1" before).
        public static string BatchName(string? programmeType, int batch, int year) =>
            SKMDKMConstants.BatchNamePrefix(programmeType) + batch + "/" + (year % 100).ToString("00");

        // A batch name without its year, as batches were named before 2026-10-28: "ADI SKM B1/26" -> "ADI SKM B1".
        public static string NameWithoutYear(string name)
        {
            var slash = name.LastIndexOf('/');
            return (slash < 0 ? name : name[..slash]).Trim();
        }

        public async Task<TVETBatchDTO> Create(TVETBatchDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var programme = await _db.SKMDKMProgrammes.FirstOrDefaultAsync(p => p.Id == objDTO.SKMDKMProgrammeId && p.IsActive)
                    ?? throw new InvalidOperationException("Please choose an active programme.");
                var name = await CheckedBatch(_db, objDTO, programme.Module, 0);

                var now = DateTime.UtcNow.AddHours(8);
                var obj = new TVETCompany
                {
                    Name = name,
                    SKMDKMProgrammeId = programme.Id,
                    CreatedByUserId = objDTO.CreatedByUserId,
                    CreatedDate = now,
                    UpdatedByUserId = objDTO.CreatedByUserId,
                    UpdatedDate = now,
                };
                CopyBatchFields(objDTO, obj);
                _db.TVETCompanies.Add(obj);
                await _db.SaveChangesAsync();

                await SetBuddies(_db, obj.Id, objDTO.BuddyIds, objDTO.CreatedByUserId);
                await _db.SaveChangesAsync();
                return await Get(obj.Id);
            }
        }

        public async Task<TVETBatchDTO> Update(TVETBatchDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.TVETCompanies.FirstOrDefaultAsync(c => c.Id == objDTO.Id && c.SKMDKMProgrammeId != null);
                if (objFromDb == null)
                {
                    return objDTO;
                }

                if (objDTO.SKMDKMProgrammeId != objFromDb.SKMDKMProgrammeId
                    && await _db.TVETEnrollments.AnyAsync(e => e.CompanyId == objFromDb.Id))
                {
                    throw new InvalidOperationException("Students are already enrolled in this batch, so its programme can't change. Make a new batch instead.");
                }
                var programme = await _db.SKMDKMProgrammes.FirstOrDefaultAsync(p => p.Id == objDTO.SKMDKMProgrammeId)
                    ?? throw new InvalidOperationException("Please choose the programme.");
                var name = await CheckedBatch(_db, objDTO, programme.Module, objFromDb.Id);

                // Copy every editable field. A field missing here is silently never saved.
                objFromDb.Name = name;
                objFromDb.SKMDKMProgrammeId = programme.Id;
                CopyBatchFields(objDTO, objFromDb);
                objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;
                objFromDb.UpdatedDate = DateTime.UtcNow.AddHours(8);
                await SetBuddies(_db, objFromDb.Id, objDTO.BuddyIds, objDTO.UpdatedByUserId);
                await _db.SaveChangesAsync();
                return await Get(objFromDb.Id);
            }
        }

        public async Task<TVETBatchDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var batches = await Batches(_db, _db.TVETCompanies.Where(c => c.Id == id && c.SKMDKMProgrammeId != null));
                return batches.FirstOrDefault() ?? new TVETBatchDTO();
            }
        }

        // Only a batch nothing uses yet can be deleted (e.g. one made by mistake), with its buddies. One with students, SKM /
        // DKM classes or TVET classes is retired (Active) instead.
        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.TVETCompanies.FirstOrDefaultAsync(c => c.Id == id && c.SKMDKMProgrammeId != null);
                if (obj == null)
                {
                    return 0;
                }
                var uses = new List<string>();
                if (await _db.TVETEnrollments.AnyAsync(e => e.CompanyId == id)) uses.Add("students");
                if (await _db.SKMClasses.AnyAsync(c => c.TVETCompanyId == id) || await _db.DKMClasses.AnyAsync(c => c.TVETCompanyId == id)) uses.Add("classes");
                if (await _db.TVETClasses.AnyAsync(c => c.TVETCompanyId == id)) uses.Add("TVET classes");
                if (uses.Any())
                {
                    throw new InvalidOperationException($"{obj.Name} has {string.Join(" and ", uses)}, so it can't be deleted. Untick Active to retire it instead.");
                }

                _db.TVETCompanyBuddies.RemoveRange(await _db.TVETCompanyBuddies.Where(b => b.TVETCompanyId == id).ToListAsync());
                _db.TVETCompanies.Remove(obj);
                return await _db.SaveChangesAsync();
            }
        }

        // The batches an instructor is assigned to, as the head instructor or a buddy, newest first.
        public async Task<IEnumerable<TVETBatchDTO>> GetAllAssignedTo(Guid userId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var assigned = SKMStudentQuery.BatchIdsAssignedTo(_db, userId);
                var batches = await Batches(_db, _db.TVETCompanies.Where(c => c.SKMDKMProgrammeId != null && assigned.Contains(c.Id)));
                return batches.OrderByDescending(b => b.StartDate).ThenBy(b => b.Name).ToList();
            }
        }

        public async Task<IEnumerable<TVETBatchDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var batches = await Batches(_db, _db.TVETCompanies.Where(c => c.SKMDKMProgrammeId != null));
                return batches.OrderByDescending(b => b.StartDate).ThenBy(b => b.Name).ToList();
            }
        }

        public async Task<int> NextBatchNumber(int skmdkmProgrammeId, int year)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var highest = await _db.TVETCompanies.Where(c => c.SKMDKMProgrammeId == skmdkmProgrammeId && c.Year == year).MaxAsync(c => c.Batch);
                return (highest ?? 0) + 1;
            }
        }

        public async Task<List<int>> GetHeadedProgrammeIds(Guid userId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                return await _db.TVETCompanies
                    .Where(c => c.HeadInstructorId == userId && c.IsActive && c.SKMDKMProgrammeId != null)
                    .Select(c => c.SKMDKMProgrammeId!.Value)
                    .Distinct()
                    .ToListAsync();
            }
        }

        // Checks the batch and returns its name ("ADI SKM B6/26").
        private static async Task<string> CheckedBatch(ApplicationDbContext _db, TVETBatchDTO dto, string programmeType, int id)
        {
            if (dto.Batch is null or < 1)
            {
                throw new InvalidOperationException("Please enter the batch number.");
            }
            if (dto.Year is < 2000 or > 2100)
            {
                throw new InvalidOperationException("Please enter the year.");
            }
            if (dto.StartDate == null || dto.EndDate == null)
            {
                throw new InvalidOperationException("Please enter the start and end dates.");
            }
            if (dto.EndDate < dto.StartDate)
            {
                throw new InvalidOperationException("The end date can't be before the start date.");
            }
            if (dto.OrientationDate > dto.StartDate)
            {
                throw new InvalidOperationException("The orientation date can't be after the start date.");
            }
            if (dto.HeadInstructorId == null || dto.HeadInstructorId == Guid.Empty)
            {
                throw new InvalidOperationException("Please choose the head instructor.");
            }
            var buddies = dto.BuddyIds.Where(b => b != Guid.Empty).Distinct().ToList();
            if (buddies.Contains(dto.HeadInstructorId.Value))
            {
                throw new InvalidOperationException("The head instructor can't also be one of their own buddies.");
            }
            if (buddies.Count > SKMDKMConstants.BatchBuddiesMax)
            {
                throw new InvalidOperationException($"Please choose at most {SKMDKMConstants.BatchBuddiesMax} buddies for the head instructor.");
            }

            var name = BatchName(programmeType, dto.Batch.Value, dto.Year);
            var taken = await _db.TVETCompanies.Where(c => c.Id != id).Select(c => c.Name).ToListAsync();
            if (taken.Any(n => string.Equals(n?.Trim(), name, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException($"{name} already exists. Use the next batch number for {dto.Year}.");
            }
            return name;
        }

        private static void CopyBatchFields(TVETBatchDTO dto, TVETCompany c)
        {
            c.Batch = dto.Batch;
            c.Year = dto.Year;
            c.Shift = string.IsNullOrWhiteSpace(dto.Shift) ? null : dto.Shift.Trim();
            c.OrientationDate = dto.OrientationDate;
            c.StartDate = dto.StartDate;
            c.EndDate = dto.EndDate;
            c.HeadInstructorId = dto.HeadInstructorId;
            c.IsActive = dto.IsActive;
        }

        // The batch's buddies become exactly these people.
        private static async Task SetBuddies(ApplicationDbContext _db, int batchId, IEnumerable<Guid> buddyIds, Guid? userId)
        {
            var wanted = buddyIds.Where(b => b != Guid.Empty).Distinct().ToList();
            var existing = await _db.TVETCompanyBuddies.Where(b => b.TVETCompanyId == batchId).ToListAsync();
            _db.TVETCompanyBuddies.RemoveRange(existing.Where(b => !wanted.Contains(b.UserId)));
            foreach (var id in wanted.Where(w => existing.All(b => b.UserId != w)))
            {
                _db.TVETCompanyBuddies.Add(new TVETCompanyBuddy
                    { TVETCompanyId = batchId, UserId = id, CreatedByUserId = userId, CreatedDate = DateTime.UtcNow.AddHours(8) });
            }
        }

        private static async Task<List<TVETBatchDTO>> Batches(ApplicationDbContext _db, IQueryable<TVETCompany> query)
        {
            var rows = await query.AsNoTracking().ToListAsync();
            var ids = rows.Select(r => r.Id).ToList();
            var programmes = await _db.SKMDKMProgrammes.Select(p => new { p.Id, p.Name, p.Module }).ToDictionaryAsync(p => p.Id);
            var buddies = (await _db.TVETCompanyBuddies.Where(b => ids.Contains(b.TVETCompanyId)).ToListAsync())
                .GroupBy(b => b.TVETCompanyId).ToDictionary(g => g.Key, g => g.Select(b => b.UserId).ToList());
            var students = (await _db.TVETEnrollments
                    .Where(e => e.CompanyId != null && ids.Contains(e.CompanyId.Value) && e.Status == TVETConstants.EnrollmentStatus_Active)
                    .GroupBy(e => e.CompanyId!.Value)
                    .Select(g => new { CompanyId = g.Key, Count = g.Count() })
                    .ToListAsync())
                .ToDictionary(x => x.CompanyId, x => x.Count);

            return rows.Select(r =>
            {
                var programme = r.SKMDKMProgrammeId != null && programmes.TryGetValue(r.SKMDKMProgrammeId.Value, out var p) ? p : null;
                return new TVETBatchDTO
                {
                    Id = r.Id,
                    SKMDKMProgrammeId = r.SKMDKMProgrammeId,
                    Batch = r.Batch,
                    Name = r.Name,
                    Year = r.Year,
                    Shift = r.Shift,
                    OrientationDate = r.OrientationDate,
                    StartDate = r.StartDate,
                    EndDate = r.EndDate,
                    HeadInstructorId = r.HeadInstructorId,
                    BuddyIds = buddies.TryGetValue(r.Id, out var b) ? b : new List<Guid>(),
                    IsActive = r.IsActive,
                    CreatedDate = r.CreatedDate,
                    CreatedByUserId = r.CreatedByUserId,
                    UpdatedDate = r.UpdatedDate,
                    UpdatedByUserId = r.UpdatedByUserId,
                    ProgrammeName = programme?.Name,
                    ProgrammeType = programme?.Module,
                    StudentCount = students.TryGetValue(r.Id, out var count) ? count : 0,
                };
            }).ToList();
        }
    }
}
