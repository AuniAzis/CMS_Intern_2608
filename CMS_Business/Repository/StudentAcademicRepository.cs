using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_DataAccess.Data;
using CMS_Models;
using Microsoft.EntityFrameworkCore;

namespace CMS_Business.Repository
{
    public class StudentAcademicRepository : IStudentAcademicRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;

        public StudentAcademicRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<StudentAcademicDTO>> GetByStudentId(int studentId)
        {
            using var db = _context.CreateDbContext();
            var data = await db.StudentAcademics.Where(x => x.StudentId == studentId).OrderBy(x => x.ExamTypeId).ThenBy(x => x.SecondarySubjectId).ToListAsync();
            return _mapper.Map<IEnumerable<StudentAcademic>, IEnumerable<StudentAcademicDTO>>(data);
        }

        public async Task<StudentAcademicDTO> Get(int id)
        {
            using var db = _context.CreateDbContext();
            var obj = await db.StudentAcademics.FirstOrDefaultAsync(x => x.Id == id);
            return obj == null ? new StudentAcademicDTO() : _mapper.Map<StudentAcademic, StudentAcademicDTO>(obj);
        }

        public async Task<StudentAcademicDTO> Create(StudentAcademicDTO dto)
        {
            using var db = _context.CreateDbContext();
            var entity = _mapper.Map<StudentAcademicDTO, StudentAcademic>(dto);
            db.StudentAcademics.Add(entity);
            await db.SaveChangesAsync();
            return _mapper.Map<StudentAcademic, StudentAcademicDTO>(entity);
        }

        public async Task<StudentAcademicDTO> Update(StudentAcademicDTO dto)
        {
            using var db = _context.CreateDbContext();
            var entity = await db.StudentAcademics.FirstOrDefaultAsync(x => x.Id == dto.Id);
            if (entity == null) return dto;
            entity.SecondarySubjectId = dto.SecondarySubjectId;
            entity.Grade = dto.Grade;
            entity.ExamTypeId = dto.ExamTypeId;
            entity.ExamYear = dto.ExamYear;
            entity.UpdatedDate = DateTime.UtcNow.AddHours(8);
            db.StudentAcademics.Update(entity);
            await db.SaveChangesAsync();
            return _mapper.Map<StudentAcademic, StudentAcademicDTO>(entity);
        }

        public async Task<int> Delete(int id)
        {
            using var db = _context.CreateDbContext();
            var entity = await db.StudentAcademics.FirstOrDefaultAsync(x => x.Id == id);
            if (entity == null) return 0;
            db.StudentAcademics.Remove(entity);
            return await db.SaveChangesAsync();
        }
    }
}