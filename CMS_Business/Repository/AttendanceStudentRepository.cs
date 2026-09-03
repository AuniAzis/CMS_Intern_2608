using AutoMapper;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess.Data;
using CMS_DataAccess;
using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using CMS_DataAccess.Dapper.DataDataAccess;
using Stripe;
using Azure.Storage.Blobs.Models;
using System.Text.RegularExpressions;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace CMS_Business.Repository
{
    public class AttendanceStudentRepository : IAttendanceStudentRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;
        private readonly ISqlDataAccess _sql;

        public AttendanceStudentRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper, ISqlDataAccess sql)
        {
            _context = context;
            _mapper = mapper;
            _sql = sql;
        }

        public async Task<AttendanceStudentDTO> Create(AttendanceStudentDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = _mapper.Map<AttendanceStudentDTO, AttendanceStudent>(objDTO);
                var addeddObj = _db.Add(obj);
                await _db.SaveChangesAsync();
                return _mapper.Map<AttendanceStudent, AttendanceStudentDTO>(addeddObj.Entity);
            }

        }

        public async Task CreateBatch(IEnumerable<AttendanceStudentDTO> items)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var entities = items.Select(dto => _mapper.Map<AttendanceStudentDTO, AttendanceStudent>(dto));
                _db.AttendanceStudents.AddRange(entities);
                await _db.SaveChangesAsync();
            }
        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.AttendanceStudents.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    _db.AttendanceStudents.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }
        }

        public async Task<AttendanceStudentDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.AttendanceStudents.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    return _mapper.Map<AttendanceStudent, AttendanceStudentDTO>(obj);
                }
                return new AttendanceStudentDTO();
            }
        }

        public async Task<AttendanceStudentDTO> GetIdByStudentAttendanceId(int studentid, int attendanceScheduleid)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.AttendanceStudents.FirstOrDefaultAsync(u => u.StudentId == studentid && u.AttendanceScheduleId == attendanceScheduleid);
                if (obj != null)
                {
                    return _mapper.Map<AttendanceStudent, AttendanceStudentDTO>(obj);
                }
                return new AttendanceStudentDTO();
            }
        }

        public async Task<IEnumerable<AttendanceStudentDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.AttendanceStudents.ToListAsync();
                return _mapper.Map<IEnumerable<AttendanceStudent>, IEnumerable<AttendanceStudentDTO>>(data);
            }
        }

        //public Task<IEnumerable<AttendanceStudentDTO>> GetAllStudentByClassId(int classId)
        //{
        //    var data = await _db.Classes.Where(x => x.CourseId == courseId && x.SemesterId == semId).ToListAsync();
        //    return _mapper.Map<IEnumerable<Class>, IEnumerable<ClassDTO>>(data);
        //}

        public async Task<AttendanceStudentDTO> Update(AttendanceStudentDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.AttendanceStudents.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objFromDb.AttendanceScheduleId = objDTO.AttendanceScheduleId;
                    objFromDb.StudentId = objDTO.StudentId;
                    objFromDb.Status = objDTO.Status;
                    objFromDb.WithDoc = objDTO.WithDoc;
                    objFromDb.DocFileName = objDTO.DocFileName;
                    objFromDb.Comment = objDTO.Comment;
                    objFromDb.CreatedByUserId = objDTO.CreatedByUserId;
                    objFromDb.CreatedDate = objDTO.CreatedDate;
                    objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;
                    objFromDb.UpdatedDate = objDTO.UpdatedDate;

                    _db.AttendanceStudents.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<AttendanceStudent, AttendanceStudentDTO>(objFromDb);
                }
                return objDTO;
            }
        }

        public async Task<IEnumerable<AttendanceStudentDTO>> GenerateStudentList(int studentid)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await (from l in _db.AttendanceStudents
                                  select new AttendanceStudent
                                  {
                                      AttendanceScheduleId = l.Id,
                                      StudentId = studentid
                                  }).ToListAsync();
                var obj = _mapper.Map<IEnumerable<AttendanceStudent>, IEnumerable<AttendanceStudentDTO>>(data);
                var newadd = _db.Add(obj);
                return _mapper.Map<IEnumerable<AttendanceStudent>, IEnumerable<AttendanceStudentDTO>>(data);
            }
        }

        public async Task<IEnumerable<AttendanceStudentDTO>> GetAllBy(int studentId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.AttendanceStudents.Where(x => x.StudentId == studentId).ToListAsync();
                return _mapper.Map<IEnumerable<AttendanceStudent>, IEnumerable<AttendanceStudentDTO>>(data);
            }
        }

        public Task<IEnumerable<AttendanceStudentDTO>> GetAllByEnrollment(int studentId)
        {
            throw new NotImplementedException();
        }

        //public async Task<IEnumerable<AttendanceStudentDTO>> GetAllByAttendanceSchedule(int attendanceScheduleId)
        //{
        //    using ApplicationDbContext _db = _context.CreateDbContext();
        //    {
        //        var data = await _db.AttendanceStudents.Where(x => x.AttendanceScheduleId == attendanceScheduleId).ToListAsync();
        //        return _mapper.Map<IEnumerable<AttendanceStudent>, IEnumerable<AttendanceStudentDTO>>(data);
        //    }
        //}

        //public Task<IEnumerable<AttendanceStudentDTO>> GetAllByAttendanceSchedule(int classId, int attendanceScheduleId) =>
        //    _sql.LoadDataSQL<AttendanceStudentDTO>("SELECT ats.Id, ats.AttendanceScheduleId, ats.WithDoc, ATS.StudentId, ats.Status, Ats.Comment, totoal.totalPresent as totalPresent, class.totalclass as totalClass, CAST(CAST(totoal.totalPresent AS decimal) / CAST(class.totalclass AS decimal) * 100 AS decimal(5,0)) as CurrentPercentage FROM AttendanceSchedules JOIN AttendanceStudents ATS ON ATS.AttendanceScheduleId = AttendanceSchedules.Id cross apply(SELECT COUNT(AttendanceStudents.Status) as totalPresent FROM AttendanceSchedules JOIN AttendanceStudents ON AttendanceStudents.AttendanceScheduleId = AttendanceSchedules.Id WHERE AttendanceSchedules.ClassId = "+ classId + " AND AttendanceStudents.StudentId = ATS.StudentId  AND AttendanceStudents.Status IN('Present', 'Absent with reason')) totoal cross apply(select COUNT(ClassId) as totalclass from AttendanceSchedules where ClassId = " + classId + ") class where AttendanceSchedules.ClassId = " + classId + " and AttendanceSchedules.id = "+ attendanceScheduleId + " group by ATS.StudentId, totoal.totalPresent, ats.Status, ats.Comment, class.totalclass, ats.Id, ats.AttendanceScheduleId, ATS.WithDoc");
        
        public Task<IEnumerable<AttendanceStudentDTO>> GetAllByAttendanceSchedule(int classId, int attendanceScheduleId) =>
            _sql.LoadDataSQL<AttendanceStudentDTO>(@"
                ;WITH StudentGroups AS (
                    SELECT ec.StudentId, ec.SubGroup
                    FROM EnrollmentClasses ec
                    JOIN Enrollments e ON ec.EnrollmentId = e.Id
                    WHERE ec.ClassId = " + classId + @" AND e.Status IN ('Active','Pending')
                ),
                TotalClassesPerStudent AS (
                    SELECT sg.StudentId,
                        COUNT(*) AS totalclass
                    FROM StudentGroups sg
                    JOIN AttendanceSchedules asc2 ON asc2.ClassId = " + classId + @" AND asc2.CalculateAttendance = 1
                    WHERE asc2.SubGroup IS NULL OR asc2.SubGroup = '' OR asc2.SubGroup = sg.SubGroup
                    GROUP BY sg.StudentId
                ),
                StudentSummary AS (
                    SELECT
                        ast.StudentId,
                        COUNT(CASE WHEN ast.Status IN ('Present','Absent with reason','Absent with reason (Approved)') AND asc2.CalculateAttendance = 1
                                   AND (asc2.SubGroup IS NULL OR asc2.SubGroup = '' OR asc2.SubGroup = sg.SubGroup)
                              THEN 1 END) AS totalPre,
                        COUNT(CASE WHEN ast.Status IN ('Absent', 'Absent - Declined') AND asc2.CalculateAttendance = 1
                                   AND (asc2.SubGroup IS NULL OR asc2.SubGroup = '' OR asc2.SubGroup = sg.SubGroup)
                              THEN 1 END) AS totalAbs
                    FROM AttendanceStudents ast
                    JOIN AttendanceSchedules asc2 ON ast.AttendanceScheduleId = asc2.Id
                    JOIN StudentGroups sg ON sg.StudentId = ast.StudentId
                    WHERE asc2.ClassId = " + classId + @"
                    GROUP BY ast.StudentId
                )
                SELECT
                    ats.Id,
                    ats.AttendanceScheduleId,
                    ats.WithDoc,
                    ats.StudentId,
                    students.StudentNumber,
                    ats.Status,
                    ats.Comment,
                    ISNULL(ss.totalPre, 0) AS totalPresent,
                    ISNULL(ss.totalAbs, 0) AS totalAbsent,
                    ISNULL(tc.totalclass, 0) AS totalClass,
                    CASE WHEN ISNULL(tc.totalclass, 0) > 0 THEN CAST(CAST(ISNULL(ss.totalPre, 0) AS decimal) / CAST(tc.totalclass AS decimal) * 100 AS decimal(5,0)) ELSE 0 END AS PercentagePresent,
                    CASE WHEN ISNULL(tc.totalclass, 0) > 0 THEN CAST(CAST(ISNULL(ss.totalAbs, 0) AS decimal) / CAST(tc.totalclass AS decimal) * 100 AS decimal(5,0)) ELSE 0 END AS PercentageAbsent
                FROM AttendanceStudents ats
                JOIN AttendanceSchedules asch ON ats.AttendanceScheduleId = asch.Id
                JOIN (
                    SELECT ec.StudentId AS stdId, e.StudentNumber
                    FROM EnrollmentClasses ec
                    JOIN Enrollments e ON ec.EnrollmentId = e.Id
                    WHERE ec.ClassId = " + classId + @" AND e.Status IN ('Active','Pending')
                ) AS students ON students.stdId = ats.StudentId
                LEFT JOIN StudentSummary ss ON ss.StudentId = ats.StudentId
                LEFT JOIN TotalClassesPerStudent tc ON tc.StudentId = ats.StudentId
                WHERE asch.ClassId = " + classId + @" AND asch.Id = " + attendanceScheduleId + @"
            ");

        //public Task<IEnumerable<AttendanceStudentDTO>> GetAllByStudentClassId(int studentid, int classid) =>
        //    _sql.LoadDataSQL<AttendanceStudentDTO>("SELECT * FROM dbo.AttendanceStudents join dbo.AttendanceSchedules on dbo.AttendanceSchedules.Id = dbo.AttendanceStudents.AttendanceScheduleId where dbo.AttendanceStudents.StudentId = " +studentid+ " and dbo.AttendanceSchedules.ClassId = " +classid+ "order by AttendanceSchedules.AttendanceDate");
        public Task<IEnumerable<AttendanceStudentDTO>> GetAllByStudentClassId(int studentid, int classid) =>
            _sql.LoadDataSQL<AttendanceStudentDTO>("SELECT AttendanceStudents.Id as Id, AttendanceSchedules.ClassType, AttendanceSchedules.AttendanceDate, AttendanceSchedules.TimeStart, AttendanceSchedules.TimeEnd, AttendanceStudents.Status FROM dbo.AttendanceStudents join dbo.AttendanceSchedules on dbo.AttendanceSchedules.Id = dbo.AttendanceStudents.AttendanceScheduleId where dbo.AttendanceStudents.StudentId = " + studentid+ " and dbo.AttendanceSchedules.ClassId = " +classid+ "order by AttendanceSchedules.AttendanceDate");

        public async Task<IEnumerable<AttendanceStudentDTO>> GetByAttendanceSchedule(int attendanceScheduleId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.AttendanceStudents.Where(x => x.AttendanceScheduleId == attendanceScheduleId).ToListAsync();
                return _mapper.Map<IEnumerable<AttendanceStudent>, IEnumerable<AttendanceStudentDTO>>(data);
            }
        }

        public async Task<int> DeleteByAttendanceScheduleId(int scheduleAtteandanceId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.AttendanceStudents.FirstOrDefaultAsync(u => u.AttendanceScheduleId == scheduleAtteandanceId);
                if (obj != null)
                {
                    _db.AttendanceStudents.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }
        }

        //public async Task<IEnumerable<AttendanceStudentDTO>> GetReportAttendance(int classId) => await _sql.LoadDataSQL<AttendanceStudentDTO>("SELECT ASched.Id, ASched.AttendanceDate, ASched.TimeStart, ASched.TimeEnd, ASched.ClassType, ASched.RoomId, AStud.StudentId, AStud.Status, stu.FormalName as StdName, totalPresent.totalPre as totalPresent, totalAbsent.totalAbs as totalAbsent, CASE WHEN class.totalclass > 0 THEN CAST(CAST(totalPresent.totalPre AS decimal) / CAST(class.totalclass AS decimal) * 100 AS decimal(5,0)) ELSE 0 END as PercentagePresent, CASE WHEN class.totalclass > 0 THEN CAST(CAST(totalAbsent.totalAbs AS decimal) / CAST(class.totalclass AS decimal) * 100 AS decimal(5,0)) ELSE 0 END as PercentageAbsent FROM AttendanceSchedules AS ASched LEFT JOIN AttendanceStudents AS AStud ON AStud.AttendanceScheduleId = ASched.Id JOIN (SELECT ec.StudentId as stdId FROM EnrollmentClasses ec JOIN Enrollments ON ec.EnrollmentId = Enrollments.Id WHERE ec.ClassId = " + classId + " AND Enrollments.Status = 'Active') AS enrolledStudents ON enrolledStudents.stdId = AStud.StudentId JOIN Students stu ON AStud.StudentId = stu.Id CROSS APPLY (SELECT COUNT(AttendanceStudents.Status) as totalPre FROM AttendanceSchedules JOIN AttendanceStudents ON AttendanceStudents.AttendanceScheduleId = AttendanceSchedules.Id WHERE AttendanceSchedules.ClassId = " + classId + " AND CalculateAttendance = 1 AND AttendanceStudents.StudentId = AStud.StudentId AND AttendanceStudents.Status IN('Present', 'Absent with reason')) totalPresent CROSS APPLY (SELECT COUNT(AttendanceStudents.Status) as totalAbs FROM AttendanceSchedules JOIN AttendanceStudents ON AttendanceStudents.AttendanceScheduleId = AttendanceSchedules.Id WHERE AttendanceSchedules.ClassId = " + classId + " AND CalculateAttendance = 1 AND AttendanceStudents.StudentId = AStud.StudentId AND AttendanceStudents.Status IN('Absent')) totalAbsent CROSS APPLY (SELECT COUNT(ClassId) as totalclass from AttendanceSchedules where ClassId = " + classId + " AND CalculateAttendance = 1) class WHERE ASched.ClassId = " + classId + " GROUP BY ASched.Id, ASched.AttendanceDate, ASched.TimeStart, ASched.TimeEnd, ASched.ClassType, AStud.StudentId, AStud.Status, ASched.RoomId, stu.FormalName, totalPresent.totalPre, totalAbsent.totalAbs, class.totalclass ORDER BY ASched.AttendanceDate, stu.FormalName;");
        
        //test on 29/7/2025
        public async Task<IEnumerable<AttendanceStudentDTO>> GetReportAttendance(int classId) => await _sql.LoadDataSQL<AttendanceStudentDTO>(@"
            WITH EnrolledStudents AS (
                SELECT ec.StudentId, ec.SubGroup
                FROM EnrollmentClasses ec
                JOIN Enrollments e ON ec.EnrollmentId = e.Id
                WHERE ec.ClassId = " + classId + @" AND e.Status = 'Active'
            ),
            Schedules AS (
                SELECT * FROM AttendanceSchedules WHERE ClassId = " + classId + @"
            ),
            AllStudentSchedulePairs AS (
                SELECT s.Id AS ScheduleId, s.AttendanceDate, s.TimeStart, s.TimeEnd, s.ClassType, s.RoomId, es.StudentId
                FROM Schedules s
                JOIN EnrolledStudents es ON (s.SubGroup IS NULL OR s.SubGroup = '' OR s.SubGroup = es.SubGroup)
            ),
            StudentAttendance AS (
                SELECT ass.ScheduleId, ass.AttendanceDate, ass.TimeStart, ass.TimeEnd, ass.ClassType, ass.RoomId, ass.StudentId,
                    stu.FormalName AS StdName,
                    ast.Id AS AttendanceStudentId, ast.Comment, ast.WithDoc, ast.DocFileName,
                    ISNULL(ast.Status, CASE WHEN ass.AttendanceDate < CAST(GETDATE() AS DATE) THEN 'Absent' ELSE NULL END) AS FinalStatus
                FROM AllStudentSchedulePairs ass
                LEFT JOIN AttendanceStudents ast ON ast.AttendanceScheduleId = ass.ScheduleId AND ast.StudentId = ass.StudentId
                JOIN Students stu ON ass.StudentId = stu.Id
            ),
            TotalClassesPerStudent AS (
                SELECT es.StudentId, COUNT(*) AS totalclass
                FROM Schedules s
                JOIN EnrolledStudents es ON (s.SubGroup IS NULL OR s.SubGroup = '' OR s.SubGroup = es.SubGroup)
                WHERE s.CalculateAttendance = 1
                GROUP BY es.StudentId
            ),
            StudentAttendanceSummary AS (
                SELECT sa.StudentId,
                    COUNT(CASE WHEN sa.FinalStatus IN ('Present', 'Absent with reason', 'Absent with reason (Approved)') THEN 1 END) AS totalPre,
                    COUNT(CASE WHEN sa.FinalStatus = 'Absent' THEN 1 END) AS totalAbs
                FROM StudentAttendance sa
                JOIN Schedules s ON sa.ScheduleId = s.Id
                WHERE s.CalculateAttendance = 1
                GROUP BY sa.StudentId
            )
            SELECT sa.ScheduleId, sa.AttendanceDate, sa.TimeStart, sa.TimeEnd, sa.ClassType, sa.RoomId, sa.StudentId,
                sa.FinalStatus AS Status, sa.StdName,
                sa.AttendanceStudentId AS Id, sa.Comment, sa.WithDoc, sa.DocFileName,
                ISNULL(sas.totalPre, 0) AS totalPresent,
                ISNULL(sas.totalAbs, 0) AS totalAbsent,
                CASE WHEN ISNULL(tc.totalclass, 0) > 0 THEN CAST(CAST(ISNULL(sas.totalPre, 0) AS decimal) / CAST(tc.totalclass AS decimal) * 100 AS decimal(5,0)) ELSE 0 END AS PercentagePresent,
                CASE WHEN ISNULL(tc.totalclass, 0) > 0 THEN CAST(CAST(ISNULL(sas.totalAbs, 0) AS decimal) / CAST(tc.totalclass AS decimal) * 100 AS decimal(5,0)) ELSE 0 END AS PercentageAbsent
            FROM StudentAttendance sa
            LEFT JOIN StudentAttendanceSummary sas ON sa.StudentId = sas.StudentId
            LEFT JOIN TotalClassesPerStudent tc ON tc.StudentId = sa.StudentId
            ORDER BY sa.AttendanceDate, sa.StdName;");

        // Variant that keeps NULL statuses (no auto absent conversion)
        public async Task<IEnumerable<AttendanceStudentDTO>> GetReportAttendanceNoAutoAbsent(int classId) => await _sql.LoadDataSQL<AttendanceStudentDTO>(@"
            WITH EnrolledStudents AS (
                SELECT ec.StudentId, ec.SubGroup
                FROM EnrollmentClasses ec
                JOIN Enrollments e ON ec.EnrollmentId = e.Id
                WHERE ec.ClassId = " + classId + @" AND e.Status = 'Active'
            ),
            Schedules AS (
                SELECT * FROM AttendanceSchedules WHERE ClassId = " + classId + @"
            ),
            AllStudentSchedulePairs AS (
                SELECT s.Id AS ScheduleId, s.AttendanceDate, s.TimeStart, s.TimeEnd, s.ClassType, s.RoomId, es.StudentId
                FROM Schedules s
                JOIN EnrolledStudents es ON (s.SubGroup IS NULL OR s.SubGroup = '' OR s.SubGroup = es.SubGroup)
            ),
            StudentAttendance AS (
                SELECT ass.ScheduleId, ass.AttendanceDate, ass.TimeStart, ass.TimeEnd, ass.ClassType, ass.RoomId, ass.StudentId,
                    stu.FormalName AS StdName,
                    ast.Status AS FinalStatus
                FROM AllStudentSchedulePairs ass
                LEFT JOIN AttendanceStudents ast ON ast.AttendanceScheduleId = ass.ScheduleId AND ast.StudentId = ass.StudentId
                JOIN Students stu ON ass.StudentId = stu.Id
            ),
            TotalClassesPerStudent AS (
                SELECT es.StudentId, COUNT(*) AS totalclass
                FROM Schedules s
                JOIN EnrolledStudents es ON (s.SubGroup IS NULL OR s.SubGroup = '' OR s.SubGroup = es.SubGroup)
                WHERE s.CalculateAttendance = 1
                GROUP BY es.StudentId
            ),
            StudentAttendanceSummary AS (
                SELECT sa.StudentId,
                    COUNT(CASE WHEN sa.FinalStatus IN ('Present', 'Absent with reason', 'Absent with reason (Approved)') THEN 1 END) AS totalPre,
                    COUNT(CASE WHEN sa.FinalStatus = 'Absent' THEN 1 END) AS totalAbs
                FROM StudentAttendance sa
                JOIN Schedules s ON sa.ScheduleId = s.Id
                WHERE s.CalculateAttendance = 1
                GROUP BY sa.StudentId
            )
            SELECT sa.ScheduleId, sa.AttendanceDate, sa.TimeStart, sa.TimeEnd, sa.ClassType, sa.RoomId, sa.StudentId,
                sa.FinalStatus AS Status, sa.StdName,
                ISNULL(sas.totalPre, 0) AS totalPresent,
                ISNULL(sas.totalAbs, 0) AS totalAbsent,
                CASE WHEN ISNULL(tc.totalclass, 0) > 0 THEN CAST(CAST(ISNULL(sas.totalPre, 0) AS decimal) / CAST(tc.totalclass AS decimal) * 100 AS decimal(5,0)) ELSE 0 END AS PercentagePresent,
                CASE WHEN ISNULL(tc.totalclass, 0) > 0 THEN CAST(CAST(ISNULL(sas.totalAbs, 0) AS decimal) / CAST(tc.totalclass AS decimal) * 100 AS decimal(5,0)) ELSE 0 END AS PercentageAbsent
            FROM StudentAttendance sa
            LEFT JOIN StudentAttendanceSummary sas ON sa.StudentId = sas.StudentId
            LEFT JOIN TotalClassesPerStudent tc ON tc.StudentId = sa.StudentId
            ORDER BY sa.AttendanceDate, sa.StdName;");

        // Bulk method to get attendance for multiple classes at once - significantly improves performance
        public async Task<IEnumerable<AttendanceStudentDTO>> GetReportAttendanceByClassIds(IEnumerable<int> classIds)
        {
            if (classIds == null || !classIds.Any())
                return Enumerable.Empty<AttendanceStudentDTO>();

            var classIdList = string.Join(",", classIds);

            var query = $@"
                WITH EnrolledStudents AS (
                    SELECT ec.StudentId, ec.ClassId, ec.SubGroup
                    FROM EnrollmentClasses ec 
                    JOIN Enrollments e ON ec.EnrollmentId = e.Id 
                    WHERE ec.ClassId IN ({classIdList}) AND e.Status = 'Active'
                ),
                Schedules AS (
                    SELECT * FROM AttendanceSchedules WHERE ClassId IN ({classIdList})
                ),
                ClassTotalsPerStudent AS (
                    SELECT es.StudentId, es.ClassId, COUNT(*) AS totalclass
                    FROM Schedules s
                    JOIN EnrolledStudents es ON s.ClassId = es.ClassId
                        AND (s.SubGroup IS NULL OR s.SubGroup = '' OR s.SubGroup = es.SubGroup)
                    WHERE s.CalculateAttendance = 1
                    GROUP BY es.StudentId, es.ClassId
                ),
                StudentAttendanceSummary AS (
                    SELECT 
                        ast.StudentId,
                        asch.ClassId,
                        es.SubGroup,
                        COUNT(CASE WHEN ast.Status IN ('Present', 'Absent with reason', 'Absent with reason (Approved)')
                                   AND (asch.SubGroup IS NULL OR asch.SubGroup = '' OR asch.SubGroup = es.SubGroup)
                              THEN 1 END) AS totalPre,
                        COUNT(CASE WHEN ast.Status = 'Absent'
                                   AND (asch.SubGroup IS NULL OR asch.SubGroup = '' OR asch.SubGroup = es.SubGroup)
                              THEN 1 END) AS totalAbs
                    FROM AttendanceStudents ast
                    JOIN AttendanceSchedules asch ON ast.AttendanceScheduleId = asch.Id
                    JOIN EnrolledStudents es ON es.StudentId = ast.StudentId AND es.ClassId = asch.ClassId
                    WHERE asch.ClassId IN ({classIdList}) AND asch.CalculateAttendance = 1
                    GROUP BY ast.StudentId, asch.ClassId, es.SubGroup
                )
                SELECT DISTINCT
                    es.StudentId,
                    es.ClassId,
                    stu.FormalName AS StdName,
                    ISNULL(sas.totalPre, 0) AS totalPresent,
                    ISNULL(sas.totalAbs, 0) AS totalAbsent,
                    ISNULL(ct.totalclass, 0) AS totalClass,
                    CASE 
                        WHEN ISNULL(ct.totalclass, 0) > 0 THEN CAST(CAST(ISNULL(sas.totalPre, 0) AS decimal) / CAST(ct.totalclass AS decimal) * 100 AS decimal(5,2))
                        ELSE 0 
                    END AS PercentagePresent,
                    CASE 
                        WHEN ISNULL(ct.totalclass, 0) > 0 THEN CAST(CAST(ISNULL(sas.totalAbs, 0) AS decimal) / CAST(ct.totalclass AS decimal) * 100 AS decimal(5,2))
                        ELSE 0 
                    END AS PercentageAbsent
                FROM EnrolledStudents es
                JOIN Students stu ON es.StudentId = stu.Id
                LEFT JOIN StudentAttendanceSummary sas ON es.StudentId = sas.StudentId AND es.ClassId = sas.ClassId
                LEFT JOIN ClassTotalsPerStudent ct ON es.StudentId = ct.StudentId AND es.ClassId = ct.ClassId
                ORDER BY es.ClassId, stu.FormalName";

            return await _sql.LoadDataSQL<AttendanceStudentDTO>(query);
        }

        public async Task<IEnumerable<AbsentFormCountDTO>> GetAbsentFormCountsByClassId(int classId)
        {
            var query = @"
                SELECT 
                    ats.AttendanceScheduleId,
                    COUNT(*) AS TotalCount,
                    SUM(CASE WHEN ats.Status IN ('Absent with reason (Pending approval)', 'Leave application (Pending approval)') THEN 1 ELSE 0 END) AS PendingCount
                FROM AttendanceStudents ats
                INNER JOIN AttendanceSchedules asc2 ON ats.AttendanceScheduleId = asc2.Id
                WHERE asc2.ClassId = " + classId + @"
                    AND ats.Status IN (
                        'Absent with reason (Pending approval)',
                        'Absent with reason (Approved)',
                        'Absent - Declined',
                        'Leave application (Pending approval)'
                    )
                GROUP BY ats.AttendanceScheduleId";

            return await _sql.LoadDataSQL<AbsentFormCountDTO>(query);
        }
    }
}
