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
    public class DKMAttendanceRepository : IDKMAttendanceRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;

        public DKMAttendanceRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // Only Status and Remarks are editable; the session and student a row belongs to never change.
        public async Task<DKMAttendanceDTO> Update(DKMAttendanceDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                if (objDTO.Status != null && !DKMConstants.AttendanceStatuses_All.Contains(objDTO.Status))
                {
                    throw new InvalidOperationException("Please select a valid attendance status.");
                }

                var objFromDb = await _db.DKMAttendances.FirstOrDefaultAsync(a => a.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objFromDb.Status = objDTO.Status;
                    objFromDb.Remarks = objDTO.Remarks;
                    objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;
                    objFromDb.UpdatedDate = DateTime.UtcNow.AddHours(8);

                    _db.DKMAttendances.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<DKMAttendance, DKMAttendanceDTO>(objFromDb);
                }
                return objDTO;
            }
        }

        // The roster for one session, flagging students whose approved leave covers it.
        public async Task<IEnumerable<DKMAttendanceDTO>> GetAllBySessionId(int dkmAttendanceSessionId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var session = await _db.DKMAttendanceSessions.FirstOrDefaultAsync(s => s.Id == dkmAttendanceSessionId);
                if (session == null)
                {
                    return new List<DKMAttendanceDTO>();
                }

                var data = await (from a in _db.DKMAttendances
                                  join s in _db.TVETEnrollments on a.DKMStudentId equals s.Id
                                  join p in _db.TVETStudents on s.TVETStudentId equals p.Id
                                  where a.DKMAttendanceSessionId == dkmAttendanceSessionId
                                  orderby p.Name
                                  select new { Attendance = a, StudentName = p.Name, s.StudentNumber })
                                 .ToListAsync();

                var approvedLeaves = await ApprovedLeavesOn(_db, data.Select(x => x.Attendance.DKMStudentId).ToList(), session.SessionDate);

                return data.Select(x =>
                {
                    var dto = _mapper.Map<DKMAttendance, DKMAttendanceDTO>(x.Attendance);
                    dto.StudentName = x.StudentName;
                    dto.StudentNumber = x.StudentNumber;
                    dto.SessionDate = session.SessionDate;
                    dto.Session = session.Session;
                    dto.OnApprovedLeave = approvedLeaves.Any(l => l.DKMStudentId == dto.DKMStudentId
                                                               && DKMConstants.LeaveCoversAttendanceSession(l.Session, session.Session));
                    return dto;
                }).ToList();
            }
        }

        // One student's attendance history, newest first.
        public async Task<IEnumerable<DKMAttendanceDTO>> GetAllByStudent(int dkmStudentId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                return await StudentAttendance(_db, dkmStudentId, null);
            }
        }

        // One student's attendance in one class, newest first (Details on Student Module Attendance).
        public async Task<IEnumerable<DKMAttendanceDTO>> GetAllByStudentInClass(int dkmStudentId, int dkmClassId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                return await StudentAttendance(_db, dkmStudentId, dkmClassId);
            }
        }

        private async Task<List<DKMAttendanceDTO>> StudentAttendance(ApplicationDbContext _db, int dkmStudentId, int? dkmClassId)
        {
            var data = await (from a in _db.DKMAttendances
                              join ses in _db.DKMAttendanceSessions on a.DKMAttendanceSessionId equals ses.Id
                              join c in _db.DKMClasses on ses.DKMClassId equals c.Id
                              where a.DKMStudentId == dkmStudentId && (dkmClassId == null || c.Id == dkmClassId)
                              orderby ses.SessionDate descending, ses.Session descending
                              select new { Attendance = a, ses.SessionDate, ses.Session, ClassName = c.Name })
                             .ToListAsync();

            return data.Select(x =>
            {
                var dto = _mapper.Map<DKMAttendance, DKMAttendanceDTO>(x.Attendance);
                dto.SessionDate = x.SessionDate;
                dto.Session = x.Session;
                dto.ClassName = x.ClassName;
                return dto;
            }).ToList();
        }

        // Student Module Attendance, like School Related's Student Course Attendance: every Active student of the batch in
        // each class they are in (DKMClassStudents), with the sessions of that class held so far (on or before today) and how
        // they were marked. An Absent covered by the student's approved leave also counts as OnLeave. With assignedTo, only
        // the classes assigned to that instructor (DKMStudentQuery.ClassIdsTaughtBy).
        public async Task<IEnumerable<SKMDKMStudentClassAttendanceDTO>> GetStudentClassAttendance(int batchId, Guid? assignedTo, DateTime? today = null)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var heldBefore = (today ?? DateTime.UtcNow.AddHours(8)).Date.AddDays(1);
                var students = DKMStudentQuery.Enrollments(_db)
                    .Where(e => e.CompanyId == batchId && e.Status == DKMConstants.StudentStatus_Active);
                var classIds = assignedTo == null ? _db.DKMClasses.Select(c => c.Id) : DKMStudentQuery.ClassIdsTaughtBy(_db, assignedTo.Value);

                var places = await (from cs in _db.DKMClassStudents
                                    join e in students on cs.DKMStudentId equals e.Id
                                    join p in _db.TVETStudents on e.TVETStudentId equals p.Id
                                    join c in _db.DKMClasses on cs.DKMClassId equals c.Id
                                    join co in _db.SKMDKMCourses on c.SKMDKMCourseId equals (int?)co.Id into cco
                                    from co in cco.DefaultIfEmpty()
                                    where classIds.Contains(c.Id)
                                    select new SKMDKMStudentClassAttendanceDTO
                                    {
                                        Module = SKMDKMConstants.Module_DKM,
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
                var marks = await (from a in _db.DKMAttendances
                                   join ses in _db.DKMAttendanceSessions on a.DKMAttendanceSessionId equals ses.Id
                                   where studentIds.Contains(a.DKMStudentId) && placeClassIds.Contains(ses.DKMClassId) && ses.SessionDate < heldBefore
                                   select new { a.DKMStudentId, ses.DKMClassId, ses.SessionDate, ses.Session, a.Status })
                                  .ToListAsync();
                var approvedLeaves = await _db.DKMLeaveApplications
                    .Where(l => studentIds.Contains(l.DKMStudentId) && l.Status == DKMConstants.LeaveStatus_Approved && l.LeaveDate < heldBefore)
                    .Select(l => new { l.DKMStudentId, l.LeaveDate, l.Session })
                    .ToListAsync();

                var marksByPlace = marks.ToLookup(m => (m.DKMStudentId, m.DKMClassId));
                foreach (var place in places)
                {
                    var mine = marksByPlace[(place.StudentId, place.ClassId)].ToList();
                    place.Sessions = mine.Count;
                    place.Present = mine.Count(m => m.Status == DKMConstants.AttendanceStatus_Present);
                    place.Late = mine.Count(m => m.Status == DKMConstants.AttendanceStatus_Late);
                    place.Absent = mine.Count(m => m.Status == DKMConstants.AttendanceStatus_Absent);
                    place.OnLeave = mine.Count(m => m.Status == DKMConstants.AttendanceStatus_Absent
                                                 && approvedLeaves.Any(l => l.DKMStudentId == m.DKMStudentId && l.LeaveDate.Date == m.SessionDate.Date
                                                                         && DKMConstants.LeaveCoversAttendanceSession(l.Session, m.Session)));
                }

                return places
                    .OrderBy(x => x.StudentName)
                    .ThenBy(x => x.CourseCode ?? x.ClassName)
                    .ToList();
            }
        }

        // Marks every still-unmarked row Present, except students on approved leave for this session,
        // who are marked Absent with a remark (their absence is excused by the leave).
        public async Task<int> MarkAllUnmarkedPresent(int dkmAttendanceSessionId, Guid userId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var session = await _db.DKMAttendanceSessions.FirstOrDefaultAsync(s => s.Id == dkmAttendanceSessionId);
                if (session == null)
                {
                    return 0;
                }

                var unmarked = await _db.DKMAttendances
                    .Where(a => a.DKMAttendanceSessionId == dkmAttendanceSessionId && a.Status == null)
                    .ToListAsync();
                var approvedLeaves = await ApprovedLeavesOn(_db, unmarked.Select(a => a.DKMStudentId).ToList(), session.SessionDate);

                foreach (var row in unmarked)
                {
                    var onLeave = approvedLeaves.Any(l => l.DKMStudentId == row.DKMStudentId
                                                       && DKMConstants.LeaveCoversAttendanceSession(l.Session, session.Session));
                    row.Status = onLeave ? DKMConstants.AttendanceStatus_Absent : DKMConstants.AttendanceStatus_Present;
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

        private static async Task<List<DKMLeaveApplication>> ApprovedLeavesOn(ApplicationDbContext _db, List<int> studentIds, DateTime date)
        {
            var day = date.Date;
            return await _db.DKMLeaveApplications
                .Where(l => studentIds.Contains(l.DKMStudentId)
                         && l.LeaveDate == day
                         && l.Status == DKMConstants.LeaveStatus_Approved)
                .ToListAsync();
        }
    }
}
