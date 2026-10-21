using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface ITVETClassRepository
    {
        public Task<TVETClassDTO> Create(TVETClassDTO objDTO);
        public Task<TVETClassDTO> Update(TVETClassDTO objDTO);
        public Task<int> Delete(int id);
        public Task<TVETClassDTO> Get(int id);
        public Task<IEnumerable<TVETClassDTO>> GetAll();
        public Task<IEnumerable<TVETClassDTO>> GetAllActive();
        public Task<IEnumerable<TVETClassDTO>> GetAllClassInstructor(Guid instructorId);
    }
}
