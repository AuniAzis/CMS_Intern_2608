using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    // No Delete: a class is retired with IsActive = false so its attendance and leave history stays intact.
    public interface IDKMClassRepository
    {
        public Task<DKMClassDTO> Create(DKMClassDTO objDTO);
        public Task<DKMClassDTO> Update(DKMClassDTO objDTO);
        public Task<DKMClassDTO> Get(int id);
        public Task<IEnumerable<DKMClassDTO>> GetAll();
        public Task<IEnumerable<DKMClassDTO>> GetAllByInstructor(Guid instructorId);
        public Task<IEnumerable<DKMClassLookup>> GetLookup();
    }
}
