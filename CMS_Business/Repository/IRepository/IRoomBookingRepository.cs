using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IRoomBookingRepository
    {
        public Task<RoomBookingDTO> Create(RoomBookingDTO objDTO);
        public Task<RoomBookingDTO> Update(RoomBookingDTO objDTO);
        public Task<int> Delete(int id);
        public Task<RoomBookingDTO> Get(int id);
        public Task<IEnumerable<RoomBookingDTO>> GetAll();
        public Task<IEnumerable<RoomBookingDTO>> GetAllByStudentId(Guid studentid);
        public Task<IEnumerable<RoomBookingDTO>> GetAllByNotifyRole(string notifyRole);
    }
}
