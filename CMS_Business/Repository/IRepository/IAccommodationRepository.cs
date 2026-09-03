using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IAccommodationRepository
    {
        public Task<AccommodationDTO> Create(AccommodationDTO objDTO);
        public Task<AccommodationDTO> Update(AccommodationDTO objDTO);
        public Task<int> Delete(int id);
        public Task<AccommodationDTO> Get(int id);
        public Task<IEnumerable<AccommodationDTO>> GetBuildingUnitById(int id);
        public Task<IEnumerable<AccommodationDTO>> GetAll();
        public Task<IEnumerable<AccommodationLookup>> GetLookup();
        public Task<IEnumerable<AccommodationLookup>> GetLookupAvailable();
    }
}
