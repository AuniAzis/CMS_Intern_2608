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
        public Task<int> MarkAllUnmarkedPresent(int dkmAttendanceSessionId, Guid userId);
    }
}
