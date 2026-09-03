using AutoMapper;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_DataAccess.Data;
using CMS_Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository
{
    public class ClassCourseRepository : IClassCourseRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public ClassCourseRepository(ApplicationDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<ClassCourseDTO> Create(ClassCourseDTO objDTO)
        {
            var obj = _mapper.Map<ClassCourseDTO, ClassCourse>(objDTO);

            var addedObj = _db.ClassCourses.Add(obj);
            await _db.SaveChangesAsync();

            return _mapper.Map<ClassCourse, ClassCourseDTO>(addedObj.Entity);
        }

        public async Task<ClassCourseDTO> Get(int id)
        {
            var obj = await _db.ClassCourses.FirstOrDefaultAsync(u => u.Id == id);
            if (obj != null)
            {
                return _mapper.Map<ClassCourse, ClassCourseDTO>(obj);
            }
            return new ClassCourseDTO();
        }

        public async Task<IEnumerable<ClassCourseDTO>> GetAll()
        {
            var data = await _db.ClassCourses.Include(cc => cc.Class).Include(cr => cr.Course).ToListAsync();

            var result = data.Select(d => new ClassCourseDTO
            {
                Id = d.Id,
                //Name = d.Name,
                //LecturerId = d.Class.LecturerId,
                //Code = d.Code,
                CourseId = d.CourseId,
                SemesterId = d.Class.SemesterId,
                ProgrammeId = d.ProgrammeId,
                //ProgrameCode = d.Course.Programme.Code,
                //SemName = d.Semester.Name,
                //SemResult = d.Semester.ResultDate,
                ClassName = $"{d.Course.Code} - {d.Course.Name}",
            });
            return result.ToList();


            //return _mapper.Map<IEnumerable<ClassCourse>, IEnumerable<ClassCourseDTO>>(data);
        }
    }
}
