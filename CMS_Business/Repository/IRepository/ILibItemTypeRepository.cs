using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMS_Models;

namespace CMS_Business.Repository.IRepository
{
    public interface ILibItemTypeRepository
    {
        public Task<LibItemTypeDTO> Create(LibItemTypeDTO objDTO);
        public Task<LibItemTypeDTO> Update(LibItemTypeDTO objDTO);
        public Task<int> Delete(int id);
        public Task<LibItemTypeDTO> Get(int id);
        public Task<IEnumerable<LibItemTypeDTO>> GetAll();
        public Task<IEnumerable<LibItemTypeLookup>> GetLookup();

    }
}
