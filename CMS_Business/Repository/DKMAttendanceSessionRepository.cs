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
    public class DKMAttendanceSessionRepository : IDKMAttendanceSessionRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;

        public DKMAttendanceSessionRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // Creates the session and one unmarked attendance row per Active student of the class, in one save.
        public async Task<DKMAttendanceSessionDTO> Create(DKMAttendanceSessionDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var dkmClass = await _db.DKMClasses.FirstOrDefaultAsync(c => c.Id == objDTO.DKMClassId);
                if (dkmClass == null || !dkmClass.IsActive)
                {
                    throw new InvalidOperationException("Attendance can only be taken for an active class.");
                }
                if (objDTO.SessionDate == null)
                {
                    throw new InvalidOperationException("Please select the session date.");
                }
                if (!DKMConstants.AttendanceSessions_All.Contains(objDTO.Session))
                {
                    throw new InvalidOperationException("Please select a valid session.");
                }

                var sessionDate = objDTO.SessionDate.Value.Date;
                var exists = await _db.DKMAttendanceSessions.AnyAsync(s => s.DKMClassId == objDTO.DKMClassId
                                                                       && s.SessionDate == sessionDate
                                                                       && s.Session == objDTO.Session);
                if (exists)
                {
                    throw new InvalidOperationException($"A {objDTO.Session} session on {sessionDate:dd/MM/yyyy} already exists for this class.");
                }

                var studentIds = await _db.DKMStudents
                    .Where(s => s.DKMClassId == objDTO.DKMClassId && s.Status == DKMConstants.StudentStatus_Active)
                    .Select(s => s.Id)
                    .ToListAsync();

                var obj = _mapper.Map<DKMAttendanceSessionDTO, DKMAttendanceSession>(objDTO);
                obj.SessionDate = sessionDate;
                obj.CreatedDate = DateTime.UtcNow.AddHours(8);
                obj.DKMAttendances = studentIds.Select(studentId => new DKMAttendance
                {
                    DKMStudentId = studentId,
                    CreatedByUserId = objDTO.CreatedByUserId,
                    CreatedDate = DateTime.UtcNow.AddHours(8)
                }).ToList();

                var addedObj = _db.DKMAttendanceSessions.Add(obj);
                await _db.SaveChangesAsync();

                var result = _mapper.Map<DKMAttendanceSession, DKMAttendanceSessionDTO>(addedObj.Entity);
                result.TotalStudents = studentIds.Count;
                return result;
            }
        }

        // Only the timetable details are editable. The class, date and session never change once created,
        // because attendance rows and leave applications point at them; delete and recreate an unused one instead.
        public async Task<DKMAttendanceSessionDTO> Update(DKMAttendanceSessionDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.DKMAttendanceSessions.FirstOrDefaultAsync(s => s.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objFromDb.Topic = objDTO.Topic;
                    objFromDb.Venue = objDTO.Venue;
                    objFromDb.Remarks = objDTO.Remarks;
                    objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;
                    objFromDb.UpdatedDate = DateTime.UtcNow.AddHours(8);

                    _db.DKMAttendanceSessions.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<DKMAttendanceSession, DKMAttendanceSessionDTO>(objFromDb);
                }
                return objDTO;
            }
        }

        // Sessions of the student's current class, plus any other session they have an attendance row in
        // (e.g. before a class change), each with that student's attendance, leave and leave eligibility.
        public async Task<IEnumerable<DKMStudentSessionDTO>> GetAllForStudent(int dkmStudentId, DateTime fromDate, DateTime toDate, DateTime? today = null)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var now = (today ?? DateTime.UtcNow.AddHours(8)).Date;
                var firstDay = fromDate.Date;
                var lastDay = toDate.Date;

                var student = await _db.DKMStudents.FirstOrDefaultAsync(s => s.Id == dkmStudentId);
                if (student == null)
                {
                    return new List<DKMStudentSessionDTO>();
                }

                var myAttendance = await _db.DKMAttendances
                    .Where(a => a.DKMStudentId == dkmStudentId)
                    .Select(a => new { a.DKMAttendanceSessionId, a.Status })
                    .ToListAsync();
                var attendedSessionIds = myAttendance.Select(a => a.DKMAttendanceSessionId).ToList();

                var sessions = await (from s in _db.DKMAttendanceSessions
                                      join c in _db.DKMClasses on s.DKMClassId equals c.Id
                                      where s.SessionDate >= firstDay && s.SessionDate <= lastDay
                                         && (s.DKMClassId == student.DKMClassId || attendedSessionIds.Contains(s.Id))
                                      orderby s.SessionDate, s.Session descending   // Morning before Afternoon
                                      select new { Session = s, ClassName = c.Name, c.InstructorId })
                                     .ToListAsync();

                var sessionIds = sessions.Select(x => x.Session.Id).ToList();
                var myLeave = await _db.DKMLeaveApplications
                    .Where(l => l.DKMStudentId == dkmStudentId && l.DKMAttendanceSessionId != null && sessionIds.Contains(l.DKMAttendanceSessionId.Value))
                    .ToListAsync();

                return sessions.Select(x =>
                {
                    var attendanceStatus = myAttendance.FirstOrDefault(a => a.DKMAttendanceSessionId == x.Session.Id)?.Status;
                    var leave = myLeave.FirstOrDefault(l => l.DKMAttendanceSessionId == x.Session.Id);
                    var cannotApplyReason = student.Status != DKMConstants.StudentStatus_Active
                        ? "Only active students can apply for leave."
                        : DKMLeaveApplicationRepository.CannotApplyReason(x.Session.SessionDate, now, attendanceStatus, leave?.Status);

                    return new DKMStudentSessionDTO
                    {
                        DKMAttendanceSessionId = x.Session.Id,
                        DKMClassId = x.Session.DKMClassId,
                        ClassName = x.ClassName,
                        InstructorId = x.InstructorId,
                        SessionDate = x.Session.SessionDate,
                        Session = x.Session.Session,
                        SessionTime = DKMConstants.AttendanceSessionTimeFor(x.Session.Session),
                        Topic = x.Session.Topic,
                        Venue = x.Session.Venue,
                        AttendanceStatus = attendanceStatus,
                        LeaveApplicationId = leave?.Id,
                        LeaveStatus = leave?.Status,
                        LeaveType = leave?.LeaveType,
                        LeaveWindowOpens = DKMConstants.LeaveWindowOpens(x.Session.SessionDate),
                        LeaveWindowCloses = DKMConstants.LeaveWindowCloses(x.Session.SessionDate),
                        CanApplyLeave = cannotApplyReason == null,
                        CannotApplyReason = cannotApplyReason
                    };
                }).ToList();
            }
        }

        public async Task<DKMAttendanceSessionDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.DKMAttendanceSessions.FirstOrDefaultAsync(s => s.Id == id);
                if (obj != null)
                {
                    return _mapper.Map<DKMAttendanceSession, DKMAttendanceSessionDTO>(obj);
                }
                return new DKMAttendanceSessionDTO();
            }
        }

        public async Task<IEnumerable<DKMAttendanceSessionDTO>> GetAllByClassId(int dkmClassId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.DKMAttendanceSessions
                    .Where(s => s.DKMClassId == dkmClassId)
                    .OrderByDescending(s => s.SessionDate).ThenByDescending(s => s.Session)   // Morning before Afternoon
                    .ToListAsync();
                var result = _mapper.Map<IEnumerable<DKMAttendanceSession>, IEnumerable<DKMAttendanceSessionDTO>>(data).ToList();

                var sessionIds = result.Select(s => s.Id).ToList();
                var counts = await _db.DKMAttendances
                    .Where(a => sessionIds.Contains(a.DKMAttendanceSessionId))
                    .GroupBy(a => a.DKMAttendanceSessionId)
                    .Select(g => new
                    {
                        DKMAttendanceSessionId = g.Key,
                        Total = g.Count(),
                        Marked = g.Sum(a => a.Status != null ? 1 : 0),
                        Present = g.Sum(a => a.Status == DKMConstants.AttendanceStatus_Present ? 1 : 0),
                        Late = g.Sum(a => a.Status == DKMConstants.AttendanceStatus_Late ? 1 : 0),
                        Absent = g.Sum(a => a.Status == DKMConstants.AttendanceStatus_Absent ? 1 : 0)
                    })
                    .ToListAsync();

                foreach (var s in result)
                {
                    var c = counts.FirstOrDefault(x => x.DKMAttendanceSessionId == s.Id);
                    if (c != null)
                    {
                        s.TotalStudents = c.Total;
                        s.TotalMarked = c.Marked;
                        s.TotalPresent = c.Present;
                        s.TotalLate = c.Late;
                        s.TotalAbsent = c.Absent;
                    }
                }
                return result;
            }
        }

        // Only a session nobody has marked or applied leave for can be deleted (e.g. created on the wrong date),
        // so a delete never removes recorded attendance or leave history.
        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.DKMAttendanceSessions.Include(s => s.DKMAttendances).FirstOrDefaultAsync(s => s.Id == id);
                if (obj == null)
                {
                    return 0;
                }
                if (obj.DKMAttendances.Any(a => a.Status != null))
                {
                    throw new InvalidOperationException("Attendance has already been marked for this session, so it can't be deleted.");
                }
                if (await _db.DKMLeaveApplications.AnyAsync(l => l.DKMAttendanceSessionId == id))
                {
                    throw new InvalidOperationException("Students have applied for leave for this session, so it can't be deleted.");
                }

                _db.DKMAttendances.RemoveRange(obj.DKMAttendances);
                _db.DKMAttendanceSessions.Remove(obj);
                return await _db.SaveChangesAsync();
            }
        }

        // Adds unmarked rows for Active students who joined the class after the session was created.
        // Safe to run more than once: it only adds students who don't have a row yet.
        public async Task<int> SyncStudents(int id, Guid userId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var session = await _db.DKMAttendanceSessions.FirstOrDefaultAsync(s => s.Id == id);
                if (session == null)
                {
                    return 0;
                }

                var existingStudentIds = await _db.DKMAttendances
                    .Where(a => a.DKMAttendanceSessionId == id)
                    .Select(a => a.DKMStudentId)
                    .ToListAsync();

                var missingStudentIds = await _db.DKMStudents
                    .Where(s => s.DKMClassId == session.DKMClassId
                             && s.Status == DKMConstants.StudentStatus_Active
                             && !existingStudentIds.Contains(s.Id))
                    .Select(s => s.Id)
                    .ToListAsync();

                foreach (var studentId in missingStudentIds)
                {
                    _db.DKMAttendances.Add(new DKMAttendance
                    {
                        DKMAttendanceSessionId = id,
                        DKMStudentId = studentId,
                        CreatedByUserId = userId,
                        CreatedDate = DateTime.UtcNow.AddHours(8)
                    });
                }
                await _db.SaveChangesAsync();
                return missingStudentIds.Count;
            }
        }
    }
}
