using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IDKMLeaveApplicationRepository
    {
        // Applies for leave for one class session (objDTO.DKMAttendanceSessionId); same rules as Apply.
        public Task<DKMLeaveApplicationDTO> Create(DKMLeaveApplicationDTO objDTO);
        // Applies for leave for several class sessions at once (e.g. both sessions of a day). All or nothing.
        public Task<IEnumerable<DKMLeaveApplicationDTO>> Apply(DKMLeaveApplicationDTO objDTO, IEnumerable<int> dkmAttendanceSessionIds, DateTime? today = null);
        public Task<DKMLeaveApplicationDTO> Get(int id);
        public Task<IEnumerable<DKMLeaveApplicationDTO>> GetAll(string? status);
        public Task<IEnumerable<DKMLeaveApplicationDTO>> GetAllByInstructor(Guid instructorId, string? status);
        public Task<IEnumerable<DKMLeaveApplicationDTO>> GetAllByStudent(int dkmStudentId);
        public Task<DKMLeaveApplicationDTO> Decide(int id, bool approve, string? remarks, Guid decidedByUserId);
        // Emails of the class's instructors and of its batch's head instructor and buddies, told when leave is applied for and decided.
        public Task<List<string>> GetNotifyEmails(int id);
        public Task<DKMLeaveBalanceDTO> GetLeaveBalance(int dkmStudentId);
    }
}
