using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    // No Delete: a class is retired with IsActive = false so its attendance and leave history stays intact.
    public interface ISKMClassRepository
    {
        public Task<SKMClassDTO> Create(SKMClassDTO objDTO);
        public Task<SKMClassDTO> Update(SKMClassDTO objDTO);
        public Task<SKMClassDTO> Get(int id);
        public Task<IEnumerable<SKMClassDTO>> GetAll();
        public Task<IEnumerable<SKMClassDTO>> GetAllByInstructor(Guid instructorId);
        public Task<IEnumerable<SKMClassLookup>> GetLookup();
    }
}
