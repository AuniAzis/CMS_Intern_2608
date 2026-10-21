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
    public class SKMAttendanceSessionRepository : ISKMAttendanceSessionRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;

        public SKMAttendanceSessionRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // Creates the session and one unmarked attendance row per Active student of the class, in one save.
        public async Task<SKMAttendanceSessionDTO> Create(SKMAttendanceSessionDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var skmClass = await _db.SKMClasses.FirstOrDefaultAsync(c => c.Id == objDTO.SKMClassId);
                if (skmClass == null || !skmClass.IsActive)
                {
                    throw new InvalidOperationException("Attendance can only be taken for an active class.");
                }
                if (objDTO.SessionDate == null)
                {
                    throw new InvalidOperationException("Please select the session date.");
                }
                if (!SKMConstants.AttendanceSessions_All.Contains(objDTO.Session))
                {
                    throw new InvalidOperationException("Please select a valid session.");
                }

                var sessionDate = objDTO.SessionDate.Value.Date;
                var exists = await _db.SKMAttendanceSessions.AnyAsync(s => s.SKMClassId == objDTO.SKMClassId
                                                                       && s.SessionDate == sessionDate
                                                                       && s.Session == objDTO.Session);
                if (exists)
                {
                    throw new InvalidOperationException($"A {objDTO.Session} session on {sessionDate:dd/MM/yyyy} already exists for this class.");
                }

                var studentIds = await _db.SKMStudents
                    .Where(s => s.SKMClassId == objDTO.SKMClassId && s.Status == SKMConstants.StudentStatus_Active)
                    .Select(s => s.Id)
                    .ToListAsync();

                var obj = _mapper.Map<SKMAttendanceSessionDTO, SKMAttendanceSession>(objDTO);
                obj.SessionDate = sessionDate;
                obj.CreatedDate = DateTime.UtcNow.AddHours(8);
                obj.SKMAttendances = studentIds.Select(studentId => new SKMAttendance
                {
                    SKMStudentId = studentId,
                    CreatedByUserId = objDTO.CreatedByUserId,
                    CreatedDate = DateTime.UtcNow.AddHours(8)
                }).ToList();

                var addedObj = _db.SKMAttendanceSessions.Add(obj);
                await _db.SaveChangesAsync();

                var result = _mapper.Map<SKMAttendanceSession, SKMAttendanceSessionDTO>(addedObj.Entity);
                result.TotalStudents = studentIds.Count;
                return result;
            }
        }

        // Only the timetable details are editable. The class, date and session never change once created,
        // because attendance rows and leave applications point at them; delete and recreate an unused one instead.
        public async Task<SKMAttendanceSessionDTO> Update(SKMAttendanceSessionDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.SKMAttendanceSessions.FirstOrDefaultAsync(s => s.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objFromDb.Topic = objDTO.Topic;
                    objFromDb.Venue = objDTO.Venue;
                    objFromDb.Remarks = objDTO.Remarks;
                    objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;
                    objFromDb.UpdatedDate = DateTime.UtcNow.AddHours(8);

                    _db.SKMAttendanceSessions.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<SKMAttendanceSession, SKMAttendanceSessionDTO>(objFromDb);
                }
                return objDTO;
            }
        }

        // Sessions of the student's current class, plus any other session they have an attendance row in
        // (e.g. before a class change), each with that student's attendance, leave and leave eligibility.
        public async Task<IEnumerable<SKMStudentSessionDTO>> GetAllForStudent(int skmStudentId, DateTime fromDate, DateTime toDate, DateTime? today = null)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var now = (today ?? DateTime.UtcNow.AddHours(8)).Date;
                var firstDay = fromDate.Date;
                var lastDay = toDate.Date;

                var student = await _db.SKMStudents.FirstOrDefaultAsync(s => s.Id == skmStudentId);
                if (student == null)
                {
                    return new List<SKMStudentSessionDTO>();
                }

                var myAttendance = await _db.SKMAttendances
                    .Where(a => a.SKMStudentId == skmStudentId)
                    .Select(a => new { a.SKMAttendanceSessionId, a.Status })
                    .ToListAsync();
                var attendedSessionIds = myAttendance.Select(a => a.SKMAttendanceSessionId).ToList();

                var sessions = await (from s in _db.SKMAttendanceSessions
                                      join c in _db.SKMClasses on s.SKMClassId equals c.Id
                                      where s.SessionDate >= firstDay && s.SessionDate <= lastDay
                                         && (s.SKMClassId == student.SKMClassId || attendedSessionIds.Contains(s.Id))
                                      orderby s.SessionDate, s.Session descending   // Morning before Afternoon
                                      select new { Session = s, ClassName = c.Name, c.InstructorId })
                                     .ToListAsync();

                var sessionIds = sessions.Select(x => x.Session.Id).ToList();
                var myLeave = await _db.SKMLeaveApplications
                    .Where(l => l.SKMStudentId == skmStudentId && l.SKMAttendanceSessionId != null && sessionIds.Contains(l.SKMAttendanceSessionId.Value))
                    .ToListAsync();

                return sessions.Select(x =>
                {
                    var attendanceStatus = myAttendance.FirstOrDefault(a => a.SKMAttendanceSessionId == x.Session.Id)?.Status;
                    var leave = myLeave.FirstOrDefault(l => l.SKMAttendanceSessionId == x.Session.Id);
                    var cannotApplyReason = student.Status != SKMConstants.StudentStatus_Active
                        ? "Only active students can apply for leave."
                        : SKMLeaveApplicationRepository.CannotApplyReason(x.Session.SessionDate, now, attendanceStatus, leave?.Status);

                    return new SKMStudentSessionDTO
                    {
                        SKMAttendanceSessionId = x.Session.Id,
                        SKMClassId = x.Session.SKMClassId,
                        ClassName = x.ClassName,
                        InstructorId = x.InstructorId,
                        SessionDate = x.Session.SessionDate,
                        Session = x.Session.Session,
                        SessionTime = SKMConstants.AttendanceSessionTimeFor(x.Session.Session),
                        Topic = x.Session.Topic,
                        Venue = x.Session.Venue,
                        AttendanceStatus = attendanceStatus,
                        LeaveApplicationId = leave?.Id,
                        LeaveStatus = leave?.Status,
                        LeaveType = leave?.LeaveType,
                        LeaveWindowOpens = SKMConstants.LeaveWindowOpens(x.Session.SessionDate),
                        LeaveWindowCloses = SKMConstants.LeaveWindowCloses(x.Session.SessionDate),
                        CanApplyLeave = cannotApplyReason == null,
                        CannotApplyReason = cannotApplyReason
                    };
                }).ToList();
            }
        }

        public async Task<SKMAttendanceSessionDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.SKMAttendanceSessions.FirstOrDefaultAsync(s => s.Id == id);
                if (obj != null)
                {
                    return _mapper.Map<SKMAttendanceSession, SKMAttendanceSessionDTO>(obj);
                }
                return new SKMAttendanceSessionDTO();
            }
        }

        public async Task<IEnumerable<SKMAttendanceSessionDTO>> GetAllByClassId(int skmClassId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.SKMAttendanceSessions
                    .Where(s => s.SKMClassId == skmClassId)
                    .OrderByDescending(s => s.SessionDate).ThenByDescending(s => s.Session)   // Morning before Afternoon
                    .ToListAsync();
                var result = _mapper.Map<IEnumerable<SKMAttendanceSession>, IEnumerable<SKMAttendanceSessionDTO>>(data).ToList();

                var sessionIds = result.Select(s => s.Id).ToList();
                var counts = await _db.SKMAttendances
                    .Where(a => sessionIds.Contains(a.SKMAttendanceSessionId))
                    .GroupBy(a => a.SKMAttendanceSessionId)
                    .Select(g => new
                    {
                        SKMAttendanceSessionId = g.Key,
                        Total = g.Count(),
                        Marked = g.Sum(a => a.Status != null ? 1 : 0),
                        Present = g.Sum(a => a.Status == SKMConstants.AttendanceStatus_Present ? 1 : 0),
                        Late = g.Sum(a => a.Status == SKMConstants.AttendanceStatus_Late ? 1 : 0),
                        Absent = g.Sum(a => a.Status == SKMConstants.AttendanceStatus_Absent ? 1 : 0)
                    })
                    .ToListAsync();

                foreach (var s in result)
                {
                    var c = counts.FirstOrDefault(x => x.SKMAttendanceSessionId == s.Id);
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
                var obj = await _db.SKMAttendanceSessions.Include(s => s.SKMAttendances).FirstOrDefaultAsync(s => s.Id == id);
                if (obj == null)
                {
                    return 0;
                }
                if (obj.SKMAttendances.Any(a => a.Status != null))
                {
                    throw new InvalidOperationException("Attendance has already been marked for this session, so it can't be deleted.");
                }
                if (await _db.SKMLeaveApplications.AnyAsync(l => l.SKMAttendanceSessionId == id))
                {
                    throw new InvalidOperationException("Students have applied for leave for this session, so it can't be deleted.");
                }

                _db.SKMAttendances.RemoveRange(obj.SKMAttendances);
                _db.SKMAttendanceSessions.Remove(obj);
                return await _db.SaveChangesAsync();
            }
        }

        // Adds unmarked rows for Active students who joined the class after the session was created.
        // Safe to run more than once: it only adds students who don't have a row yet.
        public async Task<int> SyncStudents(int id, Guid userId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var session = await _db.SKMAttendanceSessions.FirstOrDefaultAsync(s => s.Id == id);
                if (session == null)
                {
                    return 0;
                }

                var existingStudentIds = await _db.SKMAttendances
                    .Where(a => a.SKMAttendanceSessionId == id)
                    .Select(a => a.SKMStudentId)
                    .ToListAsync();

                var missingStudentIds = await _db.SKMStudents
                    .Where(s => s.SKMClassId == session.SKMClassId
                             && s.Status == SKMConstants.StudentStatus_Active
                             && !existingStudentIds.Contains(s.Id))
                    .Select(s => s.Id)
                    .ToListAsync();

                foreach (var studentId in missingStudentIds)
                {
                    _db.SKMAttendances.Add(new SKMAttendance
                    {
                        SKMAttendanceSessionId = id,
                        SKMStudentId = studentId,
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
