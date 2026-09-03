using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_DataAccess.Data;
using CMS_Models;

namespace CMS_Business.Repository
{
    public class ClassRepository : IClassRepository
    {
        private readonly IMapper _mapper;
        private readonly IDbContextFactory<ApplicationDbContext> _context;

        public ClassRepository(IMapper mapper, IDbContextFactory<ApplicationDbContext> context)
        {
            _mapper = mapper;
            _context = context;
        }

        public async Task<ClassDTO> Create(ClassDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            var obj = _mapper.Map<ClassDTO, Class>(objDTO);

            var sem = await _db.Semesters.FindAsync(objDTO.SemesterId);
            var course = await _db.Courses.FindAsync(objDTO.CourseId);
            var prgrm = await _db.Programmes.FindAsync(course.ProgrammeId);
            if (sem != null && course != null) {
                obj.Code = course.Code;
                obj.Name = $"{sem.Name} - {course.Code} - {course.Name} - {prgrm.Code}";
            }
           var addedObj =  _db.Classes.Add(obj);
            await _db.SaveChangesAsync();

           return _mapper.Map<Class, ClassDTO>(addedObj.Entity);
        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            var obj = await _db.Classes.FirstOrDefaultAsync(u => u.Id==id);
            if (obj!=null)
            {
                _db.Classes.Remove(obj);
                return await _db.SaveChangesAsync();
            }
            return 0;
        }

        public async Task<ClassDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            var obj = await _db.Classes.FirstOrDefaultAsync(u => u.Id==id);
            if (obj!=null)
            {
               return _mapper.Map<Class, ClassDTO>(obj);
            }
            return new ClassDTO();
        }

        public async Task<IEnumerable<ClassDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            var data = await _db.Classes.ToListAsync();
            return _mapper.Map<IEnumerable<Class>, IEnumerable<ClassDTO>>(data);
        }

        public async Task<IEnumerable<ClassDTO>> GetAllClass()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            var classData = await _db.Classes
                .Include(cr => cr.Course)
                    .ThenInclude(c => c.Programme)
                .Include(cr => cr.Semester)
                .OrderByDescending(cr => cr.SemesterId)
                .ThenByDescending(cr => cr.Id)
                .ToListAsync();


            var lecturerUsers = await _db.Users
               .Where(u => classData.Select(c => c.LecturerId.ToString()).Contains(u.Id))
               .ToListAsync();

            var result = classData.Select(d => {
                var lecturer = lecturerUsers.FirstOrDefault(u => Guid.Parse(u.Id) == d.LecturerId);
                return new ClassDTO
                {
                    Id = d.Id,
                    Name = d.Name,
                    LecturerId = d.LecturerId,
                    SecondLecturerId = d.SecondLecturerId,
                    SecondMarkerId = d.SecondMarkerId,
                    CoachId = d.CoachId,
                    Code = d.Code,
                    CourseId = d.CourseId,
                    SemesterId = d.SemesterId,
                    ProgrammeId = d.Course.ProgrammeId,
                    ProgrameCode = d.Course.Programme.Code,
                    ProgrameName = d.Course.Programme.Name,
                    SemName = d.Semester.Name,
                    SemResult = d.Semester.ResultDate,
                    ClassName = $"{d.Course.Code} - {d.Course.Name}",
                    DerivedName = lecturer?.Email,
                    Intake = d.Intake // Add Intake field
                };
            }).ToList();


            return result.ToList();
        }

        public async Task<ClassDTO> GetClassDetails(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            var data = await _db.Classes
                .Include(cr => cr.Course)
                .Include(sm => sm.Semester)
                .Include(pr => pr.Course.Programme)
                .OrderByDescending(cr => cr.SemesterId)
                .ThenByDescending(cr => cr.Id)
                .FirstOrDefaultAsync(cl => cl.Id == id);

            if (data == null)
            {
                return null;
            }

            var result = new ClassDTO
            {
                Id = data.Id,
                Name = data.Name,
                LecturerId = data.LecturerId,
                SecondLecturerId = data.SecondLecturerId,
                SecondMarkerId = data.SecondMarkerId,
                CoachId = data.CoachId,
                Code = data.Code,
                CourseId = data.CourseId,
                SemesterId = data.SemesterId,
                SchoolId = data.Course.Programme.SchoolId,
                ProgrameCode = data.Course.Programme.Code,
                ProgrameName = data.Course.Programme.Name,
                SemName = data.Semester.Name,
                SemResult = data.Semester.ResultDate,
                SemStart = data.Semester.StartDate,
                SemEnd = data.Semester.EndDate,
                ClassName = $"{data.Course.Code} - {data.Course.Name}",
            };

            return result;
        }


        public async Task<IEnumerable<ClassDTO>> GetAllClassLecturer(Guid lecturerId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            var data = await _db.Classes.Include(cr => cr.Course).Include(sm => sm.Semester).Include(pr => pr.Course.Programme).Where(c => c.LecturerId == lecturerId || c.SecondMarkerId == lecturerId || c.CoachId == lecturerId || c.SecondLecturerId == lecturerId).OrderByDescending(cr => cr.SemesterId).ThenByDescending(cr => cr.Id).ToListAsync();

            var result = data.Select(d => new ClassDTO
            {
                Id = d.Id,
                Name = d.Name,
                LecturerId = d.LecturerId,
                SecondLecturerId = d.SecondLecturerId,
                SecondMarkerId = d.SecondMarkerId,
                CoachId = d.CoachId,
                Code = d.Code,
                CourseId = d.CourseId,
                SemesterId = d.SemesterId,
                ProgrameCode = d.Course.Programme.Code,
                SemName = d.Semester.Name,
                SemResult = d.Semester.ResultDate,
                ClassName = $"{d.Course.Code} - {d.Course.Name}",
            });

            return result.ToList();
        }
        
        public async Task<IEnumerable<ClassDTO>> GetAllByCourse(int courseId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            var data = await _db.Classes.Where(x => x.CourseId == courseId).OrderByDescending(cr => cr.SemesterId).ThenByDescending(cr => cr.Id).ToListAsync();

            var result = data.Select(d => new ClassDTO
            {
                Id = d.Id,
                Name = d.Name,
                LecturerId = d.LecturerId,
                SecondLecturerId = d.SecondLecturerId,
                SecondMarkerId = d.SecondMarkerId,
                CoachId = d.CoachId,
                Code = d.Code,
                CourseId = d.CourseId,
                SemesterId = d.SemesterId
            });

            return result.ToList();
        }
       
        public async Task<IEnumerable<ClassDTO>> GetAllClassSchool(int schoolId, Guid lecturerId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            var data = await _db.Classes.Include(cr => cr.Course).Include(sm => sm.Semester).Include(pr => pr.Course.Programme).Where(c => c.Course.Programme.SchoolId == schoolId || c.LecturerId == lecturerId || c.SecondMarkerId == lecturerId || c.CoachId == lecturerId || c.SecondLecturerId == lecturerId).OrderByDescending(cr => cr.SemesterId).ThenByDescending(cr => cr.Id).ToListAsync();

            var result = data.Select(d => new ClassDTO
            {
                Id = d.Id,
                Name = d.Name,
                LecturerId = d.LecturerId,
                SecondLecturerId = d.SecondLecturerId,
                SecondMarkerId = d.SecondMarkerId,
                CoachId = d.CoachId,
                Code = d.Code,
                CourseId = d.CourseId,
                SemesterId = d.SemesterId,
                ProgrameCode = d.Course.Programme.Code,
                SemName = d.Semester.Name,
                SemResult = d.Semester.ResultDate,
                ClassName = $"{d.Course.Code} - {d.Course.Name}",
            });
            //return _mapper.Map<IEnumerable<Course>, IEnumerable<CourseDTO>>(data);

            return result.ToList();
        }

        public async Task<IEnumerable<ClassDTO>> GetAllClassByProgrammeOnly(int prgId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            var data = await _db.Classes.Include(cr => cr.Course).Include(sm => sm.Semester).Include(pr => pr.Course.Programme)
                .Where(c => c.Course.ProgrammeId == prgId)
                .OrderByDescending(cr => cr.SemesterId).ThenByDescending(cr => cr.Id).ToListAsync();

            var result = data.Select(d => new ClassDTO
            {
                Id = d.Id,
                Name = d.Name,
                LecturerId = d.LecturerId,
                SecondLecturerId = d.SecondLecturerId,
                SecondMarkerId = d.SecondMarkerId,
                CoachId = d.CoachId,
                Code = d.Code,
                CourseId = d.CourseId,
                SemesterId = d.SemesterId,
                ProgrammeId = d.Course.ProgrammeId,
                ProgrameCode = d.Course.Programme.Code,
                SemName = d.Semester.Name,
                SemResult = d.Semester.ResultDate,
                ClassName = $"{d.Course.Code} - {d.Course.Name}",
            });

            return result.ToList();
        }

        public async Task<IEnumerable<ClassDTO>> GetAllClassProgramme(int prgId, Guid lecturerId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            var data = await _db.Classes.Include(cr => cr.Course).Include(sm => sm.Semester).Include(pr => pr.Course.Programme).Where(c => c.Course.ProgrammeId == prgId || c.LecturerId == lecturerId || c.SecondMarkerId == lecturerId || c.CoachId == lecturerId || c.SecondLecturerId == lecturerId).OrderByDescending(cr => cr.SemesterId).ThenByDescending(cr => cr.Id).ToListAsync();

            var result = data.Select(d => new ClassDTO
            {
                Id = d.Id,
                Name = d.Name,
                LecturerId = d.LecturerId,
                SecondLecturerId = d.SecondLecturerId,
                SecondMarkerId = d.SecondMarkerId,
                CoachId = d.CoachId,
                Code = d.Code,
                CourseId = d.CourseId,
                SemesterId = d.SemesterId,
                ProgrammeId = d.Course.ProgrammeId,
                ProgrameCode = d.Course.Programme.Code,
                SemName = d.Semester.Name,
                SemResult = d.Semester.ResultDate,
                ClassName = $"{d.Course.Code} - {d.Course.Name}",
            });
            //return _mapper.Map<IEnumerable<Course>, IEnumerable<CourseDTO>>(data);

            return result.ToList();
        }

        public async Task<IEnumerable<ClassDTO>> GetAllByCourseSem(int courseId, int semId, int intakeId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            var data = await _db.Classes.Where(x => x.CourseId == courseId && x.SemesterId == semId).ToListAsync();

            var filteredData = data.Where(x => x.Intake.Contains(intakeId.ToString())).ToList();

            return _mapper.Map<IEnumerable<Class>, IEnumerable<ClassDTO>>(filteredData);
        }

        public async Task<IEnumerable<ClassDTO>> GetAllByCourseSem(int courseId, int semId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            var data = await _db.Classes.Where(x => x.CourseId == courseId && x.SemesterId == semId).ToListAsync();
            return _mapper.Map<IEnumerable<Class>, IEnumerable<ClassDTO>>(data);
        }

        public async Task<IEnumerable<ClassLookup>> GetLookup()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            var data = await _db.Classes.OrderBy(o => o.Name).ToListAsync();
            return _mapper.Map<IEnumerable<Class>, IEnumerable<ClassLookup>>(data);
        }

        public async Task<ClassDTO> Update(ClassDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            var objFromDb = await _db.Classes.FirstOrDefaultAsync(u => u.Id==objDTO.Id);
            if (objFromDb!=null)
            {
                objFromDb.Code = objDTO.Code;
                objFromDb.Name=objDTO.Name;
                objFromDb.Description = objDTO.Description;
                objFromDb.IsFavorites = objDTO.IsFavorites;
                objFromDb.IsActive = objDTO.IsActive;
                objFromDb.LecturerId = objDTO.LecturerId;
                objFromDb.SecondLecturerId = objDTO.SecondLecturerId;
                objFromDb.SecondMarkerId = objDTO.SecondMarkerId;
                objFromDb.CoachId = objDTO.CoachId;
                objFromDb.SemesterId = objDTO.SemesterId;
                objFromDb.CourseId = objDTO.CourseId;
                objFromDb.Intake = objDTO.Intake;

                _db.Classes.Update(objFromDb);
                await _db.SaveChangesAsync();
                return _mapper.Map<Class, ClassDTO>(objFromDb);
            }
            return objDTO;

        }

        public async Task<ClassDTO> GetClassWithProgramme(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            var obj = await _db.Classes
                .Include(x => x.Course)
                .ThenInclude(c => c.Programme)
                .Include(x => x.Semester)
                .FirstOrDefaultAsync(cr => cr.Id == id);

            if (obj != null)
            {
                var classDto = new ClassDTO
                {
                    Id = obj.Id,
                    Name = obj.Name,
                    LecturerId = obj.LecturerId,
                    SecondLecturerId = obj.SecondLecturerId,
                    SecondMarkerId = obj.SecondMarkerId,
                    CoachId = obj.CoachId,
                    Code = obj.Code,
                    CourseId = obj.CourseId,
                    SemesterId = obj.SemesterId,
                    ProgrammeId = obj.Course.ProgrammeId,
                    ProgrameCode = obj.Course.Programme.Code,
                    ProgrameName = obj.Course.Programme.Name,
                    SemName = obj.Semester.Name,
                    SemResult = obj.Semester.ResultDate
                };

                return classDto;
            }

            return new ClassDTO();
        }

        public async Task<IEnumerable<ClassDTO>> GetCombineClass(int classId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var targetClass = await _db.Classes
                .FirstOrDefaultAsync(c => c.Id == classId);

                if (targetClass == null)
                    return new List<ClassDTO>();

                var classes = await _db.Classes
                    .Where(c => c.CourseId == targetClass.CourseId && c.SemesterId == targetClass.SemesterId)
                    .ToListAsync();

                return _mapper.Map<List<Class>, List<ClassDTO>>(classes);
            }
        }


        //public Task<IEnumerable<ClassDTO>> GetCombineClass(int ClassId)
        //{
        //    throw new NotImplementedException();
        //}
    }
}
