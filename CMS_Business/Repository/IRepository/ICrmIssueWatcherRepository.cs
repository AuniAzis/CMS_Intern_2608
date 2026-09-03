using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMS_Models;

namespace CMS_Business.Repository.IRepository
{
    public interface ICrmIssueWatcherRepository
    {
        public Task<CrmIssueWatcherDTO> Create(CrmIssueWatcherDTO objDTO);
        public Task<CrmIssueWatcherDTO> Update(CrmIssueWatcherDTO objDTO);
        public Task<int> Delete(int id);
        public Task<CrmIssueWatcherDTO> Get(int id);
        public Task<IEnumerable<CrmIssueWatcherDTO>> GetAll();
    }
}    
