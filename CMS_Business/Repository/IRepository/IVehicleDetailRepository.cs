using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IVehicleDetailRepository
    {
        public Task<VehicleDetailDTO> Create(VehicleDetailDTO objDTO);
        public Task<VehicleDetailDTO> Update(VehicleDetailDTO objDTO);
        public Task<int> Delete(int id);
        public Task<VehicleDetailDTO> Get(int id);
        public Task<IEnumerable<VehicleDetailDTO>> GetAll();
        public Task<IEnumerable<VehicleDetailLookup>> GetLookup();

    }
}
