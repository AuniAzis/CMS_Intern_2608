using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface ITktTicketRepository
    {
        public Task<TktTicketDTO> Create(TktTicketDTO objDTO);
        public Task<TktTicketDTO> Update(TktTicketDTO objDTO);
        public Task<int> Delete(int id);
        public Task<TktTicketDTO> GetById(int id);
        public Task<IEnumerable<TktTicketDTO>> GetAll_Tickets();
        public Task<IEnumerable<TktTicketDTO>> GetAll_Active();
        public Task<IEnumerable<TktTicketDTO>> GetAll_Closed();
        public Task<IEnumerable<TktTicketDTO>> GetAllAssignedOrRaisedbyUserId_Active(Guid userId);
        public Task<IEnumerable<TktTicketDTO>> GetAllAssignedOrRaisedbyUserId_Closed(Guid userId);
        public Task<IEnumerable<TktTicketDTO>> GetAllWithTktCategoryId(int tktCategoryId); // For filtering (future implementation)
        
        public Task<int> GetNextId(); // Generate TktRefNum
        public Task<IEnumerable<TktTicketDTO>> GetAll_OpenTickets();
        public Task UpdateTicketReminderLevel(int ticketId, int reminderLevel);

    }
}
