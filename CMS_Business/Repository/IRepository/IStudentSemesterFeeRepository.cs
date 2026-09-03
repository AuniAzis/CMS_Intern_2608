using CMS_Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IStudentSemesterFeeRepository
    {
        Task<StudentSemesterFeeDTO> Create(StudentSemesterFeeDTO objDTO);
        Task<StudentSemesterFeeDTO> Update(StudentSemesterFeeDTO objDTO);
        Task<int> Delete(int id);
        Task<StudentSemesterFeeDTO> Get(int id);
        Task<IEnumerable<StudentSemesterFeeDTO>> GetAll();
        Task<IEnumerable<StudentSemesterFeeDTO>> GetByStudentId(int studentId);
        Task<StudentSemesterFeeDTO> GetByStudentAndSemester(int studentId, int semesterId);
    }
}
