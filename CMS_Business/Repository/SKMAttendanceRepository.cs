using AutoMapper;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_DataAccess.Data;
using CMS_Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository
{
    public class SKMAttendanceRepository : ISKMAttendanceRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;

        public SKMAttendanceRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // Only Status and Remarks are editable; the session and student a row belongs to never change.
        public async Task<SKMAttendanceDTO> Update(SKMAttendanceDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                if (objDTO.Status != null && !SKMConstants.AttendanceStatuses_All.Contains(objDTO.Status))
                {
                    throw new InvalidOperationException("Please select a valid attendance status.");
                }

                var objFromDb = await _db.SKMAttendances.FirstOrDefaultAsync(a => a.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objFromDb.Status = objDTO.Status;
                    objFromDb.Remarks = objDTO.Remarks;
                    objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;
                    objFromDb.UpdatedDate = DateTime.UtcNow.AddHours(8);

                    _db.SKMAttendances.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<SKMAttendance, SKMAttendanceDTO>(objFromDb);
                }
                return objDTO;
            }
        }

        // The roster for one session, flagging students whose approved leave covers it.
        public async Task<IEnumerable<SKMAttendanceDTO>> GetAllBySessionId(int skmAttendanceSessionId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var session = await _db.SKMAttendanceSessions.FirstOrDefaultAsync(s => s.Id == skmAttendanceSessionId);
                if (session == null)
                {
                    return new List<SKMAttendanceDTO>();
                }

                var data = await (from a in _db.SKMAttendances
                                  join s in _db.TVETEnrollments on a.SKMStudentId equals s.Id
                                  join p in _db.TVETStudents on s.TVETStudentId equals p.Id
                                  where a.SKMAttendanceSessionId == skmAttendanceSessionId
                                  orderby p.Name
                                  select new { Attendance = a, StudentName = p.Name, s.StudentNumber })
                                 .ToListAsync();

                var approvedLeaves = await ApprovedLeavesOn(_db, data.Select(x => x.Attendance.SKMStudentId).ToList(), session.SessionDate);

                return data.Select(x =>
                {
                    var dto = _mapper.Map<SKMAttendance, SKMAttendanceDTO>(x.Attendance);
                    dto.StudentName = x.StudentName;
                    dto.StudentNumber = x.StudentNumber;
                    dto.SessionDate = session.SessionDate;
                    dto.Session = session.Session;
                    dto.OnApprovedLeave = approvedLeaves.Any(l => l.SKMStudentId == dto.SKMStudentId
                                                               && SKMConstants.LeaveCoversAttendanceSession(l.Session, session.Session));
                    return dto;
                }).ToList();
            }
        }

        // One student's attendance history, newest first.
        public async Task<IEnumerable<SKMAttendanceDTO>> GetAllByStudent(int skmStudentId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                return await StudentAttendance(_db, skmStudentId, null);
            }
        }

        // One student's attendance in one class, newest first (Details on Student Module Attendance).
        public async Task<IEnumerable<SKMAttendanceDTO>> GetAllByStudentInClass(int skmStudentId, int skmClassId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                return await StudentAttendance(_db, skmStudentId, skmClassId);
            }
        }

        private async Task<List<SKMAttendanceDTO>> StudentAttendance(ApplicationDbContext _db, int skmStudentId, int? skmClassId)
        {
            var data = await (from a in _db.SKMAttendances
                              join ses in _db.SKMAttendanceSessions on a.SKMAttendanceSessionId equals ses.Id
                              join c in _db.SKMClasses on ses.SKMClassId equals c.Id
                              where a.SKMStudentId == skmStudentId && (skmClassId == null || c.Id == skmClassId)
                              orderby ses.SessionDate descending, ses.Session descending
                              select new { Attendance = a, ses.SessionDate, ses.Session, ClassName = c.Name })
                             .ToListAsync();

            return data.Select(x =>
            {
                var dto = _mapper.Map<SKMAttendance, SKMAttendanceDTO>(x.Attendance);
                dto.SessionDate = x.SessionDate;
                dto.Session = x.Session;
                dto.ClassName = x.ClassName;
                return dto;
            }).ToList();
        }

        // Student Module Attendance, like School Related's Student Course Attendance: every Active student of the batch in
        // each class they are in (SKMClassStudents), with the sessions of that class held so far (on or before today) and how
        // they were marked. An Absent covered by the student's approved leave also counts as OnLeave. With assignedTo, only
        // the classes assigned to that instructor (SKMStudentQuery.ClassIdsTaughtBy).
        public async Task<IEnumerable<SKMDKMStudentClassAttendanceDTO>> GetStudentClassAttendance(int batchId, Guid? assignedTo, DateTime? today = null)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var heldBefore = (today ?? DateTime.UtcNow.AddHours(8)).Date.AddDays(1);
                var students = SKMStudentQuery.Enrollments(_db)
                    .Where(e => e.CompanyId == batchId && e.Status == SKMConstants.StudentStatus_Active);
                var classIds = assignedTo == null ? _db.SKMClasses.Select(c => c.Id) : SKMStudentQuery.ClassIdsTaughtBy(_db, assignedTo.Value);

                var places = await (from cs in _db.SKMClassStudents
                                    join e in students on cs.SKMStudentId equals e.Id
                                    join p in _db.TVETStudents on e.TVETStudentId equals p.Id
                                    join c in _db.SKMClasses on cs.SKMClassId equals c.Id
                                    join co in _db.SKMDKMCourses on c.SKMDKMCourseId equals (int?)co.Id into cco
                                    from co in cco.DefaultIfEmpty()
                                    where classIds.Contains(c.Id)
                                    select new SKMDKMStudentClassAttendanceDTO
                                    {
                                        Module = SKMDKMConstants.Module_SKM,
                                        StudentId = e.Id,
                                        StudentNumber = e.StudentNumber,
                                        StudentName = p.Name,
                                        Programme = e.SKMDKMProgramme!.Name,
                                        ClassId = c.Id,
                                        ClassName = c.Name,
                                        CourseCode = co != null ? co.Code : null,
                                        CourseName = co != null ? co.Name : null,
                                        ClassIsActive = c.IsActive
                                    })
                                   .ToListAsync();
                if (places.Count == 0)
                {
                    return places;
                }

                var studentIds = places.Select(x => x.StudentId).Distinct().ToList();
                var placeClassIds = places.Select(x => x.ClassId).Distinct().ToList();
                var marks = await (from a in _db.SKMAttendances
                                   join ses in _db.SKMAttendanceSessions on a.SKMAttendanceSessionId equals ses.Id
                                   where studentIds.Contains(a.SKMStudentId) && placeClassIds.Contains(ses.SKMClassId) && ses.SessionDate < heldBefore
                                   select new { a.SKMStudentId, ses.SKMClassId, ses.SessionDate, ses.Session, a.Status })
                                  .ToListAsync();
                var approvedLeaves = await _db.SKMLeaveApplications
                    .Where(l => studentIds.Contains(l.SKMStudentId) && l.Status == SKMConstants.LeaveStatus_Approved && l.LeaveDate < heldBefore)
                    .Select(l => new { l.SKMStudentId, l.LeaveDate, l.Session })
                    .ToListAsync();

                var marksByPlace = marks.ToLookup(m => (m.SKMStudentId, m.SKMClassId));
                foreach (var place in places)
                {
                    var mine = marksByPlace[(place.StudentId, place.ClassId)].ToList();
                    place.Sessions = mine.Count;
                    place.Present = mine.Count(m => m.Status == SKMConstants.AttendanceStatus_Present);
                    place.Late = mine.Count(m => m.Status == SKMConstants.AttendanceStatus_Late);
                    place.Absent = mine.Count(m => m.Status == SKMConstants.AttendanceStatus_Absent);
                    place.OnLeave = mine.Count(m => m.Status == SKMConstants.AttendanceStatus_Absent
                                                 && approvedLeaves.Any(l => l.SKMStudentId == m.SKMStudentId && l.LeaveDate.Date == m.SessionDate.Date
                                                                         && SKMConstants.LeaveCoversAttendanceSession(l.Session, m.Session)));
                }

                return places
                    .OrderBy(x => x.StudentName)
                    .ThenBy(x => x.CourseCode ?? x.ClassName)
                    .ToList();
            }
        }

        // Marks every still-unmarked row Present, except students on approved leave for this session,
        // who are marked Absent with a remark (their absence is excused by the leave).
        public async Task<int> MarkAllUnmarkedPresent(int skmAttendanceSessionId, Guid userId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var session = await _db.SKMAttendanceSessions.FirstOrDefaultAsync(s => s.Id == skmAttendanceSessionId);
                if (session == null)
                {
                    return 0;
                }

                var unmarked = await _db.SKMAttendances
                    .Where(a => a.SKMAttendanceSessionId == skmAttendanceSessionId && a.Status == null)
                    .ToListAsync();
                var approvedLeaves = await ApprovedLeavesOn(_db, unmarked.Select(a => a.SKMStudentId).ToList(), session.SessionDate);

                foreach (var row in unmarked)
                {
                    var onLeave = approvedLeaves.Any(l => l.SKMStudentId == row.SKMStudentId
                                                       && SKMConstants.LeaveCoversAttendanceSession(l.Session, session.Session));
                    row.Status = onLeave ? SKMConstants.AttendanceStatus_Absent : SKMConstants.AttendanceStatus_Present;
                    if (onLeave)
                    {
                        row.Remarks = "On approved leave";
                    }
                    row.UpdatedByUserId = userId;
                    row.UpdatedDate = DateTime.UtcNow.AddHours(8);
                }
                await _db.SaveChangesAsync();
                return unmarked.Count;
            }
        }

        private static async Task<List<SKMLeaveApplication>> ApprovedLeavesOn(ApplicationDbContext _db, List<int> studentIds, DateTime date)
        {
            var day = date.Date;
            return await _db.SKMLeaveApplications
                .Where(l => studentIds.Contains(l.SKMStudentId)
                         && l.LeaveDate == day
                         && l.Status == SKMConstants.LeaveStatus_Approved)
                .ToListAsync();
        }
    }
}
