using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMS_Models;

namespace CMS_Business.Repository.IRepository
{
    public interface ICrmIssueCommentRepository
    {
        public Task<CrmIssueCommentDTO> Create(CrmIssueCommentDTO objDTO);
        public Task<CrmIssueCommentDTO> Update(CrmIssueCommentDTO objDTO);
        public Task<int> Delete(int id);
        public Task<CrmIssueCommentDTO> Get(int id);
        public Task<IEnumerable<CrmIssueCommentDTO>> GetAll();
    }
}
