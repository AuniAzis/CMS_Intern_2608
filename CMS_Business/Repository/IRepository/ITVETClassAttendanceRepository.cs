using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface ITVETClassAttendanceRepository
    {
        public Task<TVETClassAttendanceDTO> Create(TVETClassAttendanceDTO objDTO);
        public Task<TVETClassAttendanceDTO> Update(TVETClassAttendanceDTO objDTO);
        public Task<int> DeleteByTVETClassScheduleId(int TVETClassScheduleId);
        public Task<IEnumerable<TVETClassAttendanceDTO>> GetAllByTVETClassSchedule(int classId, int classScheduleId);
        public Task<TVETClassAttendanceDTO> GetIdByTVETStudentAttendanceId(int studentid, int attendanceScheduleid);

        public Task<string> SendAbsenteeEmail(int classcheduleId);
        public Task<IEnumerable<TVETClassAttendanceDTO>> GetTVETReportAttendance(int classId);
        public Task<IEnumerable<TVETClassAttendanceDTO>> GetTVETReportAttendanceByDate(int classId, int month);
        //public Task<IEnumerable<TVETClassAttendanceDTO>> GetTVETReportAttendanceByStudent(int studentId);


    }
}
