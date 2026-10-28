using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IDKMAttendanceRepository
    {
        public Task<DKMAttendanceDTO> Update(DKMAttendanceDTO objDTO);
        public Task<IEnumerable<DKMAttendanceDTO>> GetAllBySessionId(int dkmAttendanceSessionId);
        public Task<IEnumerable<DKMAttendanceDTO>> GetAllByStudent(int dkmStudentId);
        public Task<IEnumerable<DKMAttendanceDTO>> GetAllByStudentInClass(int dkmStudentId, int dkmClassId);
        public Task<int> MarkAllUnmarkedPresent(int dkmAttendanceSessionId, Guid userId);
        // Student Module Attendance: the Active students of a batch in each of their classes, with their attendance so far.
        // With assignedTo (an instructor), only the classes assigned to them.
        public Task<IEnumerable<SKMDKMStudentClassAttendanceDTO>> GetStudentClassAttendance(int batchId, Guid? assignedTo, DateTime? today = null);
    }
}
