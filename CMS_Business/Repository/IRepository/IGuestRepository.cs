using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IGuestRepository
    {
        public Task<GuestDTO> Create(GuestDTO objDTO);
        public Task<IEnumerable<GuestDTO>> GetAll();
        public Task<IEnumerable<GuestDTO>> GetAllWithEventId(int eventId);
        public Task<GuestDTO> Get(int id);


    }
}
