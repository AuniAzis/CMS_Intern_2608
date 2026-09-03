using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IAttendanceStudentRepository
    {
        public Task<AttendanceStudentDTO> Create(AttendanceStudentDTO objDTO);
        public Task CreateBatch(IEnumerable<AttendanceStudentDTO> items);
        public Task<AttendanceStudentDTO> Update(AttendanceStudentDTO objDTO);
        public Task<int> Delete(int id);
        public Task<int> DeleteByAttendanceScheduleId(int scheduleAtteandanceId);
        public Task<AttendanceStudentDTO> Get(int id);
        public Task<AttendanceStudentDTO> GetIdByStudentAttendanceId(int studentid, int attendanceScheduleid);
        public Task<IEnumerable<AttendanceStudentDTO>> GetAll();
        public Task<IEnumerable<AttendanceStudentDTO>> GetAllByEnrollment(int studentId);
        public Task<IEnumerable<AttendanceStudentDTO>> GetAllByAttendanceSchedule(int classId, int attendanceScheduleId);
        public Task<IEnumerable<AttendanceStudentDTO>> GetByAttendanceSchedule(int attendanceScheduleId);
        public Task<IEnumerable<AttendanceStudentDTO>> GenerateStudentList(int studentid);
        public Task<IEnumerable<AttendanceStudentDTO>> GetAllByStudentClassId(int studentid, int classid);
        public Task<IEnumerable<AttendanceStudentDTO>> GetReportAttendance(int id);
        public Task<IEnumerable<AttendanceStudentDTO>> GetReportAttendanceNoAutoAbsent(int id); // new variant keeping NULL statuses
        public Task<IEnumerable<AttendanceStudentDTO>> GetReportAttendanceByClassIds(IEnumerable<int> classIds); // bulk method for multiple classes
        public Task<IEnumerable<AbsentFormCountDTO>> GetAbsentFormCountsByClassId(int classId);
    }
}
