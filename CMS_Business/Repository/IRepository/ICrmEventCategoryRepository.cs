using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMS_Models;

namespace CMS_Business.Repository.IRepository
{
    public interface ICrmEventCategoryRepository
    {
        public Task<CrmEventCategoryDTO> Create(CrmEventCategoryDTO objDTO);
        public Task<CrmEventCategoryDTO> Update(CrmEventCategoryDTO objDTO);
        public Task<int> Delete(int id);
        public Task<CrmEventCategoryDTO> Get(int id);
        public Task<IEnumerable<CrmEventCategoryDTO>> GetAll();
        public Task<IEnumerable<CrmEventCategoryLookup>> GetLookup();
    }
}
