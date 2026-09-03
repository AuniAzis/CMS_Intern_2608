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
    public class StudentStudyPlanRepository : IStudentStudyPlanRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;

        public StudentStudyPlanRepository(IDbContextFactory<ApplicationDbContext> context)
        {
            _context = context;
        }

        public async Task<StudentStudyPlanDTO> Create(StudentStudyPlanDTO objDTO)
        {
            using var _db = _context.CreateDbContext();
            var obj = new StudentStudyPlan
            {
                StudentId = objDTO.StudentId,
                CourseId = objDTO.CourseId,
                SemesterSequence = objDTO.SemesterSequence,
                IsElective = objDTO.IsElective,
                Remarks = objDTO.Remarks,
                CreatedDate = DateTime.UtcNow.AddHours(8),
                CreatedByUserId = objDTO.CreatedByUserId
            };
            var added = _db.StudentStudyPlans.Add(obj);
            await _db.SaveChangesAsync();
            return await Get(added.Entity.Id);
        }

        public async Task<StudentStudyPlanDTO> Update(StudentStudyPlanDTO objDTO)
        {
            using var _db = _context.CreateDbContext();
            var obj = await _db.StudentStudyPlans.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
            if (obj != null)
            {
                obj.CourseId = objDTO.CourseId;
                obj.SemesterSequence = objDTO.SemesterSequence;
                obj.IsElective = objDTO.IsElective;
                obj.Remarks = objDTO.Remarks;
                obj.UpdatedDate = DateTime.UtcNow.AddHours(8);
                obj.UpdatedByUserId = objDTO.UpdatedByUserId;
                _db.StudentStudyPlans.Update(obj);
                await _db.SaveChangesAsync();
                return await Get(obj.Id);
            }
            return objDTO;
        }

        public async Task<int> Delete(int id)
        {
            using var _db = _context.CreateDbContext();
            var obj = await _db.StudentStudyPlans.FirstOrDefaultAsync(u => u.Id == id);
            if (obj != null)
            {
                _db.StudentStudyPlans.Remove(obj);
                return await _db.SaveChangesAsync();
            }
            return 0;
        }

        public async Task<int> DeleteByStudentId(int studentId)
        {
            using var _db = _context.CreateDbContext();
            var plans = await _db.StudentStudyPlans.Where(s => s.StudentId == studentId).ToListAsync();
            if (plans.Any())
            {
                _db.StudentStudyPlans.RemoveRange(plans);
                return await _db.SaveChangesAsync();
            }
            return 0;
        }

        public async Task<StudentStudyPlanDTO> Get(int id)
        {
            using var _db = _context.CreateDbContext();
            var obj = await _db.StudentStudyPlans
                .Include(s => s.Student)
                .Include(s => s.Course)
                .FirstOrDefaultAsync(u => u.Id == id);
            return obj != null ? MapToDTO(obj) : new StudentStudyPlanDTO();
        }

        public async Task<IEnumerable<StudentStudyPlanDTO>> GetByStudentId(int studentId)
        {
            using var _db = _context.CreateDbContext();
            var data = await _db.StudentStudyPlans
                .Include(s => s.Student)
                .Include(s => s.Course)
                .Where(s => s.StudentId == studentId)
                .OrderBy(s => s.SemesterSequence)
                .ThenBy(s => s.Course.Code)
                .ToListAsync();
            return data.Select(MapToDTO);
        }

        public async Task<IEnumerable<StudentStudyPlanDTO>> GetByStudentIdAndSemesterSeq(int studentId, int semesterSequence)
        {
            using var _db = _context.CreateDbContext();
            var data = await _db.StudentStudyPlans
                .Include(s => s.Student)
                .Include(s => s.Course)
                .Where(s => s.StudentId == studentId && s.SemesterSequence == semesterSequence)
                .OrderBy(s => s.Course.Code)
                .ToListAsync();
            return data.Select(MapToDTO);
        }

        /// <summary>
        /// Automatically generates a student's study plan from the ProgrammePlan template.
        /// Removes any existing plan for the student before regenerating.
        /// </summary>
        public async Task<int> GenerateFromProgrammePlan(int studentId, int programmeId, int intakeId, Guid? createdByUserId)
        {
            using var _db = _context.CreateDbContext();

            // Remove existing plans
            var existingPlans = await _db.StudentStudyPlans.Where(s => s.StudentId == studentId).ToListAsync();
            if (existingPlans.Any())
            {
                _db.StudentStudyPlans.RemoveRange(existingPlans);
            }

            // Get the programme plan template
            var programmePlans = await _db.ProgrammePlans
                .Where(p => p.ProgrammeId == programmeId && p.IntakeId == intakeId)
                .OrderBy(p => p.SemSeq)
                .ThenBy(p => p.CourseId)
                .ToListAsync();

            if (!programmePlans.Any())
                return 0;

            // Generate student study plan from template
            var studentPlans = programmePlans.Select(pp => new StudentStudyPlan
            {
                StudentId = studentId,
                CourseId = pp.CourseId,
                SemesterSequence = pp.SemSeq,
                IsElective = pp.IsElective,
                Remarks = "Auto-generated from Programme Plan",
                CreatedDate = DateTime.UtcNow.AddHours(8),
                CreatedByUserId = createdByUserId
            }).ToList();

            _db.StudentStudyPlans.AddRange(studentPlans);
            return await _db.SaveChangesAsync();
        }

        private StudentStudyPlanDTO MapToDTO(StudentStudyPlan obj)
        {
            return new StudentStudyPlanDTO
            {
                Id = obj.Id,
                StudentId = obj.StudentId,
                StudentName = obj.Student?.FormalName,
                StudentNumber = obj.Student?.StudentNumber,
                CourseId = obj.CourseId,
                CourseCode = obj.Course?.Code,
                CourseName = obj.Course?.Name,
                CreditHour = obj.Course?.CreditHour ?? 0,
                SemesterSequence = obj.SemesterSequence,
                IsElective = obj.IsElective,
                Remarks = obj.Remarks,
                CreatedDate = obj.CreatedDate,
                CreatedByUserId = obj.CreatedByUserId,
                UpdatedDate = obj.UpdatedDate,
                UpdatedByUserId = obj.UpdatedByUserId
            };
        }
    }
}
