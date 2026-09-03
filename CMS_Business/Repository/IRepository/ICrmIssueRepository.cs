using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMS_Models;

namespace CMS_Business.Repository.IRepository
{
    public interface ICrmIssueRepository
    {
        public Task<CrmIssueDTO> Create(CrmIssueDTO objDTO);
        public Task<CrmIssueDTO> Update(CrmIssueDTO objDTO);
        public Task<int> Delete(int id);
        public Task<CrmIssueDTO> Get(int id);
        public Task<IEnumerable<CrmIssueDTO>> GetAll();
        public Task<IEnumerable<CrmIssueDTO>> GetAllWithCrmLeadId(int crmLeadId);
        public Task<IEnumerable<CrmIssueDTO>> GetAllCreatedByUserId(Guid userId);
    }
}
