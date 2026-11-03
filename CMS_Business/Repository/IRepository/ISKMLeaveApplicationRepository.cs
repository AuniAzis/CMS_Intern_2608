using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface ISKMLeaveApplicationRepository
    {
        // Applies for leave for one class session (objDTO.SKMAttendanceSessionId); same rules as Apply.
        public Task<SKMLeaveApplicationDTO> Create(SKMLeaveApplicationDTO objDTO);
        // Applies for leave for several class sessions at once (e.g. both sessions of a day). All or nothing.
        public Task<IEnumerable<SKMLeaveApplicationDTO>> Apply(SKMLeaveApplicationDTO objDTO, IEnumerable<int> skmAttendanceSessionIds, DateTime? today = null);
        public Task<SKMLeaveApplicationDTO> Get(int id);
        public Task<IEnumerable<SKMLeaveApplicationDTO>> GetAll(string? status);
        public Task<IEnumerable<SKMLeaveApplicationDTO>> GetAllByInstructor(Guid instructorId, string? status);
        public Task<IEnumerable<SKMLeaveApplicationDTO>> GetAllByStudent(int skmStudentId);
        public Task<SKMLeaveApplicationDTO> Decide(int id, bool approve, string? remarks, Guid decidedByUserId);
        // Emails of the class's instructors and of its batch's head instructor and buddies, told when leave is applied for and decided.
        public Task<List<string>> GetNotifyEmails(int id);
        public Task<SKMLeaveBalanceDTO> GetLeaveBalance(int skmStudentId);
    }
}
