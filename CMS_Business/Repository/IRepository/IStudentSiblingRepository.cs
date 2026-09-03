using System.Collections.Generic;
using System.Threading.Tasks;
using CMS_Models;

namespace CMS_Business.Repository.IRepository
{
    public interface IStudentSiblingRepository
    {
        Task<StudentSiblingDTO> Create(StudentSiblingDTO objDTO);
        Task<StudentSiblingDTO> Update(StudentSiblingDTO objDTO);
        Task<int> Delete(int id);
        Task<StudentSiblingDTO> Get(int id);
        Task<IEnumerable<StudentSiblingDTO>> GetAll();
        Task<IEnumerable<StudentSiblingDTO>> GetAllByStudentId(int studentId);
    }
}
