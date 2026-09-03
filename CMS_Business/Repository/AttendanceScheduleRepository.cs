using AutoMapper;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_DataAccess.Dapper.DataDataAccess;
using CMS_DataAccess.Data;
using CMS_Models;
using Microsoft.EntityFrameworkCore;
using Stripe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace CMS_Business.Repository
{
    public class AttendanceScheduleRepository : IAttendanceScheduleRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;
        private readonly ISqlDataAccess _sql;

        public AttendanceScheduleRepository(ApplicationDbContext db, IMapper mapper, ISqlDataAccess sql)
        {
            _db = db;
            _mapper = mapper;
            _sql = sql;
        }

        public async Task<AttendanceScheduleDTO> Create(AttendanceScheduleDTO objDTO)
        {
            var obj = _mapper.Map<AttendanceScheduleDTO, AttendanceSchedule>(objDTO);
            var addeddObj = _db.Add(obj);
            await _db.SaveChangesAsync();
            return _mapper.Map<AttendanceSchedule, AttendanceScheduleDTO>(addeddObj.Entity);

        }

        public async Task<int> Delete(int id)
        {
            var obj = await _db.AttendanceSchedules.FirstOrDefaultAsync(u => u.Id == id);
            if (obj != null)
            {
                _db.AttendanceSchedules.Remove(obj);
                return await _db.SaveChangesAsync();
            }
            return 0;
        }

        public async Task<AttendanceScheduleDTO> Get(int id)
        {
            var obj = await _db.AttendanceSchedules.FirstOrDefaultAsync(u => u.Id == id);
            if (obj != null)
            {
                return _mapper.Map<AttendanceSchedule, AttendanceScheduleDTO>(obj);
            }
            return new AttendanceScheduleDTO();
        }

        public async Task<IEnumerable<AttendanceScheduleDTO>> GetAll()
        {
            var data = await _db.AttendanceSchedules.ToListAsync();
            return _mapper.Map<IEnumerable<AttendanceSchedule>, IEnumerable<AttendanceScheduleDTO>>(data);
        }

        public async Task<IEnumerable<AttendanceScheduleDTO>> GetAllByClassId(int id)
        {
            var data = await _db.AttendanceSchedules.Where(x => x.ClassId == id).OrderBy(dt => dt.AttendanceDate).ToListAsync();
            return _mapper.Map<IEnumerable<AttendanceSchedule>, IEnumerable<AttendanceScheduleDTO>>(data);
        }

        //public async Task<IEnumerable<AttendanceScheduleDTO>> GetAllByClassIdTotal(int id) => await _sql.LoadDataSQL<AttendanceScheduleDTO>("SELECT ASched.Id, ASched.ClassId, ASched.ClassTimetableId, ASched.CalculateAttendance, ASched.AttendanceDate, ASched.TimeStart, asched.TimeEnd, aSched.ClassType, asched.RoomId, COUNT(AStud.AttendanceScheduleId) AS TotalStudent, SUM(CASE WHEN AStud.Status = 'present' THEN 1 ELSE 0 END) AS PresentCount, SUM(CASE WHEN AStud.Status = 'absent' THEN 1 ELSE 0 END) AS AbsentCount FROM AttendanceSchedules AS ASched LEFT JOIN AttendanceStudents AS AStud ON AStud.AttendanceScheduleId = ASched.Id join Enrollments as E on E.StudentId = AStud.StudentId WHERE ASched.ClassId = " + id+ " and e.Status in ('Active', 'Pending') GROUP BY ASched.Id, ASched.ClassId, ASched.AttendanceDate, ASched.ClassTimetableId, ASched.CalculateAttendance, ASched.TimeStart, asched.TimeEnd, aSched.ClassType, asched.RoomId order by ASched.AttendanceDate; ");
        
        //public async Task<IEnumerable<AttendanceScheduleDTO>> GetAllByClassIdTotal(int id) => await _sql.LoadDataSQL<AttendanceScheduleDTO>("SELECT ASched.Id, ASched.ClassId, ASched.ClassTimetableId, ASched.CalculateAttendance, ASched.AttendanceDate, ASched.TimeStart, ASched.TimeEnd, ASched.ClassType, ASched.RoomId, COUNT(AStud.StudentId) AS TotalStudent, SUM(CASE WHEN AStud.Status = 'present' THEN 1 ELSE 0 END) AS PresentCount, SUM(CASE WHEN AStud.Status = 'absent' THEN 1 ELSE 0 END) AS AbsentCount FROM AttendanceSchedules AS ASched LEFT JOIN AttendanceStudents AS AStud ON AStud.AttendanceScheduleId = ASched.Id LEFT JOIN Enrollments AS E ON E.StudentId = AStud.StudentId AND E.Status IN('Active', 'Pending') WHERE ASched.ClassId = " + id + " GROUP BY ASched.Id, ASched.ClassId, ASched.AttendanceDate, ASched.ClassTimetableId, ASched.CalculateAttendance, ASched.TimeStart, ASched.TimeEnd, ASched.ClassType, ASched.RoomId ORDER BY ASched.AttendanceDate;");
        
        //public async Task<IEnumerable<AttendanceScheduleDTO>> GetAllByClassIdTotal(int id) => await _sql.LoadDataSQL<AttendanceScheduleDTO>("SELECT ASched.Id, ASched.ClassId, ASched.ClassTimetableId, ASched.CalculateAttendance, ASched.AttendanceDate, ASched.TimeStart, ASched.TimeEnd, ASched.ClassType, ASched.RoomId, COUNT(AStud.StudentId) AS TotalStudent, SUM(CASE WHEN AStud.Status = 'present' THEN 1 ELSE 0 END) AS PresentCount, SUM(CASE WHEN AStud.Status = 'absent' THEN 1 ELSE 0 END) AS AbsentCount FROM AttendanceSchedules AS ASched JOIN AttendanceStudents AS AStud ON AStud.AttendanceScheduleId = ASched.Id JOIN (select ec.StudentId as stdId from EnrollmentClasses ec join Enrollments e on ec.EnrollmentId = e.Id where ec.ClassId = " + id + " and e.Status in ('Active', 'Pending')) as students on students.stdId = AStud.StudentId WHERE ASched.ClassId = " + id + " GROUP BY ASched.Id, ASched.ClassId, ASched.AttendanceDate, ASched.ClassTimetableId, ASched.CalculateAttendance, ASched.TimeStart, ASched.TimeEnd, ASched.ClassType, ASched.RoomId ORDER BY ASched.AttendanceDate;");
        
        //public async Task<IEnumerable<AttendanceScheduleDTO>> GetAllByClassIdTotal(int id) => await _sql.LoadDataSQL<AttendanceScheduleDTO>("SELECT AttendanceSchedules.Id, AttendanceSchedules.ClassId, AttendanceSchedules.ClassTimetableId, AttendanceSchedules.CalculateAttendance, AttendanceSchedules.AttendanceDate, AttendanceSchedules.TimeStart, AttendanceSchedules.TimeEnd, AttendanceSchedules.ClassType, AttendanceSchedules.RoomId, COALESCE(COUNT(AttendanceStudents.StudentId), 0) AS TotalStudent, COALESCE(SUM(CASE WHEN AttendanceStudents.Status = 'present' THEN 1 ELSE 0 END), 0) AS PresentCount, COALESCE(SUM(CASE WHEN AttendanceStudents.Status = 'absent' THEN 1 ELSE 0 END), 0) AS AbsentCount FROM AttendanceSchedules LEFT JOIN AttendanceStudents ON AttendanceSchedules.Id = AttendanceStudents.AttendanceScheduleId JOIN(SELECT ec.StudentId AS stdId, Enrollments.StudentNumber FROM EnrollmentClasses ec JOIN Enrollments ON ec.EnrollmentId = Enrollments.Id WHERE ec.ClassId = "+id+ " AND Enrollments.Status IN('Active', 'Pending')) AS students     ON students.stdId = AttendanceStudents.StudentId WHERE AttendanceSchedules.ClassId = "+id+" GROUP BY AttendanceSchedules.Id, AttendanceSchedules.ClassId, AttendanceSchedules.ClassTimetableId, AttendanceSchedules.CalculateAttendance, AttendanceSchedules.AttendanceDate, AttendanceSchedules.TimeStart, AttendanceSchedules.TimeEnd, AttendanceSchedules.ClassType, AttendanceSchedules.RoomId ORDER BY AttendanceSchedules.AttendanceDate;");
        
        public async Task<IEnumerable<AttendanceScheduleDTO>> GetAllByClassIdTotal(int id) => await _sql.LoadDataSQL<AttendanceScheduleDTO>("SELECT AttendanceSchedules.Id, AttendanceSchedules.ClassId, AttendanceSchedules.ClassTimetableId, AttendanceSchedules.CalculateAttendance, AttendanceSchedules.AttendanceDate, AttendanceSchedules.TimeStart, AttendanceSchedules.TimeEnd, AttendanceSchedules.ClassType, AttendanceSchedules.RoomId, AttendanceSchedules.SubGroup, COALESCE(COUNT(AttendanceStudents.StudentId), 0) AS TotalStudent, COALESCE(SUM(CASE WHEN AttendanceStudents.Status != 'Absent' THEN 1 ELSE 0 END), 0) AS PresentCount, COALESCE(SUM(CASE WHEN AttendanceStudents.Status = 'Absent' THEN 1 ELSE 0 END), 0) AS AbsentCount FROM AttendanceSchedules LEFT JOIN AttendanceStudents ON AttendanceSchedules.Id = AttendanceStudents.AttendanceScheduleId LEFT JOIN (SELECT ec.StudentId AS stdId, Enrollments.StudentNumber FROM EnrollmentClasses ec JOIN Enrollments ON ec.EnrollmentId = Enrollments.Id WHERE ec.ClassId = " + id + " AND Enrollments.Status IN('Active', 'Pending')) AS students ON students.stdId = AttendanceStudents.StudentId WHERE AttendanceSchedules.ClassId = "+ id + " GROUP BY AttendanceSchedules.Id, AttendanceSchedules.ClassId, AttendanceSchedules.ClassTimetableId, AttendanceSchedules.CalculateAttendance, AttendanceSchedules.AttendanceDate, AttendanceSchedules.TimeStart, AttendanceSchedules.TimeEnd, AttendanceSchedules.ClassType, AttendanceSchedules.RoomId, AttendanceSchedules.SubGroup ORDER BY AttendanceSchedules.AttendanceDate;");

        public async Task<IEnumerable<AttendanceScheduleDTO>> GetClassTimetableUpdate(int classId, int classtimetable) {
            var data = await _db.AttendanceSchedules.Where(x => x.ClassId == classId && x.ClassTimetableId == classtimetable && x.AttendanceDate > DateTime.Now).OrderBy(dt => dt.AttendanceDate).ToListAsync();
            return _mapper.Map<IEnumerable<AttendanceSchedule>, IEnumerable<AttendanceScheduleDTO>>(data);
        }
        
        public async Task<IEnumerable<AttendanceScheduleDTO>> GetEmptyByClassId(int classId)
        {
            // Schedules that do not have any AttendanceStudents rows yet
            var schedules = await _db.AttendanceSchedules
                .Where(s => s.ClassId == classId)
                .Where(s => !_db.AttendanceStudents.Any(a => a.AttendanceScheduleId == s.Id))
                .OrderBy(s => s.AttendanceDate)
                .ToListAsync();
            return _mapper.Map<IEnumerable<AttendanceSchedule>, IEnumerable<AttendanceScheduleDTO>>(schedules);
        }

        public async Task<AttendanceScheduleDTO> Update(AttendanceScheduleDTO objDTO)
        {
            var objFromDb = await _db.AttendanceSchedules.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
            if (objFromDb != null)
            {
                objFromDb.RoomId = objDTO.RoomId;
                objFromDb.ClassId = objDTO.ClassId;
                objFromDb.AttendanceDate = objDTO.AttendanceDate;
                objFromDb.TimeStart = objDTO.TimeStart;
                objFromDb.TimeEnd = objDTO.TimeEnd;
                objFromDb.Description = objDTO.Description;
                objFromDb.CreatedByUserId = objDTO.CreatedByUserId;
                objFromDb.CreatedDate = objDTO.CreatedDate;
                objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;
                objFromDb.UpdatedDate = objDTO.UpdatedDate;
                objFromDb.ClassTimetableId = objDTO.ClassTimetableId;
                objFromDb.CalculateAttendance = objDTO.CalculateAttendance;
                objFromDb.ClassType = objDTO.ClassType;
                objFromDb.SubGroup = objDTO.SubGroup;

                _db.AttendanceSchedules.Update(objFromDb);
                await _db.SaveChangesAsync();
                return _mapper.Map<AttendanceSchedule, AttendanceScheduleDTO>(objFromDb);
            }
            return objDTO;
        }
    }
}
