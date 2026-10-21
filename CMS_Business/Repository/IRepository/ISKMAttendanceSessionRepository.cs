using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface ISKMAttendanceSessionRepository
    {
        public Task<SKMAttendanceSessionDTO> Create(SKMAttendanceSessionDTO objDTO);
        public Task<SKMAttendanceSessionDTO> Update(SKMAttendanceSessionDTO objDTO);
        public Task<SKMAttendanceSessionDTO> Get(int id);
        public Task<IEnumerable<SKMAttendanceSessionDTO>> GetAllByClassId(int skmClassId);
        // A student's timetable between two dates, with their attendance, leave and whether they may apply now.
        public Task<IEnumerable<SKMStudentSessionDTO>> GetAllForStudent(int skmStudentId, DateTime fromDate, DateTime toDate, DateTime? today = null);
        public Task<int> Delete(int id);
        public Task<int> SyncStudents(int id, Guid userId);
    }
}
