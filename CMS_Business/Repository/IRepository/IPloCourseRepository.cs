using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IPloCourseRepository
    {
        public Task<PloCourseDTO> Create(PloCourseDTO objDTO);
        public Task<PloCourseDTO> Update(PloCourseDTO objDTO);
        public Task<int> Delete(int id);
        public Task<PloCourseDTO> Get(int id);
        public Task<IEnumerable<PloCourseDTO>> GetAll();
        public Task<IEnumerable<PloCourseDTO>> GetAllByCourseId(int courseid);
    }
}
