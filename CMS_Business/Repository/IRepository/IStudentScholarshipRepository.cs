using System.Collections.Generic;
using System.Threading.Tasks;
using CMS_Models;

namespace CMS_Business.Repository.IRepository
{
    public interface IStudentScholarshipRepository
    {
        Task<StudentScholarshipDTO> Create(StudentScholarshipDTO objDTO);
        Task<StudentScholarshipDTO> Update(StudentScholarshipDTO objDTO);
        Task<int> Delete(int id);
        Task<StudentScholarshipDTO> Get(int id);
        Task<IEnumerable<StudentScholarshipDTO>> GetAll();
        Task<IEnumerable<StudentScholarshipDTO>> GetByStudentId(int studentId);
        Task<IEnumerable<StudentScholarshipDTO>> GetActiveByStudentId(int studentId);
        Task<IEnumerable<StudentFinanceSummaryDTO>> GetStudentFinanceSummary();
        Task<StudentFinanceSummaryDTO> GetStudentFinanceSummaryById(int studentId);
    }
}
