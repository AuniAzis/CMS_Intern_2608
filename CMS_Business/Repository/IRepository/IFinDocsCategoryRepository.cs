using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMS_Models;

namespace CMS_Business.Repository.IRepository
{
    public interface IFinDocsCategoryRepository
    {
        public Task<FinDocsCategoryDTO> Create(FinDocsCategoryDTO objDTO);
        public Task<FinDocsCategoryDTO> Update(FinDocsCategoryDTO objDTO);
        public Task<int> Delete(int id);
        public Task<FinDocsCategoryDTO> Get(int id);
        public Task<IEnumerable<FinDocsCategoryDTO>> GetAll();
        public Task<IEnumerable<FinDocsCategoryLookup>> GetLookup();
    }
}
