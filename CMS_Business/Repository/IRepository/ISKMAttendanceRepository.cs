using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface ISKMAttendanceRepository
    {
        public Task<SKMAttendanceDTO> Update(SKMAttendanceDTO objDTO);
        public Task<IEnumerable<SKMAttendanceDTO>> GetAllBySessionId(int skmAttendanceSessionId);
        public Task<IEnumerable<SKMAttendanceDTO>> GetAllByStudent(int skmStudentId);
        public Task<IEnumerable<SKMAttendanceDTO>> GetAllByStudentInClass(int skmStudentId, int skmClassId);
        public Task<int> MarkAllUnmarkedPresent(int skmAttendanceSessionId, Guid userId);
        // Student Module Attendance: the Active students of a batch in each of their classes, with their attendance so far.
        // With assignedTo (an instructor), only the classes assigned to them.
        public Task<IEnumerable<SKMDKMStudentClassAttendanceDTO>> GetStudentClassAttendance(int batchId, Guid? assignedTo, DateTime? today = null);
    }
}
