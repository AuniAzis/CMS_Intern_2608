using CMS_Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IStudentSurveySuspensionRepository
    {
        Task<IEnumerable<StudentSurveySuspensionDTO>> GetByStudentId(int studentId);
        Task<StudentSurveySuspensionDTO> Create(StudentSurveySuspensionDTO objDTO);
    }
}
