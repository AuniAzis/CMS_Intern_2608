using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface ICreditTransferRepository
    {
        public Task<CreditTranferDTO> Create(CreditTranferDTO objDTO);
        public Task<CreditTranferDTO> Update(CreditTranferDTO objDTO);
        public Task<int> Delete(int id);
        public Task<CreditTranferDTO> Get(int id);
        public Task<IEnumerable<CreditTranferDTO>> GetAll();
        public Task<IEnumerable<CreditTranferDTO>> GetAllCreditTranferWithStudentId(int studentid);

    }
}
