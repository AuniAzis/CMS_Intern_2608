using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface ITktTicketUpdateRepository
    {
        public Task<TktTicketUpdateDTO> Create(TktTicketUpdateDTO objDTO);
        public Task<TktTicketUpdateDTO> Update(TktTicketUpdateDTO objDTO);
        public Task<int> Delete(int id);
        public Task<TktTicketUpdateDTO> Get(int id);
        public Task<IEnumerable<TktTicketUpdateDTO>> GetAll();
        public Task<IEnumerable<TktTicketUpdateDTO>> GetAllWithTktTicketId(int ticketId);
        public Task<int> GetNextUpdateId();
    }
}
