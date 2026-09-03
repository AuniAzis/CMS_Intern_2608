using AutoMapper;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_DataAccess.Dapper.DataDataAccess;
using CMS_DataAccess.Data;
using CMS_Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Azure.Storage.Blobs.Models;
using Stripe;

namespace CMS_Business.Repository
{
    public class SLDNClassAttendanceRepository : ISLDNClassAttendanceRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;
        private readonly ISqlDataAccess _sql;

        public SLDNClassAttendanceRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper, ISqlDataAccess sql)
        {
            _context = context;
            _mapper = mapper;
            _sql = sql;
        }
        public async Task<SLDNClassAttendanceDTO> Create(SLDNClassAttendanceDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = _mapper.Map<SLDNClassAttendanceDTO, SLDNClassAttendance>(objDTO);
                var addeddObj = _db.Add(obj);
                await _db.SaveChangesAsync();
                return _mapper.Map<SLDNClassAttendance, SLDNClassAttendanceDTO>(addeddObj.Entity);
            }
        }

        public async Task<int> DeleteBySLDNClassScheduleId(int SLDNClassScheduleId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.SLDNClassAttendances.FirstOrDefaultAsync(u => u.SLDNScheduleId == SLDNClassScheduleId);
                if (obj != null)
                {
                    _db.SLDNClassAttendances.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }
        }

        public Task<IEnumerable<SLDNClassAttendanceDTO>> GetAllBySLDNClassSchedule(int classId, int classScheduleId) => _sql.LoadDataSQL<SLDNClassAttendanceDTO>("SELECT ats.Id, ats.SLDNScheduleId, ATS.SLDNStudentId, students.Name as StudentName, ats.Status, ats.Reasons, totalPresent.totalPre AS totalPresent, totalAbsent.totalAbs AS totalAbsent, class.totalclass AS totalClass, CASE WHEN class.totalclass > 0 THEN CAST(CAST(totalPresent.totalPre AS decimal) / CAST(class.totalclass AS decimal) * 100 AS decimal (5, 0)) ELSE 0 END AS PercentagePresent, CASE WHEN class.totalclass > 0 THEN CAST(CAST(totalAbsent.totalAbs AS decimal) / CAST(class.totalclass AS decimal) * 100 AS decimal (5, 0)) ELSE 0 END AS PercentageAbsent FROM SLDNClassSchedules JOIN SLDNClassAttendances ATS ON ATS.SLDNScheduleId = SLDNClassSchedules.Id JOIN SLDNStudents students ON students.Id = ATS.SLDNStudentId CROSS APPLY(SELECT COUNT(SLDNClassAttendances.Status) AS totalPre FROM SLDNClassSchedules JOIN SLDNClassAttendances ON SLDNClassAttendances.SLDNScheduleId = SLDNClassSchedules.Id WHERE SLDNClassSchedules.ClassId = " + classId + " AND SLDNClassAttendances.SLDNStudentId = ATS.SLDNStudentId AND SLDNClassAttendances.Status IN ('Present', 'Absent with reason')) totalPresent CROSS APPLY(SELECT COUNT(SLDNClassAttendances.Status) AS totalAbs FROM SLDNClassSchedules JOIN SLDNClassAttendances ON SLDNClassAttendances.SLDNScheduleId = SLDNClassSchedules.Id WHERE SLDNClassSchedules.ClassId = " + classId + " AND SLDNClassAttendances.SLDNStudentId = ATS.SLDNStudentId AND SLDNClassAttendances.Status IN ('Absent')) totalAbsent CROSS APPLY(SELECT COUNT(ClassId) AS totalclass FROM SLDNClassSchedules WHERE ClassId = " + classId + ") class WHERE SLDNClassSchedules.ClassId = " + classId + " AND SLDNClassSchedules.Id = " + classScheduleId + " GROUP BY ATS.SLDNStudentId,students.Name, totalPresent.totalPre, totalAbsent.totalAbs, ats.Status, ats.Reasons, class.totalclass, ats.Id, ats.SLDNScheduleId");

        public async Task<SLDNClassAttendanceDTO> GetIdBySLDNStudentAttendanceId(int studentid, int attendanceScheduleid)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.SLDNClassAttendances.FirstOrDefaultAsync(u => u.SLDNStudentId == studentid && u.SLDNScheduleId == attendanceScheduleid);
                if (obj != null)
                {
                    return _mapper.Map<SLDNClassAttendance, SLDNClassAttendanceDTO>(obj);
                }
                return new SLDNClassAttendanceDTO();
            }
        }

        public async Task<SLDNClassAttendanceDTO> Update(SLDNClassAttendanceDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.SLDNClassAttendances.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objFromDb.SLDNScheduleId = objDTO.SLDNScheduleId;
                    objFromDb.SLDNStudentId = objDTO.SLDNStudentId;
                    objFromDb.Status = objDTO.Status;
                    objFromDb.Reasons = objDTO.Reasons;
                    objFromDb.Remarks = objDTO.Remarks;
                    objFromDb.CreatedByUserId = objDTO.CreatedByUserId;
                    objFromDb.CreatedDate = objDTO.CreatedDate;
                    objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;
                    objFromDb.UpdatedDate = objDTO.UpdatedDate;

                    _db.SLDNClassAttendances.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<SLDNClassAttendance, SLDNClassAttendanceDTO>(objFromDb);
                }
                return objDTO;
            }
        }

        public async Task<string> SendAbsenteeEmail(int classcheduleId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();

            // Fetch class info
            //var classInfo = await _db.SLDNClassSchedules.FindAsync(classcheduleId);
            var classInfo = await _db.SLDNClassSchedules
                .Where(cs => cs.Id == classcheduleId)
                .Join(
                    _db.SLDNClasses, // The table to join with
                    schedule => schedule.ClassId, // Foreign key in `SLDNClassSchedules`
                    sldnClass => sldnClass.Id, // Primary key in `SLDNClasses`
                    (schedule, sldnClass) => new
                    {
                        schedule.Id,
                        DateFormat = schedule.ClassDate.ToString("dd-MM-yyyy"),
                        ClassName = sldnClass.Name // Assuming the class name column is `Name`
                    }
                )
                .FirstOrDefaultAsync();

            if (classInfo == null)
                return null;

            // Fetch absent students
            var absentStudents = await _db.SLDNClassAttendances
                .Where(a => a.SLDNScheduleId == classcheduleId && a.Status == "Absent")
                .Join(
                    _db.SLDNStudents, // The student table
                    attendance => attendance.SLDNStudentId, // Foreign key from the attendance table
                    student => student.Id, // Primary key from the student table
                    (attendance, student) => new
                    {
                        StudentNumber = student.StudentId,
                        StudentName = student.Name // Assuming the student name column is `Name`
                    }
                )
                .ToListAsync();

            if (!absentStudents.Any())
                return null;

            // Generate the email body
            var emailBody = $"Class: {classInfo.ClassName}<br>Date: {classInfo.DateFormat}<br><br>Absent Students:<br>";
            emailBody += string.Join("<br>", absentStudents.Select(s => $"{s.StudentNumber} - {s.StudentName}"));

            return emailBody;
        }

        public async Task<IEnumerable<SLDNClassAttendanceDTO>> GetSLDNReportAttendance(int classId) => await _sql.LoadDataSQL<SLDNClassAttendanceDTO>("SELECT ASched.Id, ASched.ClassDate, ASched.ClassStart, ASched.ClassEnd, ASched.RoomId, AStud.SLDNStudentId, AStud.Status, stu.Name AS StudentName, totalPresent.totalPre AS totalPresent, totalAbsent.totalAbs AS totalAbsent, CASE WHEN class.totalclass > 0 THEN CAST(CAST(totalPresent.totalPre AS decimal) / CAST(class.totalclass AS decimal) * 100 AS decimal (5,0)) ELSE 0 END AS PercentagePresent, CASE WHEN class.totalclass > 0 THEN CAST(CAST(totalAbsent.totalAbs AS decimal) / CAST(class.totalclass AS decimal) * 100 AS decimal (5,0)) ELSE 0 END AS PercentageAbsent FROM SLDNClassSchedules AS ASched LEFT JOIN SLDNClassAttendances AS AStud ON AStud.SLDNScheduleId = ASched.Id JOIN SLDNStudents stu     ON AStud.SLDNStudentId = stu.Id CROSS APPLY (SELECT COUNT(SLDNClassAttendances.Status) AS totalPre FROM SLDNClassSchedules JOIN SLDNClassAttendances ON SLDNClassAttendances.SLDNScheduleId = SLDNClassSchedules.Id WHERE SLDNClassSchedules.ClassId = " + classId+" AND SLDNClassAttendances.SLDNStudentId = AStud.SLDNStudentId AND SLDNClassAttendances.Status IN ('Present', 'Absent with reason')) totalPresent CROSS APPLY(SELECT COUNT(SLDNClassAttendances.Status) AS totalAbs FROM SLDNClassSchedules JOIN SLDNClassAttendances ON SLDNClassAttendances.SLDNScheduleId = SLDNClassSchedules.Id WHERE SLDNClassSchedules.ClassId = "+classId+" AND SLDNClassAttendances.SLDNStudentId = AStud.SLDNStudentId AND SLDNClassAttendances.Status IN ('Absent')) totalAbsent CROSS APPLY(SELECT COUNT(ClassId) AS totalclass FROM SLDNClassSchedules WHERE ClassId = "+ classId + ") class WHERE ASched.ClassId = "+ classId + " GROUP BY ASched.Id, ASched.ClassDate, ASched.ClassStart, ASched.ClassEnd, AStud.SLDNStudentId, AStud.Status, ASched.RoomId, stu.Name, totalPresent.totalPre, totalAbsent.totalAbs, class.totalclass ORDER BY ASched.ClassDate, stu.Name;");
        
        public async Task<IEnumerable<SLDNClassAttendanceDTO>> GetSLDNReportAttendanceByDate(int classId, int month) => await _sql.LoadDataSQL<SLDNClassAttendanceDTO>("SELECT ASched.Id, ASched.ClassDate, ASched.ClassStart, ASched.ClassEnd, ASched.RoomId, AStud.SLDNStudentId, AStud.Status, stu.Name AS StudentName, totalPresent.totalPre AS totalPresent, totalAbsent.totalAbs AS totalAbsent, CASE WHEN class.totalclass > 0 THEN CAST(CAST(totalPresent.totalPre AS decimal) / CAST(class.totalclass AS decimal) * 100 AS decimal (5,0)) ELSE 0 END AS PercentagePresent, CASE WHEN class.totalclass > 0 THEN CAST(CAST(totalAbsent.totalAbs AS decimal) / CAST(class.totalclass AS decimal) * 100 AS decimal (5,0)) ELSE 0 END AS PercentageAbsent FROM SLDNClassSchedules AS ASched LEFT JOIN SLDNClassAttendances AS AStud ON AStud.SLDNScheduleId = ASched.Id JOIN SLDNStudents stu ON AStud.SLDNStudentId = stu.Id CROSS APPLY (SELECT COUNT(SLDNClassAttendances.Status) AS totalPre FROM SLDNClassSchedules JOIN SLDNClassAttendances ON SLDNClassAttendances.SLDNScheduleId = SLDNClassSchedules.Id WHERE SLDNClassSchedules.ClassId = " + classId+ " and MONTH(SLDNClassSchedules.ClassDate) = "+ month + " AND SLDNClassAttendances.SLDNStudentId = AStud.SLDNStudentId AND SLDNClassAttendances.Status IN ('Present', 'Absent with reason')) totalPresent CROSS APPLY(SELECT COUNT(SLDNClassAttendances.Status) AS totalAbs FROM SLDNClassSchedules JOIN SLDNClassAttendances ON SLDNClassAttendances.SLDNScheduleId = SLDNClassSchedules.Id WHERE SLDNClassSchedules.ClassId = " + classId+ " and MONTH(SLDNClassSchedules.ClassDate) = "+ month+" AND SLDNClassAttendances.SLDNStudentId = AStud.SLDNStudentId AND SLDNClassAttendances.Status IN ('Absent')) totalAbsent CROSS APPLY( SELECT COUNT(ClassId) AS totalclass FROM SLDNClassSchedules WHERE ClassId = "+classId+" and MONTH(SLDNClassSchedules.ClassDate) = "+ month+") class WHERE ASched.ClassId = " + classId+" AND MONTH(ASched.ClassDate) = "+ month+" GROUP BY ASched.Id, ASched.ClassDate, ASched.ClassStart, ASched.ClassEnd, AStud.SLDNStudentId, AStud.Status, ASched.RoomId, stu.Name, totalPresent.totalPre, totalAbsent.totalAbs, class.totalclass ORDER BY ASched.ClassDate,stu.Name;");
        
        //public async Task<IEnumerable<SLDNClassAttendanceDTO>> GetSLDNReportAttendanceByStudent(int studentId) => await _sql.LoadDataSQL<SLDNClassAttendanceDTO>("SELECT stu.Id AS StudentId, stu.Name AS StudentName, c.Name AS ClassName, s.ClassDate, s.ClassStart, s.ClassEnd, a.Status AS AttendanceStatus, a.Reasons, a.Remarks FROM SLDNClassSchedules s INNER JOIN SLDNClasses c ON s.ClassId = c.Id LEFT JOIN SLDNClassAttendances a ON a.SLDNScheduleId = s.Id LEFT JOIN SLDNStudents stu ON a.SLDNStudentId = stu.Id INNER JOIN SLDNCompanies com ON c.SLDNCompanyId = com.Id WHERE stu.Id = " + studentId + " ORDER BY s.ClassDate ASC;");
    }
}
