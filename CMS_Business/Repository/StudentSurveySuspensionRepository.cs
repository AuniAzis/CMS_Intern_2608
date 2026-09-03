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
    public class StudentSurveySuspensionRepository : IStudentSurveySuspensionRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;

        public StudentSurveySuspensionRepository(IDbContextFactory<ApplicationDbContext> context)
        {
            _context = context;
        }

        public async Task<IEnumerable<StudentSurveySuspensionDTO>> GetByStudentId(int studentId)
        {
            using var _db = _context.CreateDbContext();
            var data = await _db.StudentSurveySuspensions
                .Include(s => s.Student)
                .Include(s => s.SSISurvey)
                .Where(s => s.StudentId == studentId)
                .OrderByDescending(s => s.ActionDate)
                .ToListAsync();
            return data.Select(MapToDTO);
        }

        public async Task<StudentSurveySuspensionDTO> Create(StudentSurveySuspensionDTO objDTO)
        {
            using var _db = _context.CreateDbContext();
            var obj = new StudentSurveySuspension
            {
                StudentId = objDTO.StudentId,
                SSISurveyId = objDTO.SSISurveyId,
                Action = objDTO.Action,
                MoodleActionSuccess = objDTO.MoodleActionSuccess,
                Remarks = objDTO.Remarks,
                ActionDate = DateTime.UtcNow.AddHours(8),
                ActionByUserId = objDTO.ActionByUserId
            };
            _db.StudentSurveySuspensions.Add(obj);
            await _db.SaveChangesAsync();
            return MapToDTO(obj);
        }

        private StudentSurveySuspensionDTO MapToDTO(StudentSurveySuspension obj)
        {
            return new StudentSurveySuspensionDTO
            {
                Id = obj.Id,
                StudentId = obj.StudentId,
                StudentName = obj.Student?.FormalName,
                StudentNumber = obj.Student?.StudentNumber,
                SSISurveyId = obj.SSISurveyId,
                SSISurveyTitle = obj.SSISurvey?.Title,
                Action = obj.Action,
                MoodleActionSuccess = obj.MoodleActionSuccess,
                Remarks = obj.Remarks,
                ActionDate = obj.ActionDate,
                ActionByUserId = obj.ActionByUserId
            };
        }
    }
}
