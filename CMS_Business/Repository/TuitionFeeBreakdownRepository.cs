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
    public class TuitionFeeBreakdownRepository : ITuitionFeeBreakdownRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;

        public TuitionFeeBreakdownRepository(IDbContextFactory<ApplicationDbContext> context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TuitionFeeBreakdownDTO>> GetByTuitionFeeId(int tuitionFeeId)
        {
            using var _db = _context.CreateDbContext();
            var data = await _db.TuitionFeeBreakdowns
                .Include(b => b.Intake)
                .Where(b => b.TuitionFeeId == tuitionFeeId)
                .OrderBy(b => b.IntakeId)
                .ThenBy(b => b.SemesterNumber)
                .ToListAsync();
            return data.Select(MapToDTO);
        }

        public async Task<IEnumerable<TuitionFeeBreakdownDTO>> GetByTuitionFeeIdAndIntakeId(int tuitionFeeId, int intakeId)
        {
            using var _db = _context.CreateDbContext();
            var data = await _db.TuitionFeeBreakdowns
                .Include(b => b.Intake)
                .Where(b => b.TuitionFeeId == tuitionFeeId && b.IntakeId == intakeId)
                .OrderBy(b => b.SemesterNumber)
                .ToListAsync();
            return data.Select(MapToDTO);
        }

        public async Task<IEnumerable<int>> GetIntakeIdsByTuitionFeeId(int tuitionFeeId)
        {
            using var _db = _context.CreateDbContext();
            return await _db.TuitionFeeBreakdowns
                .Where(b => b.TuitionFeeId == tuitionFeeId)
                .Select(b => b.IntakeId)
                .Distinct()
                .ToListAsync();
        }

        public async Task SaveBreakdowns(int tuitionFeeId, int intakeId, List<TuitionFeeBreakdownDTO> breakdowns, Guid? userId)
        {
            using var _db = _context.CreateDbContext();

            // Remove existing breakdowns for this tuition fee + intake
            var existing = await _db.TuitionFeeBreakdowns
                .Where(b => b.TuitionFeeId == tuitionFeeId && b.IntakeId == intakeId)
                .ToListAsync();
            _db.TuitionFeeBreakdowns.RemoveRange(existing);

            // Add new breakdowns
            foreach (var dto in breakdowns.Where(b => b.SemesterTuitionFee > 0 || b.SemesterMiscFee > 0))
            {
                _db.TuitionFeeBreakdowns.Add(new TuitionFeeBreakdown
                {
                    TuitionFeeId = tuitionFeeId,
                    IntakeId = intakeId,
                    SemesterNumber = dto.SemesterNumber,
                    SemesterTuitionFee = dto.SemesterTuitionFee,
                    SemesterMiscFee = dto.SemesterMiscFee,
                    CreatedDate = DateTime.UtcNow.AddHours(8),
                    CreatedByUserId = userId
                });
            }

            await _db.SaveChangesAsync();
        }

        private TuitionFeeBreakdownDTO MapToDTO(TuitionFeeBreakdown obj)
        {
            return new TuitionFeeBreakdownDTO
            {
                Id = obj.Id,
                TuitionFeeId = obj.TuitionFeeId,
                IntakeId = obj.IntakeId,
                IntakeName = obj.Intake?.Name,
                SemesterNumber = obj.SemesterNumber,
                SemesterTuitionFee = obj.SemesterTuitionFee,
                SemesterMiscFee = obj.SemesterMiscFee,
                CreatedDate = obj.CreatedDate,
                CreatedByUserId = obj.CreatedByUserId,
                UpdatedDate = obj.UpdatedDate,
                UpdatedByUserId = obj.UpdatedByUserId
            };
        }
    }
}
