using CMS_Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IStudentFinanceRecordRepository
    {
        Task<StudentFinanceRecordDTO> GetByStudentId(int studentId);
        Task<IEnumerable<StudentFinanceRecordDTO>> GetAllByStudentId(int studentId);
        Task<StudentFinanceRecordDTO> Create(StudentFinanceRecordDTO objDTO);
        Task<StudentFinanceRecordDTO> Update(StudentFinanceRecordDTO objDTO);
        Task<int> Delete(int id);
        Task<StudentFinanceRecordDTO> CreateOrUpdate(StudentFinanceRecordDTO objDTO);
        Task<decimal> RecalculateTotalPayable(int studentId);
    }
}
