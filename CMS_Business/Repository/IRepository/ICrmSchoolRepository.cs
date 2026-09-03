using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMS_Models;

namespace CMS_Business.Repository.IRepository
{
    public interface ICrmSchoolRepository
    {
        public Task<CrmSchoolDTO> Create(CrmSchoolDTO objDTO);
        public Task<CrmSchoolDTO> Update(CrmSchoolDTO objDTO);
        public Task<int> Delete(int id);
        public Task<CrmSchoolDTO> Get(int id);
        public Task<CrmSchoolDTO> GetIdByName(string name);
        public Task<IEnumerable<CrmSchoolDTO>> GetAll();
        public Task<IEnumerable<CrmSchoolDTO>> GetAll_IsPartnerSchool();
        public Task<IEnumerable<CrmSchoolLookup>> GetLookup();
    }
}
