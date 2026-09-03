using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface ISLDNCompanyRepository
    {
        public Task<SLDNCompanyDTO> Create(SLDNCompanyDTO objDTO);
        public Task<SLDNCompanyDTO> Update(SLDNCompanyDTO objDTO);
        public Task<int> Delete(int id);
        public Task<SLDNCompanyDTO> Get(int id);
        public Task<IEnumerable<SLDNCompanyDTO>> GetAll();
        public Task<IEnumerable<SLDNCompanyLookup>> GetLookUpCompanySLDN();
        public Task<SLDNCompanyDTO> GetIdByName(string name);


    }
}
