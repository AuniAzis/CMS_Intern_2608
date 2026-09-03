using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMS_Models;

namespace CMS_Business.Repository.IRepository
{
    public interface ILibItemRepository
    {
        public Task<LibItemDTO> Create(LibItemDTO objDTO);
        public Task<LibItemDTO> Update(LibItemDTO objDTO);
        public Task<int> Delete(int id);
        public Task<int> GetCount();
        public Task<LibItemDTO> Get(int id);
        public Task<IEnumerable<LibItemDTO>> GetAll();
        
        public Task<IEnumerable<LibItemDTO>> GetAllWithTypeId(int typeId);
        public Task<IEnumerable<LibItemLookup>> GetLookup();
        public Task<LibItemDTO> GetByISBN(string isbn);

    }
}
