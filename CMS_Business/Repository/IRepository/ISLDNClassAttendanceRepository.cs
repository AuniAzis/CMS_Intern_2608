using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface ISLDNClassAttendanceRepository
    {
        public Task<SLDNClassAttendanceDTO> Create(SLDNClassAttendanceDTO objDTO);
        public Task<SLDNClassAttendanceDTO> Update(SLDNClassAttendanceDTO objDTO);
        public Task<int> DeleteBySLDNClassScheduleId(int SLDNClassScheduleId);
        public Task<IEnumerable<SLDNClassAttendanceDTO>> GetAllBySLDNClassSchedule(int classId, int classScheduleId);
        public Task<SLDNClassAttendanceDTO> GetIdBySLDNStudentAttendanceId(int studentid, int attendanceScheduleid);

        public Task<string> SendAbsenteeEmail(int classcheduleId);
        public Task<IEnumerable<SLDNClassAttendanceDTO>> GetSLDNReportAttendance(int classId);
        public Task<IEnumerable<SLDNClassAttendanceDTO>> GetSLDNReportAttendanceByDate(int classId, int month);
        //public Task<IEnumerable<SLDNClassAttendanceDTO>> GetSLDNReportAttendanceByStudent(int studentId);


    }
}
