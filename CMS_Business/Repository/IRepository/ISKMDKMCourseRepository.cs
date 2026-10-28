using CMS_Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    // The courses (competency units) of the TVET programmes, set up in the SKM / DKM Course tab like the CMS Course tab.
    // A course of a programme with levels gets the code MC-091-<level>:2016-<unit code>; no two courses share a code.
    public interface ISKMDKMCourseRepository
    {
        public Task<SKMDKMCourseDTO> Create(SKMDKMCourseDTO objDTO);
        public Task<SKMDKMCourseDTO> Update(SKMDKMCourseDTO objDTO);
        public Task<int> Delete(int id);
        public Task<SKMDKMCourseDTO> Get(int id);
        // Every course, by programme, level and unit code.
        public Task<IEnumerable<SKMDKMCourseDTO>> GetAll();
    }
}
