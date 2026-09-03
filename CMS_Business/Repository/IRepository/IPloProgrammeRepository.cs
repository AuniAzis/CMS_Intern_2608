using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IPloProgrammeRepository
    {
        public Task<PloProgrammeDTO> Create(PloProgrammeDTO objDTO);
        public Task<PloProgrammeDTO> Update(PloProgrammeDTO objDTO);
        public Task<int> Delete(int id);
        public Task<PloProgrammeDTO> Get(int id);
        public Task<IEnumerable<PloProgrammeDTO>> GetAll();
        public Task<IEnumerable<PloProgrammeDTO>> GetAllByProgrammeId(int programmeid);
        public Task<IEnumerable<PloProgrammeLookup>> GetLookupByProgId(int progid);
    }
}
