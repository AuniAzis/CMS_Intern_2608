using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface ICloTypeRepository
    {
        public Task<CloTypeDTO> Create(CloTypeDTO objDTO);
        public Task<CloTypeDTO> Update(CloTypeDTO objDTO);
        public Task<int> Delete(int id);
        public Task<CloTypeDTO> Get(int id);
        public Task<IEnumerable<CloTypeDTO>> GetAll();
        public Task<IEnumerable<CloTypeLookup>> GetLookup();
    }
}
