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
    public class TVETClassAttendanceRepository : ITVETClassAttendanceRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;
        private readonly ISqlDataAccess _sql;

        public TVETClassAttendanceRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper, ISqlDataAccess sql)
        {
            _context = context;
            _mapper = mapper;
            _sql = sql;
        }
        public async Task<TVETClassAttendanceDTO> Create(TVETClassAttendanceDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = _mapper.Map<TVETClassAttendanceDTO, TVETClassAttendance>(objDTO);
                var addeddObj = _db.Add(obj);
                await _db.SaveChangesAsync();
                return _mapper.Map<TVETClassAttendance, TVETClassAttendanceDTO>(addeddObj.Entity);
            }
        }

        public async Task<int> DeleteByTVETClassScheduleId(int TVETClassScheduleId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.TVETClassAttendances.FirstOrDefaultAsync(u => u.TVETScheduleId == TVETClassScheduleId);
                if (obj != null)
                {
                    _db.TVETClassAttendances.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }
        }

        public Task<IEnumerable<TVETClassAttendanceDTO>> GetAllByTVETClassSchedule(int classId, int classScheduleId) => _sql.LoadDataSQL<TVETClassAttendanceDTO>("SELECT ats.Id, ats.TVETScheduleId, ATS.TVETStudentId, students.Name as StudentName, ats.Status, ats.Reasons, totalPresent.totalPre AS totalPresent, totalAbsent.totalAbs AS totalAbsent, class.totalclass AS totalClass, CASE WHEN class.totalclass > 0 THEN CAST(CAST(totalPresent.totalPre AS decimal) / CAST(class.totalclass AS decimal) * 100 AS decimal (5, 0)) ELSE 0 END AS PercentagePresent, CASE WHEN class.totalclass > 0 THEN CAST(CAST(totalAbsent.totalAbs AS decimal) / CAST(class.totalclass AS decimal) * 100 AS decimal (5, 0)) ELSE 0 END AS PercentageAbsent FROM TVETClassSchedules JOIN TVETClassAttendances ATS ON ATS.TVETScheduleId = TVETClassSchedules.Id JOIN TVETStudents students ON students.Id = ATS.TVETStudentId CROSS APPLY(SELECT COUNT(TVETClassAttendances.Status) AS totalPre FROM TVETClassSchedules JOIN TVETClassAttendances ON TVETClassAttendances.TVETScheduleId = TVETClassSchedules.Id WHERE TVETClassSchedules.ClassId = " + classId + " AND TVETClassAttendances.TVETStudentId = ATS.TVETStudentId AND TVETClassAttendances.Status IN ('Present', 'Absent with reason')) totalPresent CROSS APPLY(SELECT COUNT(TVETClassAttendances.Status) AS totalAbs FROM TVETClassSchedules JOIN TVETClassAttendances ON TVETClassAttendances.TVETScheduleId = TVETClassSchedules.Id WHERE TVETClassSchedules.ClassId = " + classId + " AND TVETClassAttendances.TVETStudentId = ATS.TVETStudentId AND TVETClassAttendances.Status IN ('Absent')) totalAbsent CROSS APPLY(SELECT COUNT(ClassId) AS totalclass FROM TVETClassSchedules WHERE ClassId = " + classId + ") class WHERE TVETClassSchedules.ClassId = " + classId + " AND TVETClassSchedules.Id = " + classScheduleId + " GROUP BY ATS.TVETStudentId,students.Name, totalPresent.totalPre, totalAbsent.totalAbs, ats.Status, ats.Reasons, class.totalclass, ats.Id, ats.TVETScheduleId");

        public async Task<TVETClassAttendanceDTO> GetIdByTVETStudentAttendanceId(int studentid, int attendanceScheduleid)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.TVETClassAttendances.FirstOrDefaultAsync(u => u.TVETStudentId == studentid && u.TVETScheduleId == attendanceScheduleid);
                if (obj != null)
                {
                    return _mapper.Map<TVETClassAttendance, TVETClassAttendanceDTO>(obj);
                }
                return new TVETClassAttendanceDTO();
            }
        }

        public async Task<TVETClassAttendanceDTO> Update(TVETClassAttendanceDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.TVETClassAttendances.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objFromDb.TVETScheduleId = objDTO.TVETScheduleId;
                    objFromDb.TVETStudentId = objDTO.TVETStudentId;
                    // TVETEnrollmentId is set when the row is created and never changes (the class pages update rows read without it)
                    objFromDb.Status = objDTO.Status;
                    objFromDb.Reasons = objDTO.Reasons;
                    objFromDb.Remarks = objDTO.Remarks;
                    objFromDb.CreatedByUserId = objDTO.CreatedByUserId;
                    objFromDb.CreatedDate = objDTO.CreatedDate;
                    objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;
                    objFromDb.UpdatedDate = objDTO.UpdatedDate;

                    _db.TVETClassAttendances.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<TVETClassAttendance, TVETClassAttendanceDTO>(objFromDb);
                }
                return objDTO;
            }
        }

        public async Task<string> SendAbsenteeEmail(int classcheduleId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();

            // Fetch class info
            //var classInfo = await _db.TVETClassSchedules.FindAsync(classcheduleId);
            var classInfo = await _db.TVETClassSchedules
                .Where(cs => cs.Id == classcheduleId)
                .Join(
                    _db.TVETClasses, // The table to join with
                    schedule => schedule.ClassId, // Foreign key in `TVETClassSchedules`
                    tvetClass => tvetClass.Id, // Primary key in `TVETClasses`
                    (schedule, tvetClass) => new
                    {
                        schedule.Id,
                        DateFormat = schedule.ClassDate.ToString("dd-MM-yyyy"),
                        ClassName = tvetClass.Name // Assuming the class name column is `Name`
                    }
                )
                .FirstOrDefaultAsync();

            if (classInfo == null)
                return null;

            // Fetch absent students: the name from the person, the student number from the enrollment the row was taken under
            var absentStudents = await (from attendance in _db.TVETClassAttendances
                                        where attendance.TVETScheduleId == classcheduleId && attendance.Status == "Absent"
                                        join student in _db.TVETStudents on attendance.TVETStudentId equals student.Id
                                        join enrollment in _db.TVETEnrollments on attendance.TVETEnrollmentId equals (int?)enrollment.Id into enrollments
                                        from enrollment in enrollments.DefaultIfEmpty()
                                        select new
                                        {
                                            StudentNumber = enrollment == null ? null : enrollment.StudentNumber,
                                            StudentName = student.Name
                                        })
                                       .ToListAsync();

            if (!absentStudents.Any())
                return null;

            // Generate the email body
            var emailBody = $"Class: {WebUtility.HtmlEncode(classInfo.ClassName)}<br>Date: {classInfo.DateFormat}<br><br>Absent Students:<br>";
            emailBody += string.Join("<br>", absentStudents.Select(s => $"{WebUtility.HtmlEncode(s.StudentNumber)} - {WebUtility.HtmlEncode(s.StudentName)}"));

            return emailBody;
        }

        public async Task<IEnumerable<TVETClassAttendanceDTO>> GetTVETReportAttendance(int classId) => await _sql.LoadDataSQL<TVETClassAttendanceDTO>("SELECT ASched.Id, ASched.ClassDate, ASched.ClassStart, ASched.ClassEnd, ASched.RoomId, AStud.TVETStudentId, AStud.Status, stu.Name AS StudentName, totalPresent.totalPre AS totalPresent, totalAbsent.totalAbs AS totalAbsent, CASE WHEN class.totalclass > 0 THEN CAST(CAST(totalPresent.totalPre AS decimal) / CAST(class.totalclass AS decimal) * 100 AS decimal (5,0)) ELSE 0 END AS PercentagePresent, CASE WHEN class.totalclass > 0 THEN CAST(CAST(totalAbsent.totalAbs AS decimal) / CAST(class.totalclass AS decimal) * 100 AS decimal (5,0)) ELSE 0 END AS PercentageAbsent FROM TVETClassSchedules AS ASched LEFT JOIN TVETClassAttendances AS AStud ON AStud.TVETScheduleId = ASched.Id JOIN TVETStudents stu     ON AStud.TVETStudentId = stu.Id CROSS APPLY (SELECT COUNT(TVETClassAttendances.Status) AS totalPre FROM TVETClassSchedules JOIN TVETClassAttendances ON TVETClassAttendances.TVETScheduleId = TVETClassSchedules.Id WHERE TVETClassSchedules.ClassId = " + classId+" AND TVETClassAttendances.TVETStudentId = AStud.TVETStudentId AND TVETClassAttendances.Status IN ('Present', 'Absent with reason')) totalPresent CROSS APPLY(SELECT COUNT(TVETClassAttendances.Status) AS totalAbs FROM TVETClassSchedules JOIN TVETClassAttendances ON TVETClassAttendances.TVETScheduleId = TVETClassSchedules.Id WHERE TVETClassSchedules.ClassId = "+classId+" AND TVETClassAttendances.TVETStudentId = AStud.TVETStudentId AND TVETClassAttendances.Status IN ('Absent')) totalAbsent CROSS APPLY(SELECT COUNT(ClassId) AS totalclass FROM TVETClassSchedules WHERE ClassId = "+ classId + ") class WHERE ASched.ClassId = "+ classId + " GROUP BY ASched.Id, ASched.ClassDate, ASched.ClassStart, ASched.ClassEnd, AStud.TVETStudentId, AStud.Status, ASched.RoomId, stu.Name, totalPresent.totalPre, totalAbsent.totalAbs, class.totalclass ORDER BY ASched.ClassDate, stu.Name;");
        
        public async Task<IEnumerable<TVETClassAttendanceDTO>> GetTVETReportAttendanceByDate(int classId, int month) => await _sql.LoadDataSQL<TVETClassAttendanceDTO>("SELECT ASched.Id, ASched.ClassDate, ASched.ClassStart, ASched.ClassEnd, ASched.RoomId, AStud.TVETStudentId, AStud.Status, stu.Name AS StudentName, totalPresent.totalPre AS totalPresent, totalAbsent.totalAbs AS totalAbsent, CASE WHEN class.totalclass > 0 THEN CAST(CAST(totalPresent.totalPre AS decimal) / CAST(class.totalclass AS decimal) * 100 AS decimal (5,0)) ELSE 0 END AS PercentagePresent, CASE WHEN class.totalclass > 0 THEN CAST(CAST(totalAbsent.totalAbs AS decimal) / CAST(class.totalclass AS decimal) * 100 AS decimal (5,0)) ELSE 0 END AS PercentageAbsent FROM TVETClassSchedules AS ASched LEFT JOIN TVETClassAttendances AS AStud ON AStud.TVETScheduleId = ASched.Id JOIN TVETStudents stu ON AStud.TVETStudentId = stu.Id CROSS APPLY (SELECT COUNT(TVETClassAttendances.Status) AS totalPre FROM TVETClassSchedules JOIN TVETClassAttendances ON TVETClassAttendances.TVETScheduleId = TVETClassSchedules.Id WHERE TVETClassSchedules.ClassId = " + classId+ " and MONTH(TVETClassSchedules.ClassDate) = "+ month + " AND TVETClassAttendances.TVETStudentId = AStud.TVETStudentId AND TVETClassAttendances.Status IN ('Present', 'Absent with reason')) totalPresent CROSS APPLY(SELECT COUNT(TVETClassAttendances.Status) AS totalAbs FROM TVETClassSchedules JOIN TVETClassAttendances ON TVETClassAttendances.TVETScheduleId = TVETClassSchedules.Id WHERE TVETClassSchedules.ClassId = " + classId+ " and MONTH(TVETClassSchedules.ClassDate) = "+ month+" AND TVETClassAttendances.TVETStudentId = AStud.TVETStudentId AND TVETClassAttendances.Status IN ('Absent')) totalAbsent CROSS APPLY( SELECT COUNT(ClassId) AS totalclass FROM TVETClassSchedules WHERE ClassId = "+classId+" and MONTH(TVETClassSchedules.ClassDate) = "+ month+") class WHERE ASched.ClassId = " + classId+" AND MONTH(ASched.ClassDate) = "+ month+" GROUP BY ASched.Id, ASched.ClassDate, ASched.ClassStart, ASched.ClassEnd, AStud.TVETStudentId, AStud.Status, ASched.RoomId, stu.Name, totalPresent.totalPre, totalAbsent.totalAbs, class.totalclass ORDER BY ASched.ClassDate,stu.Name;");
        
        //public async Task<IEnumerable<TVETClassAttendanceDTO>> GetTVETReportAttendanceByStudent(int studentId) => await _sql.LoadDataSQL<TVETClassAttendanceDTO>("SELECT stu.Id AS StudentId, stu.Name AS StudentName, c.Name AS ClassName, s.ClassDate, s.ClassStart, s.ClassEnd, a.Status AS AttendanceStatus, a.Reasons, a.Remarks FROM TVETClassSchedules s INNER JOIN TVETClasses c ON s.ClassId = c.Id LEFT JOIN TVETClassAttendances a ON a.TVETScheduleId = s.Id LEFT JOIN TVETStudents stu ON a.TVETStudentId = stu.Id INNER JOIN TVETCompanies com ON c.TVETCompanyId = com.Id WHERE stu.Id = " + studentId + " ORDER BY s.ClassDate ASC;");
    }
}
