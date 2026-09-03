using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMS_Models;

namespace CMS_Business.Repository.IRepository
{
    public interface ICrmLeadAddressRepository
    {
        public Task<CrmLeadAddressDTO> Create(CrmLeadAddressDTO objDTO);
        public Task<CrmLeadAddressDTO> Update(CrmLeadAddressDTO objDTO);
        public Task<int> Delete(int id);
        public Task<CrmLeadAddressDTO> Get(int id);
        public Task<IEnumerable<CrmLeadAddressDTO>> GetAll();
    }
}
