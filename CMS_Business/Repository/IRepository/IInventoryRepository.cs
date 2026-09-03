using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IInventoryRepository
    {
        public Task<InventoryDTO> Create(InventoryDTO objDTO);
        public Task<InventoryDTO> Update(InventoryDTO objDTO);
        public Task<int> Delete(int id);
        public Task<InventoryDTO> Get(int id);
        public Task<IEnumerable<InventoryDTO>> GetAll();

    }
}
