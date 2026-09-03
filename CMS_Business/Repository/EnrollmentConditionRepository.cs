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
    public class EnrollmentConditionRepository : IEnrollmentConditionRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;

        public EnrollmentConditionRepository(IDbContextFactory<ApplicationDbContext> context)
        {
            _context = context;
        }

        public async Task<IEnumerable<EnrollmentConditionDTO>> GetAllByEnrollmentId(int enrollmentId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.EnrollmentConditions
                    .Include(e => e.ProgrammeCondition)
                    .Where(e => e.EnrollmentId == enrollmentId)
                    .ToListAsync();

                return data.Select(e => new EnrollmentConditionDTO
                {
                    Id = e.Id,
                    EnrollmentId = e.EnrollmentId,
                    ProgrammeConditionId = e.ProgrammeConditionId,
                    ConditionDescription = e.ProgrammeCondition?.Description,
                    CreatedDate = e.CreatedDate,
                    CreatedByUserId = e.CreatedByUserId
                });
            }
        }

        public async Task SaveSelectedConditions(int enrollmentId, int[] programmeConditionIds, Guid? userId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var existing = await _db.EnrollmentConditions
                    .Where(e => e.EnrollmentId == enrollmentId)
                    .ToListAsync();
                _db.EnrollmentConditions.RemoveRange(existing);

                foreach (var conditionId in programmeConditionIds.Distinct())
                {
                    _db.EnrollmentConditions.Add(new EnrollmentCondition
                    {
                        EnrollmentId = enrollmentId,
                        ProgrammeConditionId = conditionId,
                        CreatedByUserId = userId
                    });
                }

                await _db.SaveChangesAsync();
            }
        }
    }
}
