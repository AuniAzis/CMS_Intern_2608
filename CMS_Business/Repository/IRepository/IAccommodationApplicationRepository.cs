using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IAccommodationApplicationRepository
    {
        public Task<AccommodationApplicationDTO> Create(AccommodationApplicationDTO objDTO);
        public Task<AccommodationApplicationDTO> Update(AccommodationApplicationDTO objDTO);
        public Task<int> Delete(int id);
        public Task<AccommodationApplicationDTO> Get(int id);
        public Task<IEnumerable<AccommodationApplicationDTO>> GetAll();        
    }
}
