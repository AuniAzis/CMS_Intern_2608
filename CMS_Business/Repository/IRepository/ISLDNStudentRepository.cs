using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface ISLDNStudentRepository
    {
        public Task<SLDNStudentDTO> Create(SLDNStudentDTO objDTO);
        public Task<SLDNStudentDTO> Update(SLDNStudentDTO objDTO);
        public Task<int> Delete(int id);
        public Task<SLDNStudentDTO> Get(int id);
        public Task<IEnumerable<SLDNStudentDTO>> GetAll();
        public Task<IEnumerable<SLDNStudentDTO>> GetAllByCompanyId(int id);
        public Task<SLDNStudentDTO> GetByStudentBadgeId(string id);
        public Task<SLDNStudentDTO> GetByNRIC(string nric);
        public Task<SLDNStudentDTO> GetByStudentId(string studentId);
    }
}
