using CMS_Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IStudentFinanceSuspensionRepository
    {
        Task<IEnumerable<StudentFinanceSuspensionDTO>> GetByStudentId(int studentId);
        Task<StudentFinanceSuspensionDTO> Create(StudentFinanceSuspensionDTO objDTO);
    }
}
