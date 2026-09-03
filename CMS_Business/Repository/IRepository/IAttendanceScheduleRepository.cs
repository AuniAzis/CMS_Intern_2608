using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IAttendanceScheduleRepository
    {
        public Task<AttendanceScheduleDTO> Create(AttendanceScheduleDTO objDTO);
        public Task<AttendanceScheduleDTO> Update(AttendanceScheduleDTO objDTO);
        public Task<int> Delete(int id);
        public Task<AttendanceScheduleDTO> Get(int id);
        public Task<IEnumerable<AttendanceScheduleDTO>> GetAll();
        public Task<IEnumerable<AttendanceScheduleDTO>> GetAllByClassId(int id);
        public Task<IEnumerable<AttendanceScheduleDTO>> GetAllByClassIdTotal(int id);
        public Task<IEnumerable<AttendanceScheduleDTO>> GetClassTimetableUpdate(int classId, int classtimetable);
        public Task<IEnumerable<AttendanceScheduleDTO>> GetEmptyByClassId(int classId); // new method
        
        
    }
}
