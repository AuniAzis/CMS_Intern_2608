using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IVisitorDetailRepository
    {
        public Task<VisitorDetailDTO> Create(VisitorDetailDTO objDTO);
        public Task<VisitorDetailDTO> Update(VisitorDetailDTO objDTO);
        public Task<int> Delete(int id);
        public Task<VisitorDetailDTO> Get(int id);
        public Task<IEnumerable<VisitorDetailDTO>> GetAll();
        public Task<IEnumerable<VisitorDetailDTO>> GetAllByEventId(int evntId);

    }
}
