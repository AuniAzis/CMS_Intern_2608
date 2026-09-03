using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface ICloCourseRepository
    {
        public Task<CloCourseDTO> Create(CloCourseDTO objDTO);
        public Task<CloCourseDTO> Update(CloCourseDTO objDTO);
        public Task<int> Delete(int id);
        public Task<CloCourseDTO> Get(int id);
        public Task<IEnumerable<CloCourseDTO>> GetAll();
        public Task<IEnumerable<CloCourseDTO>> GetAllByCourseId(int courseid);
        public Task<IEnumerable<CloCorseLookup>> GetLookupByCourseId(int courseid);
    }
}
