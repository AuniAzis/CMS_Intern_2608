using CMS_Models;
using Microsoft.AspNetCore.Components.Forms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IInventoryFileStorageRepository
    {
        public Task<InventoryFileStorageDTO> Create(InventoryFileStorageDTO objDTO);
        public Task<InventoryFileStorageDTO> Update(InventoryFileStorageDTO objDTO);
        public Task<IEnumerable<InventoryFileStorageDTO>> Get(int id);
        public Task<int> Delete(int id);
        public Task<IEnumerable<InventoryFileStorageDTO>> GetAll();

        public Task<IEnumerable<InventoryFileStorageDTO>> GetAllWithInventoryId(int inventoryId);

        //azure
        public Task<string> UploadToAzure(IBrowserFile filename);
        public string ShowUrlAzure(string filename);

    }
}
