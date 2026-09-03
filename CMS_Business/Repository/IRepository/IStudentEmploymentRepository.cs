using CMS_Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IStudentEmploymentRepository
    {
        Task<StudentEmploymentDTO> Upsert(StudentEmploymentDTO objDTO);
        Task<StudentEmploymentDTO> GetByStudentId(int studentId);
        Task<IEnumerable<StudentEmploymentDTO>> GetAll();
        Task<int> Delete(int id);
    }
}
