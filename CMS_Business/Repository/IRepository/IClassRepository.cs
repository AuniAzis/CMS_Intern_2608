using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMS_Models;

namespace CMS_Business.Repository.IRepository
{
    public interface IClassRepository
    {
        public Task<ClassDTO> Create(ClassDTO objDTO);
        public Task<ClassDTO> Update(ClassDTO objDTO);
        public Task<int> Delete(int id);
        public Task<ClassDTO> Get(int id);
        public Task<IEnumerable<ClassDTO>> GetAllByCourseSem(int courseId, int semId, int intakeId);
        public Task<IEnumerable<ClassDTO>> GetAllByCourseSem(int courseId, int semId);
        //public Task<IEnumerable<ClassDTO>> GetAllByCourseSem(int courseId, int semId);
        public Task<IEnumerable<ClassDTO>> GetAll();
        public Task<IEnumerable<ClassDTO>> GetAllClass();
        public Task<IEnumerable<ClassDTO>> GetAllClassLecturer(Guid lecturerId);
        public Task<IEnumerable<ClassDTO>> GetAllClassSchool(int schoolId, Guid lecturerId);
        public Task<IEnumerable<ClassLookup>> GetLookup();
        public Task<ClassDTO> GetClassDetails(int id);
        public Task<IEnumerable<ClassDTO>> GetAllClassProgramme(int prgId, Guid lecturerId);
        public Task<IEnumerable<ClassDTO>> GetAllClassByProgrammeOnly(int prgId);
        public Task<IEnumerable<ClassDTO>> GetAllByCourse(int courseId);
        public Task<ClassDTO> GetClassWithProgramme(int id);
        public Task<IEnumerable<ClassDTO>> GetCombineClass(int ClassId);

    }
}
