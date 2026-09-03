using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMS_Models;

namespace CMS_Business.Repository.IRepository
{
    public interface ICourseRepository
    {
        public Task<CourseDTO> Create(CourseDTO objDTO);
        public Task<CourseDTO> Update(CourseDTO objDTO);
        public Task<int> Delete(int id);
        public Task<CourseDTO> Get(int id);
        public Task<IEnumerable<CourseDTO>> GetAll();
        public Task<IEnumerable<CourseLookup>> GetLookup();
        public Task<IEnumerable<CourseLookup>> GetLookupCodeName();
        public Task<IEnumerable<CourseLookup>> GetLookupCodeNameActiveProgramme();
        public Task<IEnumerable<CourseDTO>> GetAllByProgramme(int id);
        public Task<IEnumerable<CourseDTO>> DuplicateToProgramme(int sourceProgrammeId, int targetProgrammeId);
    }
}
