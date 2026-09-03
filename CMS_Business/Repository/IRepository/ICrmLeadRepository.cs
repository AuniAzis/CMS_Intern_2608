using System;using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMS_Models;

namespace CMS_Business.Repository.IRepository
{
    public interface ICrmLeadRepository
    {
        public Task<CrmLeadDTO> Create(CrmLeadDTO objDTO);
        public Task<CrmLeadDTO> Update(CrmLeadDTO objDTO);
        public Task<int> Delete(int id);
        public Task<CrmLeadDTO> Get(int id);
        public Task<IEnumerable<CrmLeadDTO>> GetAll();
        public Task<IEnumerable<CrmLeadDTO>> GetAllActive();
        public Task<IEnumerable<CrmLeadDTO>> GetTop(int top);
        public Task<IEnumerable<CrmLeadDTO>> GetAllWithEventId(int eventId);
        public Task<IEnumerable<CrmLeadDTO>> GetAllWithIssueCount();  // Use Entity Framework (slow)
        public Task<IEnumerable<CrmLeadDTO>> GetAllWithIssueCount2(); // use Dapper stored procedure (fast, but need to create stored procedure in the database)
        public Task<IEnumerable<CrmLeadDTO>> GetAllWithIssueCount3(); // use Dapper SQL statement
        public Task<IEnumerable<CrmLeadDTO>> GetAllWithIssueCountByStatus(string status); // use Dapper SQL statement
        public Task<IEnumerable<CrmLeadDTO>> GetAllWithIssueCountByAge(string age); // use Dapper SQL statement
        public Task<IEnumerable<CrmLeadDTO>> GetAllWithIssueCountBySchool(int schoolId);
        public Task<IEnumerable<CrmLeadDTO>> GetAllWithIssueCountBySchoolStatus(int schoolId, string status);
        public Task<IEnumerable<CrmLeadDTO>> GetAllWithIssueCountBySchoolAge(int schoolId, string age);
        public Task<IEnumerable<CrmLeadDTO>> GetAllWithIssueCountByEventAndSchool(int eventId, int schoolId);
        public Task<IEnumerable<CrmLeadDTO>> GetAllWithIssueCountByEventAndSchoolStatus(int eventId, int schoolId, string status);
        public Task<IEnumerable<CrmLeadDTO>> GetAllWithIssueCountByEventAndSchoolAge(int eventId, int schoolId, string status);
        public Task<IEnumerable<CrmLeadDTO>> GetAllWithIssueCountByEvent(int eventId);
        public Task<IEnumerable<CrmLeadDTO>> GetAllWithIssueCountByEventStatus(int eventId,string status);
        public Task<IEnumerable<CrmLeadDTO>> GetAllWithIssueCountByEventAge(int eventId,string age);
        public Task<IEnumerable<CrmLeadDTO>> GetAllWithIssueCountWithEventId(int eventId);
        public Task<IEnumerable<CrmLeadDTO>> GetAllWithIssueCountByAge(int age);
        public Task<IEnumerable<CrmLeadLookup>> GetLookup();
        public Task<IEnumerable<CrmLeadDTO>> GetByNRIC(string NRIC);
    }
}
