using System.Collections.Generic;
using System.Threading.Tasks;
using CMS_Models;

namespace CMS_Business.Repository.IRepository
{
    public interface IStudentAcademicRepository
    {
        Task<IEnumerable<StudentAcademicDTO>> GetByStudentId(int studentId);
        Task<StudentAcademicDTO> Get(int id);
        Task<StudentAcademicDTO> Create(StudentAcademicDTO dto);
        Task<StudentAcademicDTO> Update(StudentAcademicDTO dto);
        Task<int> Delete(int id);
    }
}