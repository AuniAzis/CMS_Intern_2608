using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IVehicleBookingRepository
    {
        public Task<VehicleBookingDTO> Create(VehicleBookingDTO objDTO);
        public Task<VehicleBookingDTO> Update(VehicleBookingDTO objDTO);
        public Task<int> Delete(int id);
        public Task<VehicleBookingDTO> Get(int id);
        public Task<IEnumerable<VehicleBookingDTO>> GetAll();
    }
}
