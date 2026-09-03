using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IInventoryRecordRepository
    {
        public Task<InventoryRecordDTO> Create(InventoryRecordDTO objDTO);
        public Task<InventoryRecordDTO> Update(InventoryRecordDTO objDTO);
        public Task<int> Delete(int id);
        public Task<InventoryRecordDTO> Get(int id);
        public Task<IEnumerable<InventoryRecordDTO>> GetAll();
        public Task<IEnumerable<InventoryRecordDTO>> GetAllWithInventoryId(int inventoryId);

    }
}
