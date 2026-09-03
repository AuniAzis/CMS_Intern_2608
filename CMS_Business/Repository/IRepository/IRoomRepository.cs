using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IRoomRepository
    {
        public Task<RoomDTO> Create(RoomDTO objDTO);
        public Task<RoomDTO> Update(RoomDTO objDTO);
        public Task<int> Delete(int id);
        public Task<RoomDTO> Get(int id);
        public Task<IEnumerable<RoomDTO>> GetAll();
        public Task<IEnumerable<RoomDTO>> GetAllActive();
        public Task<IEnumerable<RoomLookup>> GetLookup();
        public Task<IEnumerable<RoomLookup>> GetLookupActive();
        public Task<IEnumerable<RoomLookup>> GetLookupActiveStudentBookable();
    }
}
