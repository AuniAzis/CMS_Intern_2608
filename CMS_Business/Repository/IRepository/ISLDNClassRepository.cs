using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface ISLDNClassRepository
    {
        public Task<SLDNClassDTO> Create(SLDNClassDTO objDTO);
        public Task<SLDNClassDTO> Update(SLDNClassDTO objDTO);
        public Task<int> Delete(int id);
        public Task<SLDNClassDTO> Get(int id);
        public Task<IEnumerable<SLDNClassDTO>> GetAll();
        public Task<IEnumerable<SLDNClassDTO>> GetAllActive();
        public Task<IEnumerable<SLDNClassDTO>> GetAllClassInstructor(Guid instructorId);
    }
}
