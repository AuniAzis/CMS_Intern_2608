using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface ITVETCompanyRepository
    {
        public Task<TVETCompanyDTO> Create(TVETCompanyDTO objDTO);
        public Task<TVETCompanyDTO> Update(TVETCompanyDTO objDTO);
        public Task<int> Delete(int id);
        public Task<TVETCompanyDTO> Get(int id);
        public Task<IEnumerable<TVETCompanyDTO>> GetAll();
        public Task<IEnumerable<TVETCompanyLookup>> GetLookUpCompanyTVET();
        public Task<TVETCompanyDTO> GetIdByName(string name);


    }
}
