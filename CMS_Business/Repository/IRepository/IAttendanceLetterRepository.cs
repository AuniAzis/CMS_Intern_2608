using System.Collections.Generic;
using System.Threading.Tasks;
using CMS_Models;

namespace CMS_Business.Repository.IRepository
{
    public interface IAttendanceLetterRepository
    {
        Task<AttendanceLetterDTO> Create(AttendanceLetterDTO dto);
        Task<IEnumerable<AttendanceLetterDTO>> GetByStudentClass(int studentId, int classId);
        Task<bool> Exists(int studentId, int classId, string letterType);
        Task<HashSet<int>> GetBarredStudentIdsByClassId(int classId);
    }
}
