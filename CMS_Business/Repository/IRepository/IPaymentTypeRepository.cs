using CMS_Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IPaymentTypeRepository
    {
        Task<PaymentTypeDTO> Create(PaymentTypeDTO objDTO);
        Task<PaymentTypeDTO> Update(PaymentTypeDTO objDTO);
        Task<int> Delete(int id);
        Task<PaymentTypeDTO> Get(int id);
        Task<IEnumerable<PaymentTypeDTO>> GetAll();
        Task<IEnumerable<PaymentTypeDTO>> GetAllActive();
        Task<IEnumerable<PaymentTypeLookup>> GetLookup();
    }
}