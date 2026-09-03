using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface ITktCategoryRepository
    {
        public Task<TktCategoryDTO> Create(TktCategoryDTO objDTO);
        public Task<TktCategoryDTO> Update(TktCategoryDTO objDTO);
        public Task<int> Delete(int id);
        public Task<TktCategoryDTO> GetById(int id);
        public Task<IEnumerable<TktCategoryDTO>> GetAll();
        public Task<IEnumerable<TktCategoryLookup>> GetLookup();
        //public Task<TktCategoryDTO> GetByCategortId(int CategoryId);
    }
}
