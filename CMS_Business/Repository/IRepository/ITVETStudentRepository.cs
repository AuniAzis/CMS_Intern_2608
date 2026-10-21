using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface ITVETStudentRepository
    {
        public Task<TVETStudentDTO> Create(TVETStudentDTO objDTO);
        public Task<TVETStudentDTO> Update(TVETStudentDTO objDTO);
        public Task<int> Delete(int id);
        public Task<TVETStudentDTO> Get(int id);
        public Task<IEnumerable<TVETStudentDTO>> GetAll();
        public Task<IEnumerable<TVETStudentDTO>> GetAllByCompanyId(int id);
        public Task<TVETStudentDTO> GetByStudentBadgeId(string id);
        public Task<TVETStudentDTO> GetByNRIC(string nric);
        public Task<TVETStudentDTO> GetByStudentId(string studentId);
    }
}
