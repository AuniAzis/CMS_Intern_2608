using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMS_Models;

namespace CMS_Business.Repository.IRepository
{
    public interface ICrmActivityRepository
    {
        public Task<CrmActivityDTO> Create(CrmActivityDTO objDTO);
        public Task<CrmActivityDTO> Update(CrmActivityDTO objDTO);
        public Task<int> Delete(int id);
        public Task<CrmActivityDTO> Get(int id);
        public Task<IEnumerable<CrmActivityDTO>> GetAll();
    }
}
