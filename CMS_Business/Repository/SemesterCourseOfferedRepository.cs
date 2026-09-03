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

namespace CMS_Business.Repository
{
    public class SemesterCourseOfferedRepository : ISemesterCourseOfferedRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;

        public SemesterCourseOfferedRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<SemesterCourseOfferedDTO> Create(SemesterCourseOfferedDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            var obj = _mapper.Map<SemesterCourseOfferedDTO, SemesterCourseOffered>(objDTO);
            var addedObj = _db.SemesterCourseOffereds.Add(obj);
            await _db.SaveChangesAsync();
            return _mapper.Map<SemesterCourseOffered, SemesterCourseOfferedDTO>(addedObj.Entity);
        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            var obj = await _db.SemesterCourseOffereds.FirstOrDefaultAsync(u => u.Id == id);
            if (obj != null)
            {
                _db.SemesterCourseOffereds.Remove(obj);
                return await _db.SaveChangesAsync();
            }
            return 0;
        }

        public async Task<IEnumerable<SemesterCourseOfferedDTO>> GetByProgrammeSemesterIntake(int programmeId, int semesterId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            var items = await _db.SemesterCourseOffereds
                .Where(x => x.ProgrammeId == programmeId && x.SemesterId == semesterId)
                .ToListAsync();
            return _mapper.Map<IEnumerable<SemesterCourseOffered>, IEnumerable<SemesterCourseOfferedDTO>>(items);
        }

        public async Task<IEnumerable<SemesterCourseOfferedDTO>> GetBySemester(int semesterId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            var items = await _db.SemesterCourseOffereds
                .Where(x => x.SemesterId == semesterId)
                .ToListAsync();
            return _mapper.Map<IEnumerable<SemesterCourseOffered>, IEnumerable<SemesterCourseOfferedDTO>>(items);
        }

        public async Task<int> DeleteByProgrammeSemesterIntakeCourse(int programmeId, int semesterId, int courseId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            var obj = await _db.SemesterCourseOffereds
                .FirstOrDefaultAsync(x => x.ProgrammeId == programmeId && x.SemesterId == semesterId && x.CourseId == courseId);
            if (obj != null)
            {
                _db.SemesterCourseOffereds.Remove(obj);
                return await _db.SaveChangesAsync();
            }
            return 0;
        }

        public async Task SaveOfferedCourses(int programmeId, int semesterId, IEnumerable<SemesterCourseOfferedDTO> offeredCourses)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();

            // Remove all existing records for this programme + semester
            var existing = await _db.SemesterCourseOffereds
                .Where(x => x.ProgrammeId == programmeId && x.SemesterId == semesterId)
                .ToListAsync();
            _db.SemesterCourseOffereds.RemoveRange(existing);

            // Insert new offered courses
            foreach (var dto in offeredCourses)
            {
                var entity = _mapper.Map<SemesterCourseOfferedDTO, SemesterCourseOffered>(dto);
                _db.SemesterCourseOffereds.Add(entity);
            }

            await _db.SaveChangesAsync();
        }

        public async Task<IEnumerable<SemesterCourseOfferedDTO>> GetOfferedCoursesWithoutClass(int semesterId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();

            // Get all CourseIds that already have a Class for this semester
            var classCourseSemKeys = await _db.Classes
                .Where(c => c.SemesterId == semesterId)
                .Select(c => c.CourseId)
                .Distinct()
                .ToListAsync();

            var classCourseSemSet = new HashSet<int>(classCourseSemKeys);

            var offeredItems = await _db.SemesterCourseOffereds
                .Include(o => o.Course)
                .Include(o => o.Programme)
                .Include(o => o.Semester)
                .Where(x => x.SemesterId == semesterId)
                .ToListAsync();

            var withoutClass = offeredItems
                .Where(o => !classCourseSemSet.Contains(o.CourseId))
                .Select(o => new SemesterCourseOfferedDTO
                {
                    Id = o.Id,
                    ProgrammeId = o.ProgrammeId,
                    ProgrammeName = o.Programme?.Name,
                    SemesterId = o.SemesterId,
                    SemesterName = o.Semester?.Name,
                    CourseId = o.CourseId,
                    CourseCode = o.Course?.Code,
                    CourseName = o.Course?.Name,
                    CreditHour = o.Course?.CreditHour ?? 0,
                    CreatedDate = o.CreatedDate,
                    CreatedByUserId = o.CreatedByUserId,
                    LecturerId = o.LecturerId,
                    SecondLecturerId = o.SecondLecturerId,
                    NumStudents = o.NumStudents,
                    LectureSessions = o.LectureSessions,
                    TutorialSessions = o.TutorialSessions,
                    PracticalSessions = o.PracticalSessions,
                    Remark = o.Remark,
                    IntakeIds = o.IntakeIds
                })
                .ToList();

            return withoutClass;
        }
    }
}
