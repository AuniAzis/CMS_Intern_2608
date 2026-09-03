using CMS_Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IPaymentTransactionRepository
    {
        Task<IEnumerable<PaymentTransactionDTO>> GetAll();
        Task<PaymentTransactionDTO> Get(int id);
        Task<IEnumerable<PaymentTransactionDTO>> GetByStudentId(int studentId);
        Task<PaymentTransactionDTO> Create(PaymentTransactionDTO objDTO);
        Task<PaymentTransactionDTO> Update(PaymentTransactionDTO objDTO);
        Task<int> Delete(int id);
    }
}
