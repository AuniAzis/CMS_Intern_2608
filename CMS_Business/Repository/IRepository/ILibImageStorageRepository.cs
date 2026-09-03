using CMS_Models;
using Microsoft.AspNetCore.Components.Forms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface ILibImageStorageRepository
    {
        public Task<LibImageStorageDTO> Create(LibImageStorageDTO objDTO);
        public Task<LibImageStorageDTO> Update(LibImageStorageDTO objDTO);
        public Task<IEnumerable<LibImageStorageDTO>> Get(int id);
        public Task<int> Delete(int id);
        public Task<IEnumerable<LibImageStorageDTO>> GetAll();

        //azure
        public Task<string> UploadToAzure(IBrowserFile filename);
        public string ShowUrlAzure(string filename);
    }
}
