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
    public class ELEClubEventRepository : IELEClubEventRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;
        private readonly IELERubricRepository _rubricRepository;

        public ELEClubEventRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper, IELERubricRepository rubricRepository)
        {
            _context = context;
            _mapper = mapper;
            _rubricRepository = rubricRepository;
        }

        // Returns null when RubricGroupId is set but Hours/LearningOutcomeCount don't match
        // any cell in that group's matrix - callers must treat that as a validation failure,
        // not silently save 0 points.
        private async Task<decimal?> ResolvePointsValue(ELEClubEventDTO objDTO)
        {
            if (!objDTO.RubricGroupId.HasValue)
            {
                return objDTO.PointsValue;
            }

            var cell = await _rubricRepository.LookupCellValue(objDTO.RubricGroupId.Value, objDTO.Hours, null, objDTO.LearningOutcomeCount, null);
            return cell?.Value;
        }

        public async Task<ELEClubEventDTO> Create(ELEClubEventDTO objDTO)
        {
            var resolvedPoints = await ResolvePointsValue(objDTO);
            if (resolvedPoints == null)
            {
                return null;
            }

            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = _mapper.Map<ELEClubEventDTO, ELEClubEvent>(objDTO);
                obj.PointsValue = resolvedPoints.Value;
                var addedObj = _db.ELEClubEvents.Add(obj);
                await _db.SaveChangesAsync();
                return await MapWithDisplay(_db, addedObj.Entity);
            }
        }

        public async Task<ELEClubEventDTO> Update(ELEClubEventDTO objDTO)
        {
            var resolvedPoints = await ResolvePointsValue(objDTO);
            if (resolvedPoints == null)
            {
                return null;
            }

            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.ELEClubEvents.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objFromDb.Title = objDTO.Title;
                    objFromDb.Description = objDTO.Description;
                    objFromDb.EventDate = objDTO.EventDate;
                    objFromDb.StartTime = objDTO.StartTime;
                    objFromDb.EndTime = objDTO.EndTime;
                    objFromDb.Venue = objDTO.Venue;
                    objFromDb.MaxPax = objDTO.MaxPax;
                    objFromDb.RubricGroupId = objDTO.RubricGroupId;
                    objFromDb.Hours = objDTO.Hours;
                    objFromDb.LearningOutcomeCount = objDTO.LearningOutcomeCount;
                    objFromDb.PointsValue = resolvedPoints.Value;
                    objFromDb.PointAwardMode = objDTO.PointAwardMode;
                    objFromDb.UpdatedDate = objDTO.UpdatedDate;
                    objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;

                    _db.ELEClubEvents.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return await MapWithDisplay(_db, objFromDb);
                }
                return objDTO;
            }
        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.ELEClubEvents.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    _db.ELEClubEvents.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }
        }

        public async Task<ELEClubEventDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.ELEClubEvents.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    return await MapWithDisplay(_db, obj);
                }
                return new ELEClubEventDTO();
            }
        }

        public async Task<IEnumerable<ELEClubEventDTO>> GetAllByClubId(int clubId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.ELEClubEvents
                    .Where(e => e.ClubId == clubId)
                    .OrderByDescending(e => e.EventDate)
                    .ToListAsync();
                return await MapWithDisplay(_db, data);
            }
        }

        public async Task<IEnumerable<ELEClubEventDTO>> GetUpcomingPublished()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var today = DateTime.UtcNow.AddHours(8).Date;
                var data = await _db.ELEClubEvents
                    .Where(e => e.Status == "Published" && e.EventDate >= today)
                    .OrderBy(e => e.EventDate)
                    .ToListAsync();
                return await MapWithDisplay(_db, data);
            }
        }

        public async Task<ELEClubEventDTO> Publish(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.ELEClubEvents.FirstOrDefaultAsync(u => u.Id == id);
                if (obj == null)
                {
                    return new ELEClubEventDTO();
                }
                obj.Status = "Published";
                await _db.SaveChangesAsync();
                return await MapWithDisplay(_db, obj);
            }
        }

        public async Task<ELEClubEventDTO> Cancel(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.ELEClubEvents.FirstOrDefaultAsync(u => u.Id == id);
                if (obj == null)
                {
                    return new ELEClubEventDTO();
                }
                obj.Status = "Cancelled";
                await _db.SaveChangesAsync();
                return await MapWithDisplay(_db, obj);
            }
        }

        private async Task<ELEClubEventDTO> MapWithDisplay(ApplicationDbContext db, ELEClubEvent obj)
        {
            var dto = _mapper.Map<ELEClubEvent, ELEClubEventDTO>(obj);
            var club = await db.ELEClubs.FirstOrDefaultAsync(c => c.Id == obj.ClubId);
            var student = await db.Students.FirstOrDefaultAsync(s => s.Id == obj.CreatedByStudentId);
            dto.ClubName = club?.Name;
            dto.CreatedByStudentName = student?.FormalName;
            dto.RegisteredCount = await db.ELEClubEventRegistrations.CountAsync(r => r.ClubEventId == obj.Id && r.Status == "Registered");
            if (obj.RubricGroupId.HasValue)
            {
                dto.RubricGroupName = (await db.ELERubricGroups.FirstOrDefaultAsync(g => g.Id == obj.RubricGroupId.Value))?.Name;
            }
            return dto;
        }

        private async Task<IEnumerable<ELEClubEventDTO>> MapWithDisplay(ApplicationDbContext db, List<ELEClubEvent> objs)
        {
            var clubIds = objs.Select(e => e.ClubId).Distinct().ToList();
            var studentIds = objs.Select(e => e.CreatedByStudentId).Distinct().ToList();
            var clubs = await db.ELEClubs.Where(c => clubIds.Contains(c.Id)).ToListAsync();
            var students = await db.Students.Where(s => studentIds.Contains(s.Id)).ToListAsync();
            var eventIds = objs.Select(e => e.Id).ToList();
            var registeredCounts = await db.ELEClubEventRegistrations
                .Where(r => eventIds.Contains(r.ClubEventId) && r.Status == "Registered")
                .GroupBy(r => r.ClubEventId)
                .Select(g => new { ClubEventId = g.Key, Count = g.Count() })
                .ToListAsync();
            var rubricGroupIds = objs.Where(e => e.RubricGroupId.HasValue).Select(e => e.RubricGroupId.Value).Distinct().ToList();
            var rubricGroups = await db.ELERubricGroups.Where(g => rubricGroupIds.Contains(g.Id)).ToListAsync();

            var result = new List<ELEClubEventDTO>();
            foreach (var obj in objs)
            {
                var dto = _mapper.Map<ELEClubEvent, ELEClubEventDTO>(obj);
                dto.ClubName = clubs.FirstOrDefault(c => c.Id == obj.ClubId)?.Name;
                dto.CreatedByStudentName = students.FirstOrDefault(s => s.Id == obj.CreatedByStudentId)?.FormalName;
                dto.RegisteredCount = registeredCounts.FirstOrDefault(r => r.ClubEventId == obj.Id)?.Count ?? 0;
                dto.RubricGroupName = obj.RubricGroupId.HasValue ? rubricGroups.FirstOrDefault(g => g.Id == obj.RubricGroupId.Value)?.Name : null;
                result.Add(dto);
            }
            return result;
        }
    }
}
