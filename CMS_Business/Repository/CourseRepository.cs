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
    public class CourseRepository : ICourseRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public CourseRepository(ApplicationDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<CourseDTO> Create(CourseDTO objDTO)
        {
            var obj = _mapper.Map<CourseDTO, Course>(objDTO);
            var addedObj = _db.Courses.Add(obj);
            await _db.SaveChangesAsync();

            return _mapper.Map<Course, CourseDTO>(addedObj.Entity);
        }

        public async Task<int> Delete(int id)
        {
            var obj = await _db.Courses.FirstOrDefaultAsync(u => u.Id==id);
            if (obj!=null)
            {
                _db.Courses.Remove(obj);
                return await _db.SaveChangesAsync();
            }
            return 0;
        }

        public async Task<CourseDTO> Get(int id)
        {
            var obj = await _db.Courses.FirstOrDefaultAsync(u => u.Id==id);
            if (obj!=null)
            {
               return _mapper.Map<Course, CourseDTO>(obj);
            }
            return new CourseDTO();
        }

        public async Task<IEnumerable<CourseDTO>> GetAll()
        {
            var data = await _db.Courses.Include(pr => pr.Programme).Where(c => c.Programme.IsActive).OrderBy(c => c.Id).ToListAsync();
            
            var result = data.Select(d => new CourseDTO
            {
                Id = d.Id,
                Name = d.Name,
                LecturerId = d.LecturerId,
                Code = d.Code,
                CreditHour = d.CreditHour,
                ProgrammeId = d.ProgrammeId
            });
            //return _mapper.Map<IEnumerable<Course>, IEnumerable<CourseDTO>>(data);

           
            return result.ToList();
        }

        public async Task<IEnumerable<CourseDTO>> GetAllByProgramme(int id)
        {
            var data = await _db.Courses.Where(x=> x.ProgrammeId == id).ToListAsync();
            return _mapper.Map<IEnumerable<Course>, IEnumerable<CourseDTO>>(data);
        }

        public async Task<IEnumerable<CourseLookup>> GetLookup()
        {
            var data = await _db.Courses.OrderBy(o => o.Name).ToListAsync();
            return _mapper.Map<IEnumerable<Course>, IEnumerable<CourseLookup>>(data);            
        }
        
        public async Task<IEnumerable<CourseLookup>> GetLookupCodeName()
        {
            var data = await _db.Courses.Include(p => p.Programme).OrderBy(o => o.Name).ToListAsync();
            var result = data.Select(d => new CourseLookup
            {
                CourseId = d.Id,
                Name = d.Name,
                CodeName = $"{d.Code} - {d.Name} - {d.Programme.Code}",
                ProgrammeId = d.ProgrammeId
            });
            return result.ToList();
        }
        
        public async Task<IEnumerable<CourseLookup>> GetLookupCodeNameActiveProgramme()
        {
            var data = await _db.Courses.Include(p => p.Programme).Where(p=>p.Programme.IsActive == true).OrderBy(o => o.Name).ToListAsync();
            var result = data.Select(d => new CourseLookup
            {
                CourseId = d.Id,
                Name = d.Name,
                CodeName = $"{d.Code} - {d.Name} - {d.Programme.Code}",
                ProgrammeId = d.ProgrammeId
            });
            return result.ToList();
        }

        public async Task<IEnumerable<CourseDTO>> DuplicateToProgramme(int sourceProgrammeId, int targetProgrammeId)
        {
            var sourceCourses = await _db.Courses.Where(c => c.ProgrammeId == sourceProgrammeId).ToListAsync();
            if (!sourceCourses.Any())
            {
                return new List<CourseDTO>();
            }

            var existingCodesInTarget = await _db.Courses
                .Where(c => c.ProgrammeId == targetProgrammeId)
                .Select(c => c.Code)
                .ToListAsync();
            var existingCodeSet = new HashSet<string>(existingCodesInTarget, StringComparer.OrdinalIgnoreCase);

            var coursesToDuplicate = sourceCourses.Where(c => !existingCodeSet.Contains(c.Code)).ToList();
            if (!coursesToDuplicate.Any())
            {
                return new List<CourseDTO>();
            }

            var oldToNewCourse = new Dictionary<int, Course>();
            var newCourses = new List<Course>();
            foreach (var source in coursesToDuplicate)
            {
                var newCourse = new Course
                {
                    Code = source.Code,
                    Name = source.Name,
                    Description = source.Description,
                    IsFavorites = source.IsFavorites,
                    ImageUrl = source.ImageUrl,
                    CreditHour = source.CreditHour,
                    IsActive = source.IsActive,
                    LecturerId = source.LecturerId,
                    SecondMarkerId = source.SecondMarkerId,
                    CoachId = source.CoachId,
                    ProgrammeId = targetProgrammeId
                };
                _db.Courses.Add(newCourse);
                newCourses.Add(newCourse);
                oldToNewCourse[source.Id] = newCourse;
            }
            await _db.SaveChangesAsync();

            // Remap prerequisite references that point to another course duplicated in this same batch
            foreach (var source in coursesToDuplicate)
            {
                if (source.PrerequisiteCourseId.HasValue &&
                    oldToNewCourse.TryGetValue(source.PrerequisiteCourseId.Value, out var newPrerequisite))
                {
                    oldToNewCourse[source.Id].PrerequisiteCourseId = newPrerequisite.Id;
                }
            }
            await _db.SaveChangesAsync();

            return _mapper.Map<IEnumerable<Course>, IEnumerable<CourseDTO>>(newCourses);
        }

        public async Task<CourseDTO> Update(CourseDTO objDTO)
        {
            var objFromDb = await _db.Courses.FirstOrDefaultAsync(u => u.Id==objDTO.Id);
            if (objFromDb!=null)
            {
                objFromDb.Code = objDTO.Code;
                objFromDb.Name=objDTO.Name;
                objFromDb.Description = objDTO.Description;
                objFromDb.IsFavorites = objDTO.IsFavorites;
                objFromDb.ImageUrl = objDTO.ImageUrl;
                objFromDb.IsActive = objDTO.IsActive;
                objFromDb.LecturerId = objDTO.LecturerId;
                objFromDb.SecondMarkerId = objDTO.SecondMarkerId;
                objFromDb.CoachId = objDTO.CoachId;
                objFromDb.CreditHour = objDTO.CreditHour;
                objFromDb.PrerequisiteCourseId = objDTO.PrerequisiteCourseId;
        
                _db.Courses.Update(objFromDb);
                await _db.SaveChangesAsync();
                return _mapper.Map<Course, CourseDTO>(objFromDb);
            }
            return objDTO;

        }
    }
}
