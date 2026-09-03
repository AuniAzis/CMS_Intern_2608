using CMS_Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IStudentCourseSelectionRepository
    {
        Task<StudentCourseSelectionDTO> Create(StudentCourseSelectionDTO objDTO);
        Task<int> Delete(int id);
        Task<IEnumerable<StudentCourseSelectionDTO>> GetByStudentAndSemester(int studentId, int semesterId);
        Task<int> DeleteByStudentSemesterCourse(int studentId, int semesterId, int courseId);
    }
}
