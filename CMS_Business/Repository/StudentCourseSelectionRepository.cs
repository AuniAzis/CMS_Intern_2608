using AutoMapper;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_DataAccess.Data;
using CMS_Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CMS_Business.Repository
{
    public class StudentCourseSelectionRepository : IStudentCourseSelectionRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;

        public StudentCourseSelectionRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<StudentCourseSelectionDTO> Create(StudentCourseSelectionDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            var obj = _mapper.Map<StudentCourseSelectionDTO, StudentCourseSelection>(objDTO);
            var addedObj = _db.StudentCourseSelections.Add(obj);
            await _db.SaveChangesAsync();
            return _mapper.Map<StudentCourseSelection, StudentCourseSelectionDTO>(addedObj.Entity);
        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            var obj = await _db.StudentCourseSelections.FirstOrDefaultAsync(u => u.Id == id);
            if (obj != null)
            {
                _db.StudentCourseSelections.Remove(obj);
                return await _db.SaveChangesAsync();
            }
            return 0;
        }

        public async Task<IEnumerable<StudentCourseSelectionDTO>> GetByStudentAndSemester(int studentId, int semesterId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            var items = await _db.StudentCourseSelections
                .Where(x => x.StudentId == studentId && x.SemesterId == semesterId)
                .ToListAsync();
            return _mapper.Map<IEnumerable<StudentCourseSelection>, IEnumerable<StudentCourseSelectionDTO>>(items);
        }

        public async Task<int> DeleteByStudentSemesterCourse(int studentId, int semesterId, int courseId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            var obj = await _db.StudentCourseSelections
                .FirstOrDefaultAsync(x => x.StudentId == studentId && x.SemesterId == semesterId && x.CourseId == courseId);
            if (obj != null)
            {
                _db.StudentCourseSelections.Remove(obj);
                return await _db.SaveChangesAsync();
            }
            return 0;
        }
    }
}
