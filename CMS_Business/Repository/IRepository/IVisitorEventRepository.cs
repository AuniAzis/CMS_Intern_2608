using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IVisitorEventRepository
    {
        public Task<VisitorEventDTO> Create(VisitorEventDTO objDTO);
        public Task<VisitorEventDTO> Update(VisitorEventDTO objDTO);
        public Task<int> Delete(int id);
        public Task<VisitorEventDTO> Get(int id);
        public Task<IEnumerable<VisitorEventDTO>> GetAll();
        public Task<IEnumerable<VisitorEventDTO>> GetAllPending();
        public Task<Guid> IssueApprovalToken(int visitorEventId);
        public Task<VisitorEventDTO> GetByApprovalToken(Guid token);
        public Task<VisitorEventDTO> ConsumeApprovalToken(Guid token, int decision);

    }
}
