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
    public class ProgrammePlanRepository : IProgrammePlanRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;

        public ProgrammePlanRepository(IDbContextFactory<ApplicationDbContext> context)
        {
            _context = context;
        }

        public async Task<ProgrammePlanDTO> Create(ProgrammePlanDTO objDTO)
        {
            using var _db = _context.CreateDbContext();
            var obj = new ProgrammePlan
            {
                IntakeId = objDTO.IntakeId,
                ProgrammeId = objDTO.ProgrammeId,
                SemSeq = objDTO.SemSeq,
                CourseId = objDTO.CourseId,
                IsElective = objDTO.IsElective,
                ElectiveGroup = objDTO.ElectiveGroup,
                CreatedDate = DateTime.UtcNow.AddHours(8),
                CreatedByUserId = objDTO.CreatedByUserId
            };
            _db.ProgrammePlans.Add(obj);
            await _db.SaveChangesAsync();

            // Reload with includes in the same context
            var created = await _db.ProgrammePlans
                .Include(p => p.Programme)
                .Include(p => p.Intake)
                .Include(p => p.Course)
                .FirstOrDefaultAsync(p => p.Id == obj.Id);
            return created != null ? MapToDTO(created) : new ProgrammePlanDTO();
        }

        public async Task<ProgrammePlanDTO> Update(ProgrammePlanDTO objDTO)
        {
            using var _db = _context.CreateDbContext();
            var obj = await _db.ProgrammePlans.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
            if (obj != null)
            {
                obj.SemSeq = objDTO.SemSeq;
                obj.CourseId = objDTO.CourseId;
                obj.IsElective = objDTO.IsElective;
                obj.ElectiveGroup = objDTO.ElectiveGroup;
                obj.UpdatedDate = DateTime.UtcNow.AddHours(8);
                obj.UpdatedByUserId = objDTO.UpdatedByUserId;
                _db.ProgrammePlans.Update(obj);
                await _db.SaveChangesAsync();

                // Reload with includes in the same context
                var updated = await _db.ProgrammePlans
                    .Include(p => p.Programme)
                    .Include(p => p.Intake)
                    .Include(p => p.Course)
                    .FirstOrDefaultAsync(p => p.Id == obj.Id);
                return updated != null ? MapToDTO(updated) : objDTO;
            }
            return objDTO;
        }

        public async Task<int> Delete(int id)
        {
            using var _db = _context.CreateDbContext();
            var obj = await _db.ProgrammePlans.FirstOrDefaultAsync(u => u.Id == id);
            if (obj != null)
            {
                _db.ProgrammePlans.Remove(obj);
                return await _db.SaveChangesAsync();
            }
            return 0;
        }

        public async Task<int> DeleteByProgrammeAndIntake(int programmeId, int intakeId)
        {
            using var _db = _context.CreateDbContext();
            var items = await _db.ProgrammePlans
                .Where(p => p.ProgrammeId == programmeId && p.IntakeId == intakeId)
                .ToListAsync();
            if (!items.Any())
                return 0;

            _db.ProgrammePlans.RemoveRange(items);
            return await _db.SaveChangesAsync();
        }

        public async Task<ProgrammePlanChangeResult> ChangeProgramme(int oldProgrammeId, int intakeId, int newProgrammeId, Guid updatedByUserId)
        {
            using var _db = _context.CreateDbContext();

            if (oldProgrammeId == newProgrammeId)
                return new ProgrammePlanChangeResult { Success = false };

            var conflict = await _db.ProgrammePlans.AnyAsync(p => p.ProgrammeId == newProgrammeId && p.IntakeId == intakeId);
            if (conflict)
                return new ProgrammePlanChangeResult { Success = false, ConflictExists = true };

            var items = await _db.ProgrammePlans
                .Include(p => p.Course)
                .Where(p => p.ProgrammeId == oldProgrammeId && p.IntakeId == intakeId)
                .ToListAsync();

            if (!items.Any())
                return new ProgrammePlanChangeResult { Success = false };

            var targetCourses = await _db.Courses
                .Where(c => c.ProgrammeId == newProgrammeId)
                .ToListAsync();

            var targetByCode = new Dictionary<string, Course>(StringComparer.OrdinalIgnoreCase);
            foreach (var c in targetCourses)
            {
                if (!targetByCode.ContainsKey(c.Code))
                    targetByCode[c.Code] = c;
            }

            var result = new ProgrammePlanChangeResult { Success = true };

            foreach (var item in items)
            {
                if (targetByCode.TryGetValue(item.Course.Code, out var matchedCourse))
                {
                    item.ProgrammeId = newProgrammeId;
                    item.CourseId = matchedCourse.Id;
                    item.UpdatedDate = DateTime.UtcNow.AddHours(8);
                    item.UpdatedByUserId = updatedByUserId;
                    result.MovedCount++;
                }
                else
                {
                    result.DroppedCourseCodes.Add(item.Course.Code);
                    _db.ProgrammePlans.Remove(item);
                }
            }

            await _db.SaveChangesAsync();
            return result;
        }

        public async Task<ProgrammePlanDTO> Get(int id)
        {
            using var _db = _context.CreateDbContext();
            var obj = await _db.ProgrammePlans
                .Include(p => p.Programme)
                .Include(p => p.Intake)
                .Include(p => p.Course)
                .FirstOrDefaultAsync(u => u.Id == id);
            return obj != null ? MapToDTO(obj) : new ProgrammePlanDTO();
        }

        public async Task<IEnumerable<ProgrammePlanDTO>> GetAll()
        {
            using var _db = _context.CreateDbContext();
            var data = await _db.ProgrammePlans
                .Include(p => p.Programme)
                .Include(p => p.Intake)
                .Include(p => p.Course)
                .OrderBy(p => p.ProgrammeId)
                .ThenBy(p => p.IntakeId)
                .ThenBy(p => p.SemSeq)
                .ThenBy(p => p.Course.Code)
                .ToListAsync();
            return data.Select(MapToDTO);
        }

        public async Task<IEnumerable<ProgrammePlanDTO>> GetByProgrammeAndIntake(int programmeId, int intakeId)
        {
            using var _db = _context.CreateDbContext();
            var data = await _db.ProgrammePlans
                .Include(p => p.Programme)
                .Include(p => p.Intake)
                .Include(p => p.Course)
                .Where(p => p.ProgrammeId == programmeId && p.IntakeId == intakeId)
                .OrderBy(p => p.SemSeq)
                .ThenBy(p => p.Course.Code)
                .ToListAsync();
            return data.Select(MapToDTO);
        }

        public async Task<IEnumerable<ProgrammePlanDTO>> GetByProgrammeIntakeAndSemSeq(int programmeId, int intakeId, int semSeq)
        {
            using var _db = _context.CreateDbContext();
            var data = await _db.ProgrammePlans
                .Include(p => p.Programme)
                .Include(p => p.Intake)
                .Include(p => p.Course)
                .Where(p => p.ProgrammeId == programmeId && p.IntakeId == intakeId && p.SemSeq == semSeq)
                .OrderBy(p => p.Course.Code)
                .ToListAsync();
            return data.Select(MapToDTO);
        }

        private ProgrammePlanDTO MapToDTO(ProgrammePlan obj)
        {
            return new ProgrammePlanDTO
            {
                Id = obj.Id,
                IntakeId = obj.IntakeId,
                IntakeName = obj.Intake?.Name,
                ProgrammeId = obj.ProgrammeId,
                ProgrammeName = obj.Programme?.Name,
                ProgrammeCode = obj.Programme?.Code,
                SemSeq = obj.SemSeq,
                CourseId = obj.CourseId,
                CourseCode = obj.Course?.Code,
                CourseName = obj.Course?.Name,
                CreditHour = obj.Course?.CreditHour ?? 0,
                CreatedDate = obj.CreatedDate,
                CreatedByUserId = obj.CreatedByUserId,
                UpdatedDate = obj.UpdatedDate,
                UpdatedByUserId = obj.UpdatedByUserId,
                IsElective = obj.IsElective,
                ElectiveGroup = obj.ElectiveGroup
            };
        }

        public async Task<IEnumerable<ProgrammePlanSummary>> GetDistinctPlanSummaries()
        {
            using var _db = _context.CreateDbContext();
            var data = await _db.ProgrammePlans
                .Include(p => p.Programme)
                .Include(p => p.Intake)
                .Include(p => p.Course)
                .ToListAsync();

            var summaries = data
                .GroupBy(p => new { p.ProgrammeId, p.IntakeId })
                .Select(g =>
                {
                    var items = g.ToList();
                    // Effective credit hours: for elective groups, count only once per group (max credit hour)
                    var ungroupedCH = items.Where(x => string.IsNullOrWhiteSpace(x.ElectiveGroup)).Sum(x => x.Course?.CreditHour ?? 0);
                    var groupedCH = items.Where(x => !string.IsNullOrWhiteSpace(x.ElectiveGroup))
                        .GroupBy(x => x.ElectiveGroup)
                        .Sum(g2 => g2.Max(x => x.Course?.CreditHour ?? 0));

                    return new ProgrammePlanSummary
                    {
                        ProgrammeId = g.Key.ProgrammeId,
                        ProgrammeName = items.First().Programme?.Name ?? "-",
                        ProgrammeCode = items.First().Programme?.Code ?? "-",
                        ProgrammeRemark = items.First().Programme?.Remark,
                        IntakeId = g.Key.IntakeId,
                        IntakeName = items.First().Intake?.Name ?? "-",
                        TotalCourses = items.Count,
                        TotalCreditHours = ungroupedCH + groupedCH,
                        TotalSemesters = items.Select(x => x.SemSeq).Distinct().Count()
                    };
                })
                .OrderByDescending(s => s.IntakeId)
                .ThenBy(s => s.ProgrammeName)
                .ToList();

            return summaries;
        }

        public async Task<int> DuplicateToIntake(int sourceProgrammeId, int sourceIntakeId, int targetIntakeId, Guid createdByUserId)
        {
            using var _db = _context.CreateDbContext();

            // Check if target already has plans for this programme
            var existingTarget = await _db.ProgrammePlans
                .AnyAsync(p => p.ProgrammeId == sourceProgrammeId && p.IntakeId == targetIntakeId);
            if (existingTarget)
                return -1; // Indicate target already has plans

            // Get source plans
            var sourcePlans = await _db.ProgrammePlans
                .Where(p => p.ProgrammeId == sourceProgrammeId && p.IntakeId == sourceIntakeId)
                .ToListAsync();

            if (!sourcePlans.Any())
                return 0;

            var newPlans = sourcePlans.Select(sp => new ProgrammePlan
            {
                ProgrammeId = sp.ProgrammeId,
                IntakeId = targetIntakeId,
                SemSeq = sp.SemSeq,
                CourseId = sp.CourseId,
                IsElective = sp.IsElective,
                ElectiveGroup = sp.ElectiveGroup,
                CreatedDate = DateTime.UtcNow.AddHours(8),
                CreatedByUserId = createdByUserId
            }).ToList();

            _db.ProgrammePlans.AddRange(newPlans);
            return await _db.SaveChangesAsync();
        }
    }
}
