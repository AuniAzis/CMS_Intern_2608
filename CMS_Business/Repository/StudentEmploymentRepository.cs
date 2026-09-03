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
using Microsoft.Data.SqlClient;

namespace CMS_Business.Repository
{
    public class StudentEmploymentRepository : IStudentEmploymentRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;

        public StudentEmploymentRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<StudentEmploymentDTO>> GetAll()
        {
            try
            {
                using var db = _context.CreateDbContext();
                var data = await db.Set<StudentEmployment>().AsNoTracking().ToListAsync();
                return _mapper.Map<IEnumerable<StudentEmployment>, IEnumerable<StudentEmploymentDTO>>(data);
            }
            catch (SqlException ex) when (ex.Message.Contains("Invalid object name", StringComparison.OrdinalIgnoreCase))
            {
                // Migration not applied yet; keep UI functional.
                return Enumerable.Empty<StudentEmploymentDTO>();
            }
        }

        public async Task<StudentEmploymentDTO> GetByStudentId(int studentId)
        {
            try
            {
                using var db = _context.CreateDbContext();
                var entity = await db.Set<StudentEmployment>().AsNoTracking().FirstOrDefaultAsync(x => x.StudentId == studentId);
                return entity == null ? new StudentEmploymentDTO() : _mapper.Map<StudentEmployment, StudentEmploymentDTO>(entity);
            }
            catch (SqlException ex) when (ex.Message.Contains("Invalid object name", StringComparison.OrdinalIgnoreCase))
            {
                return new StudentEmploymentDTO();
            }
        }

        public async Task<StudentEmploymentDTO> Upsert(StudentEmploymentDTO objDTO)
        {
            try
            {
                using var db = _context.CreateDbContext();

                var existing = await db.Set<StudentEmployment>().FirstOrDefaultAsync(x => x.StudentId == objDTO.StudentId);
                if (existing == null)
                {
                    var entity = _mapper.Map<StudentEmploymentDTO, StudentEmployment>(objDTO);
                    entity.UpdatedDate = DateTime.UtcNow.AddHours(8);
                    var added = db.Set<StudentEmployment>().Add(entity);
                    await db.SaveChangesAsync();
                    return _mapper.Map<StudentEmployment, StudentEmploymentDTO>(added.Entity);
                }

                existing.EmploymentStatus = objDTO.EmploymentStatus;
                existing.UpdatedDate = DateTime.UtcNow.AddHours(8);
                db.Set<StudentEmployment>().Update(existing);
                await db.SaveChangesAsync();
                return _mapper.Map<StudentEmployment, StudentEmploymentDTO>(existing);
            }
            catch (SqlException ex) when (ex.Message.Contains("Invalid object name", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("StudentEmployments table does not exist. Apply the EF migration before saving employment data.", ex);
            }
        }

        public async Task<int> Delete(int id)
        {
            try
            {
                using var db = _context.CreateDbContext();
                var entity = await db.Set<StudentEmployment>().FirstOrDefaultAsync(x => x.Id == id);
                if (entity == null) return 0;
                db.Set<StudentEmployment>().Remove(entity);
                return await db.SaveChangesAsync();
            }
            catch (SqlException ex) when (ex.Message.Contains("Invalid object name", StringComparison.OrdinalIgnoreCase))
            {
                return 0;
            }
        }
    }
}
