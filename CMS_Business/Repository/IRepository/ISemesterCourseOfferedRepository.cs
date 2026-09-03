using CMS_Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface ISemesterCourseOfferedRepository
    {
        Task<SemesterCourseOfferedDTO> Create(SemesterCourseOfferedDTO objDTO);
        Task<int> Delete(int id);
        Task<IEnumerable<SemesterCourseOfferedDTO>> GetByProgrammeSemesterIntake(int programmeId, int semesterId);
        Task<IEnumerable<SemesterCourseOfferedDTO>> GetBySemester(int semesterId);
        Task<int> DeleteByProgrammeSemesterIntakeCourse(int programmeId, int semesterId, int courseId);
        Task SaveOfferedCourses(int programmeId, int semesterId, IEnumerable<SemesterCourseOfferedDTO> offeredCourses);
        Task<IEnumerable<SemesterCourseOfferedDTO>> GetOfferedCoursesWithoutClass(int semesterId);
    }
}
