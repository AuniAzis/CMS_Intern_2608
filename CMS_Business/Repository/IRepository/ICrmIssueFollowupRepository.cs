using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMS_Models;

namespace CMS_Business.Repository.IRepository
{
    public interface ICrmIssueFollowupRepository
    {
        public Task<CrmIssueFollowupDTO> Create(CrmIssueFollowupDTO objDTO);
        public Task<CrmIssueFollowupDTO> Update(CrmIssueFollowupDTO objDTO);
        public Task<int> Delete(int id);
        public Task<CrmIssueFollowupDTO> Get(int id);
        public Task<IEnumerable<CrmIssueFollowupDTO>> GetAll();
        public Task<IEnumerable<CrmIssueFollowupDTO>> GetAllWithCrmIssueId(int issueId);
        
    }
}
