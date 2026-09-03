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
    public class StudentFinanceSuspensionRepository : IStudentFinanceSuspensionRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;

        public StudentFinanceSuspensionRepository(IDbContextFactory<ApplicationDbContext> context)
        {
            _context = context;
        }

        public async Task<IEnumerable<StudentFinanceSuspensionDTO>> GetByStudentId(int studentId)
        {
            using var _db = _context.CreateDbContext();
            var data = await _db.StudentFinanceSuspensions
                .Include(s => s.Student)
                .Include(s => s.Semester)
                .Where(s => s.StudentId == studentId)
                .OrderByDescending(s => s.ActionDate)
                .ToListAsync();
            return data.Select(MapToDTO);
        }

        public async Task<StudentFinanceSuspensionDTO> Create(StudentFinanceSuspensionDTO objDTO)
        {
            using var _db = _context.CreateDbContext();
            var obj = new StudentFinanceSuspension
            {
                StudentId = objDTO.StudentId,
                SemesterId = objDTO.SemesterId,
                Action = objDTO.Action,
                IsSystemDisabled = objDTO.IsSystemDisabled,
                IsMoodleSuspended = objDTO.IsMoodleSuspended,
                MoodleActionSuccess = objDTO.MoodleActionSuccess,
                Remarks = objDTO.Remarks,
                ActionDate = DateTime.UtcNow.AddHours(8),
                ActionByUserId = objDTO.ActionByUserId
            };
            _db.StudentFinanceSuspensions.Add(obj);
            await _db.SaveChangesAsync();
            return MapToDTO(obj);
        }

        private StudentFinanceSuspensionDTO MapToDTO(StudentFinanceSuspension obj)
        {
            return new StudentFinanceSuspensionDTO
            {
                Id = obj.Id,
                StudentId = obj.StudentId,
                StudentName = obj.Student?.FormalName,
                StudentNumber = obj.Student?.StudentNumber,
                SemesterId = obj.SemesterId,
                SemesterName = obj.Semester?.Name,
                Action = obj.Action,
                IsSystemDisabled = obj.IsSystemDisabled,
                IsMoodleSuspended = obj.IsMoodleSuspended,
                MoodleActionSuccess = obj.MoodleActionSuccess,
                Remarks = obj.Remarks,
                ActionDate = obj.ActionDate,
                ActionByUserId = obj.ActionByUserId
            };
        }
    }
}
