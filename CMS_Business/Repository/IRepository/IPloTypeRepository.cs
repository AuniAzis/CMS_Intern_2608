using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IPloTypeRepository
    {
        public Task<PloTypeDTO> Create(PloTypeDTO objDTO);
        public Task<PloTypeDTO> Update(PloTypeDTO objDTO);
        public Task<int> Delete(int id);
        public Task<PloTypeDTO> Get(int id);
        public Task<IEnumerable<PloTypeDTO>> GetAll();
        public Task<IEnumerable<PloTypeLookup>> GetLookup();
        public Task<PloTypeDTO> GetByCode(string plocode);

    }
}
