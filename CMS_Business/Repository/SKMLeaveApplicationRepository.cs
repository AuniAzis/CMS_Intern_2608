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
    public class SKMLeaveApplicationRepository : ISKMLeaveApplicationRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;

        public SKMLeaveApplicationRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<SKMLeaveApplicationDTO> Create(SKMLeaveApplicationDTO objDTO)
        {
            if (objDTO.SKMAttendanceSessionId == null)
            {
                throw new InvalidOperationException("Please select the class session you are applying leave for.");
            }
            var result = await Apply(objDTO, new[] { objDTO.SKMAttendanceSessionId.Value });
            return result.First();
        }

        // Every session is checked before anything is saved, so either all applications are made or none.
        public async Task<IEnumerable<SKMLeaveApplicationDTO>> Apply(SKMLeaveApplicationDTO objDTO, IEnumerable<int> skmAttendanceSessionIds, DateTime? today = null)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var now = (today ?? DateTime.UtcNow.AddHours(8)).Date;
                var sessionIds = skmAttendanceSessionIds.Distinct().ToList();
                if (!sessionIds.Any())
                {
                    throw new InvalidOperationException("Please select at least one class session.");
                }

                var student = await SKMStudentQuery.Enrollments(_db).FirstOrDefaultAsync(e => e.Id == objDTO.SKMStudentId);
                if (student == null || student.Status != SKMConstants.StudentStatus_Active)
                {
                    throw new InvalidOperationException("Only active SKM students can apply for leave.");
                }
                if (!SKMConstants.LeaveTypes_All.Contains(objDTO.LeaveType))
                {
                    throw new InvalidOperationException("Please select a valid type of leave.");
                }
                if (string.IsNullOrWhiteSpace(objDTO.Reason))
                {
                    throw new InvalidOperationException("Please give a reason.");
                }
                if (objDTO.LeaveType == SKMConstants.LeaveType_Medical && string.IsNullOrWhiteSpace(objDTO.MCFileName))
                {
                    throw new InvalidOperationException("Please upload your medical certificate (MC) for medical leave.");
                }

                var sessions = await _db.SKMAttendanceSessions.Where(s => sessionIds.Contains(s.Id)).ToListAsync();
                if (sessions.Count != sessionIds.Count)
                {
                    throw new InvalidOperationException("One of the selected class sessions no longer exists. Please refresh and try again.");
                }

                var attendance = await _db.SKMAttendances
                    .Where(a => a.SKMStudentId == student.Id && sessionIds.Contains(a.SKMAttendanceSessionId))
                    .ToListAsync();
                var existing = await _db.SKMLeaveApplications
                    .Where(l => l.SKMStudentId == student.Id && l.SKMAttendanceSessionId != null && sessionIds.Contains(l.SKMAttendanceSessionId.Value))
                    .ToListAsync();
                var myClassIds = await _db.SKMClassStudents.Where(cs => cs.SKMStudentId == student.Id).Select(cs => cs.SKMClassId).ToListAsync();

                foreach (var session in sessions)
                {
                    var attendanceRow = attendance.FirstOrDefault(a => a.SKMAttendanceSessionId == session.Id);
                    if (!myClassIds.Contains(session.SKMClassId) && attendanceRow == null)
                    {
                        throw new InvalidOperationException($"The {session.Session} class on {session.SessionDate:d MMM yyyy} is not one of your classes.");
                    }

                    var cannotApplyReason = CannotApplyReason(session.SessionDate, now, attendanceRow?.Status,
                                                              existing.FirstOrDefault(l => l.SKMAttendanceSessionId == session.Id)?.Status);
                    if (cannotApplyReason != null)
                    {
                        throw new InvalidOperationException($"{session.SessionDate:d MMM yyyy} ({session.Session}): {cannotApplyReason}");
                    }
                }

                var created = sessions.OrderBy(s => s.SessionDate).ThenByDescending(s => s.Session).Select(session =>
                {
                    var obj = _mapper.Map<SKMLeaveApplicationDTO, SKMLeaveApplication>(objDTO);
                    obj.Id = 0;
                    obj.SKMStudentId = student.Id;
                    obj.SKMClassId = session.SKMClassId;
                    obj.SKMAttendanceSessionId = session.Id;
                    obj.LeaveDate = session.SessionDate.Date;
                    obj.Session = SKMConstants.LeaveSessionFor(session.Session);
                    obj.Days = SKMConstants.LeaveDaysFor(obj.Session);
                    obj.Status = SKMConstants.LeaveStatus_Pending;
                    obj.DecisionRemarks = null;
                    obj.DecidedByUserId = null;
                    obj.DecidedDate = null;
                    obj.CreatedDate = DateTime.UtcNow.AddHours(8);
                    return obj;
                }).ToList();

                _db.SKMLeaveApplications.AddRange(created);
                await _db.SaveChangesAsync();

                return _mapper.Map<IEnumerable<SKMLeaveApplication>, IEnumerable<SKMLeaveApplicationDTO>>(created).ToList();
            }
        }

        /// <summary>
        /// The one place the leave rule lives: why a student may NOT apply for leave for a class session,
        /// or null when they may. Leave opens 3 days before the class and closes 7 days after it.
        /// Used by Apply and by the student's timetable (SKMAttendanceSessionRepository.GetAllForStudent).
        /// </summary>
        public static string? CannotApplyReason(DateTime sessionDate, DateTime today, string? attendanceStatus, string? existingLeaveStatus)
        {
            if (existingLeaveStatus != null)
            {
                return $"You have already applied for leave for this class ({existingLeaveStatus.ToLower()}).";
            }
            if (attendanceStatus == SKMConstants.AttendanceStatus_Present || attendanceStatus == SKMConstants.AttendanceStatus_Late)
            {
                return $"You were marked {attendanceStatus.ToLower()} for this class.";
            }

            var opens = SKMConstants.LeaveWindowOpens(sessionDate);
            var closes = SKMConstants.LeaveWindowCloses(sessionDate);
            if (today.Date < opens)
            {
                return $"Leave for this class opens on {opens:d MMM yyyy} ({SKMConstants.LeaveApply_DaysBeforeClass} days before the class).";
            }
            if (today.Date > closes)
            {
                return $"Leave for this class closed on {closes:d MMM yyyy} ({SKMConstants.LeaveApply_DaysAfterClass} days after the class).";
            }
            return null;
        }

        public async Task<SKMLeaveApplicationDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var result = await QueryWithNames(_db, _db.SKMLeaveApplications.Where(l => l.Id == id));
                return result.FirstOrDefault() ?? new SKMLeaveApplicationDTO();
            }
        }

        public async Task<IEnumerable<SKMLeaveApplicationDTO>> GetAll(string? status)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var query = _db.SKMLeaveApplications.AsQueryable();
                if (!string.IsNullOrEmpty(status))
                {
                    query = query.Where(l => l.Status == status);
                }
                return await QueryWithNames(_db, query);
            }
        }

        // Applications routed to the classes assigned to this instructor (SKMStudentQuery.ClassIdsTaughtBy): the ones they teach
        // and the classes of the batches they head or are a buddy of.
        public async Task<IEnumerable<SKMLeaveApplicationDTO>> GetAllByInstructor(Guid instructorId, string? status)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var classIds = await SKMStudentQuery.ClassIdsTaughtBy(_db, instructorId).ToListAsync();
                var query = _db.SKMLeaveApplications.Where(l => l.SKMClassId != null && classIds.Contains(l.SKMClassId.Value));
                if (!string.IsNullOrEmpty(status))
                {
                    query = query.Where(l => l.Status == status);
                }
                return await QueryWithNames(_db, query);
            }
        }

        public async Task<IEnumerable<SKMLeaveApplicationDTO>> GetAllByStudent(int skmStudentId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                return await QueryWithNames(_db, _db.SKMLeaveApplications.Where(l => l.SKMStudentId == skmStudentId));
            }
        }

        // Approve or reject. Only a Pending application can be decided, so a decision is never overwritten.
        public async Task<SKMLeaveApplicationDTO> Decide(int id, bool approve, string? remarks, Guid decidedByUserId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.SKMLeaveApplications.FirstOrDefaultAsync(l => l.Id == id);
                if (objFromDb == null || objFromDb.Status != SKMConstants.LeaveStatus_Pending)
                {
                    throw new InvalidOperationException("Only pending leave applications can be approved or rejected.");
                }

                objFromDb.Status = approve ? SKMConstants.LeaveStatus_Approved : SKMConstants.LeaveStatus_Rejected;
                objFromDb.DecisionRemarks = remarks;
                objFromDb.DecidedByUserId = decidedByUserId;
                objFromDb.DecidedDate = DateTime.UtcNow.AddHours(8);
                objFromDb.UpdatedByUserId = decidedByUserId;
                objFromDb.UpdatedDate = DateTime.UtcNow.AddHours(8);

                await _db.SaveChangesAsync();
                return _mapper.Map<SKMLeaveApplication, SKMLeaveApplicationDTO>(objFromDb);
            }
        }

        // Who is emailed when a student applies for leave and when it is approved or rejected (since 2026-10-29): the
        // instructors of the application's class, and the head instructor and buddies of the class's batch (of the student's
        // batch when the class has none). Their login emails, each once.
        public async Task<List<string>> GetNotifyEmails(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var leave = await _db.SKMLeaveApplications.AsNoTracking().FirstOrDefaultAsync(l => l.Id == id);
                if (leave == null)
                {
                    return new List<string>();
                }

                var userIds = new List<Guid>();
                var skmClass = leave.SKMClassId == null ? null : await _db.SKMClasses.AsNoTracking().FirstOrDefaultAsync(c => c.Id == leave.SKMClassId);
                if (skmClass != null)
                {
                    userIds.Add(skmClass.InstructorId);
                    if (skmClass.SecondInstructorId != null) userIds.Add(skmClass.SecondInstructorId.Value);
                }
                var batchId = skmClass?.TVETCompanyId
                    ?? await _db.TVETEnrollments.Where(e => e.Id == leave.SKMStudentId).Select(e => e.CompanyId).FirstOrDefaultAsync();
                if (batchId != null)
                {
                    var headInstructorId = await _db.TVETCompanies.Where(b => b.Id == batchId).Select(b => b.HeadInstructorId).FirstOrDefaultAsync();
                    if (headInstructorId != null) userIds.Add(headInstructorId.Value);
                    userIds.AddRange(await _db.TVETCompanyBuddies.Where(b => b.TVETCompanyId == batchId).Select(b => b.UserId).ToListAsync());
                }

                var ids = userIds.Where(u => u != Guid.Empty).Select(u => u.ToString()).Distinct().ToList();
                var emails = await _db.Users.Where(u => ids.Contains(u.Id)).Select(u => u.Email).ToListAsync();
                return emails.Where(e => !string.IsNullOrWhiteSpace(e)).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            }
        }

        public async Task<SKMLeaveBalanceDTO> GetLeaveBalance(int skmStudentId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var student = await SKMStudentQuery.Enrollments(_db).FirstOrDefaultAsync(e => e.Id == skmStudentId);
                if (student == null)
                {
                    return new SKMLeaveBalanceDTO();
                }

                var approvedLeave = await _db.SKMLeaveApplications
                    .Where(l => l.SKMStudentId == skmStudentId && l.Status == SKMConstants.LeaveStatus_Approved)
                    .ToListAsync();
                var marked = await (from a in _db.SKMAttendances
                                    join ses in _db.SKMAttendanceSessions on a.SKMAttendanceSessionId equals ses.Id
                                    where a.SKMStudentId == skmStudentId
                                       && (a.Status == SKMConstants.AttendanceStatus_Absent || a.Status == SKMConstants.AttendanceStatus_Late)
                                    select new { a.SKMAttendanceSessionId, a.Status, ses.SessionDate, ses.Session })
                                   .ToListAsync();
                var uncovered = marked
                    .Where(a => !approvedLeave.Any(l => LeaveCoversSession(l, a.SKMAttendanceSessionId, a.SessionDate, a.Session)))
                    .ToList();

                // Every absence uses up leave, applied for or not. An absence covered by approved leave is already
                // in daysTaken, so only the uncovered ones are added. Lateness uses up leave too: half a day for every
                // 3 Late sessions (SKMConstants.LateDays); a late class on approved leave is counted once, as leave.
                var daysTaken = approvedLeave.Sum(l => l.Days);
                var absentWithoutLeaveDays = uncovered.Count(a => a.Status == SKMConstants.AttendanceStatus_Absent) * SKMConstants.AbsenceDaysPerSession;
                var lateSessions = uncovered.Count(a => a.Status == SKMConstants.AttendanceStatus_Late);
                var lateDays = SKMConstants.LateDays(lateSessions);
                var absenceDays = daysTaken + absentWithoutLeaveDays + lateDays;
                // The student's own quota, or else their programme's (Programme page), or else the module's default.
                var programmeQuota = await _db.SKMDKMProgrammes.Where(p => p.Id == student.SKMDKMProgrammeId).Select(p => p.LeaveQuota).FirstOrDefaultAsync();
                var leaveQuota = Services.SKMDKMAttendancePolicy.LeaveQuota(student.LeaveQuota, programmeQuota, SKMDKMConstants.Module_SKM);

                return new SKMLeaveBalanceDTO
                {
                    SKMStudentId = skmStudentId,
                    LeaveQuota = leaveQuota,
                    DaysTaken = daysTaken,
                    AbsentWithoutLeaveDays = absentWithoutLeaveDays,
                    LateSessions = lateSessions,
                    LateDays = lateDays,
                    AbsenceDays = absenceDays,
                    DaysRemaining = leaveQuota - absenceDays
                };
            }
        }

        /// <summary>
        /// Whether a leave application covers a class session: it was applied for that session, or (for a date-based
        /// application) it is on the same date for the matching AM / PM / Full Day. Used for the leave balance and the
        /// attendance letters, so both count an absence the same way.
        /// </summary>
        public static bool LeaveCoversSession(SKMLeaveApplication leave, int skmAttendanceSessionId, DateTime sessionDate, string session) =>
            leave.SKMAttendanceSessionId == skmAttendanceSessionId
            || (leave.LeaveDate.Date == sessionDate.Date && SKMConstants.LeaveCoversAttendanceSession(leave.Session, session));

        private async Task<List<SKMLeaveApplicationDTO>> QueryWithNames(ApplicationDbContext _db, IQueryable<SKMLeaveApplication> applications)
        {
            var data = await (from l in applications
                              join s in _db.TVETEnrollments on l.SKMStudentId equals s.Id
                              join p in _db.TVETStudents on s.TVETStudentId equals p.Id
                              join c in _db.SKMClasses on l.SKMClassId equals (int?)c.Id into lc
                              from c in lc.DefaultIfEmpty()
                              join ses in _db.SKMAttendanceSessions on l.SKMAttendanceSessionId equals (int?)ses.Id into ls
                              from ses in ls.DefaultIfEmpty()
                              orderby l.LeaveDate descending, l.Id descending
                              select new
                              {
                                  Leave = l,
                                  StudentName = p.Name,
                                  s.StudentNumber,
                                  s.EduEmail,                                  ClassName = c != null ? c.Name : null,
                                  AttendanceSession = ses != null ? ses.Session : null
                              })
                             .ToListAsync();

            return data.Select(x =>
            {
                var dto = _mapper.Map<SKMLeaveApplication, SKMLeaveApplicationDTO>(x.Leave);
                dto.StudentName = x.StudentName;
                dto.StudentNumber = x.StudentNumber;
                dto.StudentEduEmail = x.EduEmail;                dto.ClassName = x.ClassName;
                dto.AttendanceSession = x.AttendanceSession;
                return dto;
            }).ToList();
        }
    }
}
