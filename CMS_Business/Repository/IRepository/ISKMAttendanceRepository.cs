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
        public Task<int> MarkAllUnmarkedPresent(int skmAttendanceSessionId, Guid userId);
    }
}
