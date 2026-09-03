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
    public class EnrollmentCustomFieldValueRepository : IEnrollmentCustomFieldValueRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;

        public EnrollmentCustomFieldValueRepository(IDbContextFactory<ApplicationDbContext> context)
        {
            _context = context;
        }

        public async Task<IEnumerable<EnrollmentCustomFieldValueDTO>> GetByEnrollmentId(int enrollmentId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.EnrollmentCustomFieldValues
                    .Include(v => v.ProgrammeCustomField)
                    .Where(v => v.EnrollmentId == enrollmentId)
                    .ToListAsync();

                return data
                    .OrderBy(v => v.ProgrammeCustomField?.DisplayOrder ?? 0)
                    .Select(v => new EnrollmentCustomFieldValueDTO
                    {
                        Id = v.Id,
                        EnrollmentId = v.EnrollmentId,
                        ProgrammeCustomFieldId = v.ProgrammeCustomFieldId,
                        Value = v.Value,
                        FieldName = v.ProgrammeCustomField?.FieldName,
                        FieldType = v.ProgrammeCustomField?.FieldType
                    });
            }
        }

        public async Task<IEnumerable<EnrollmentCustomFieldValueDTO>> GetByEnrollmentIds(IEnumerable<int> enrollmentIds)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var idList = enrollmentIds.ToList();
                var data = await _db.EnrollmentCustomFieldValues
                    .Include(v => v.ProgrammeCustomField)
                    .Where(v => idList.Contains(v.EnrollmentId))
                    .ToListAsync();

                return data.Select(v => new EnrollmentCustomFieldValueDTO
                {
                    Id = v.Id,
                    EnrollmentId = v.EnrollmentId,
                    ProgrammeCustomFieldId = v.ProgrammeCustomFieldId,
                    Value = v.Value,
                    FieldName = v.ProgrammeCustomField?.FieldName,
                    FieldType = v.ProgrammeCustomField?.FieldType
                });
            }
        }

        public async Task SaveValues(int enrollmentId, Dictionary<int, string?> fieldIdToValue, Guid? userId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var existing = await _db.EnrollmentCustomFieldValues
                    .Where(v => v.EnrollmentId == enrollmentId)
                    .ToListAsync();
                _db.EnrollmentCustomFieldValues.RemoveRange(existing);

                foreach (var kvp in fieldIdToValue)
                {
                    if (string.IsNullOrWhiteSpace(kvp.Value)) continue;

                    _db.EnrollmentCustomFieldValues.Add(new EnrollmentCustomFieldValue
                    {
                        EnrollmentId = enrollmentId,
                        ProgrammeCustomFieldId = kvp.Key,
                        Value = kvp.Value,
                        UpdatedByUserId = userId,
                        UpdatedDate = DateTime.UtcNow.AddHours(8)
                    });
                }

                await _db.SaveChangesAsync();
            }
        }
    }
}
