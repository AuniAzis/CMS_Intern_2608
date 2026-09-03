using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMS_Models;

namespace CMS_Business.Repository.IRepository
{
    public interface ICrmEventRepository
    {
        public Task<CrmEventDTO> Create(CrmEventDTO objDTO);
        public Task<CrmEventDTO> Update(CrmEventDTO objDTO);
        public Task<int> Delete(int id);
        public Task<CrmEventDTO> Get(int id);
        public Task<CrmEventDTO> GetIdByName(string name);
        public Task<CrmEventDTO> GetLatestOpenDay();
        public Task<IEnumerable<CrmEventDTO>> GetAll();
        public Task<IEnumerable<CrmEventDTO>> GetAllWithCategoryId(int categoryId);

        public Task<IEnumerable<CrmEventLookup>> GetLookup();
        public Task<CrmEventDTO> GetLatestEvent(DateTime date);


    }
}
