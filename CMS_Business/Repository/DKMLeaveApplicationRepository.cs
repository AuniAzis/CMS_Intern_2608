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
    public class DKMLeaveApplicationRepository : IDKMLeaveApplicationRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;

        public DKMLeaveApplicationRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<DKMLeaveApplicationDTO> Create(DKMLeaveApplicationDTO objDTO)
        {
            if (objDTO.DKMAttendanceSessionId == null)
            {
                throw new InvalidOperationException("Please select the class session you are applying leave for.");
            }
            var result = await Apply(objDTO, new[] { objDTO.DKMAttendanceSessionId.Value });
            return result.First();
        }

        // Every session is checked before anything is saved, so either all applications are made or none.
        public async Task<IEnumerable<DKMLeaveApplicationDTO>> Apply(DKMLeaveApplicationDTO objDTO, IEnumerable<int> dkmAttendanceSessionIds, DateTime? today = null)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var now = (today ?? DateTime.UtcNow.AddHours(8)).Date;
                var sessionIds = dkmAttendanceSessionIds.Distinct().ToList();
                if (!sessionIds.Any())
                {
                    throw new InvalidOperationException("Please select at least one class session.");
                }

                var student = await DKMStudentQuery.Enrollments(_db).FirstOrDefaultAsync(e => e.Id == objDTO.DKMStudentId);
                if (student == null || student.Status != DKMConstants.StudentStatus_Active)
                {
                    throw new InvalidOperationException("Only active DKM students can apply for leave.");
                }
                if (!DKMConstants.LeaveTypes_All.Contains(objDTO.LeaveType))
                {
                    throw new InvalidOperationException("Please select a valid type of leave.");
                }
                if (string.IsNullOrWhiteSpace(objDTO.Reason))
                {
                    throw new InvalidOperationException("Please give a reason.");
                }
                if (objDTO.LeaveType == DKMConstants.LeaveType_Medical && string.IsNullOrWhiteSpace(objDTO.MCFileName))
                {
                    throw new InvalidOperationException("Please upload your medical certificate (MC) for medical leave.");
                }

                var sessions = await _db.DKMAttendanceSessions.Where(s => sessionIds.Contains(s.Id)).ToListAsync();
                if (sessions.Count != sessionIds.Count)
                {
                    throw new InvalidOperationException("One of the selected class sessions no longer exists. Please refresh and try again.");
                }

                var attendance = await _db.DKMAttendances
                    .Where(a => a.DKMStudentId == student.Id && sessionIds.Contains(a.DKMAttendanceSessionId))
                    .ToListAsync();
                var existing = await _db.DKMLeaveApplications
                    .Where(l => l.DKMStudentId == student.Id && l.DKMAttendanceSessionId != null && sessionIds.Contains(l.DKMAttendanceSessionId.Value))
                    .ToListAsync();
                var myClassIds = await _db.DKMClassStudents.Where(cs => cs.DKMStudentId == student.Id).Select(cs => cs.DKMClassId).ToListAsync();

                foreach (var session in sessions)
                {
                    var attendanceRow = attendance.FirstOrDefault(a => a.DKMAttendanceSessionId == session.Id);
                    if (!myClassIds.Contains(session.DKMClassId) && attendanceRow == null)
                    {
                        throw new InvalidOperationException($"The {session.Session} class on {session.SessionDate:d MMM yyyy} is not one of your classes.");
                    }

                    var cannotApplyReason = CannotApplyReason(session.SessionDate, now, attendanceRow?.Status,
                                                              existing.FirstOrDefault(l => l.DKMAttendanceSessionId == session.Id)?.Status);
                    if (cannotApplyReason != null)
                    {
                        throw new InvalidOperationException($"{session.SessionDate:d MMM yyyy} ({session.Session}): {cannotApplyReason}");
                    }
                }

                var created = sessions.OrderBy(s => s.SessionDate).ThenByDescending(s => s.Session).Select(session =>
                {
                    var obj = _mapper.Map<DKMLeaveApplicationDTO, DKMLeaveApplication>(objDTO);
                    obj.Id = 0;
                    obj.DKMStudentId = student.Id;
                    obj.DKMClassId = session.DKMClassId;
                    obj.DKMAttendanceSessionId = session.Id;
                    obj.LeaveDate = session.SessionDate.Date;
                    obj.Session = DKMConstants.LeaveSessionFor(session.Session);
                    obj.Days = DKMConstants.LeaveDaysFor(obj.Session);
                    obj.Status = DKMConstants.LeaveStatus_Pending;
                    obj.DecisionRemarks = null;
                    obj.DecidedByUserId = null;
                    obj.DecidedDate = null;
                    obj.CreatedDate = DateTime.UtcNow.AddHours(8);
                    return obj;
                }).ToList();

                _db.DKMLeaveApplications.AddRange(created);
                await _db.SaveChangesAsync();

                return _mapper.Map<IEnumerable<DKMLeaveApplication>, IEnumerable<DKMLeaveApplicationDTO>>(created).ToList();
            }
        }

        /// <summary>
        /// The one place the leave rule lives: why a student may NOT apply for leave for a class session,
        /// or null when they may. Leave opens 3 days before the class and closes 7 days after it.
        /// Used by Apply and by the student's timetable (DKMAttendanceSessionRepository.GetAllForStudent).
        /// </summary>
        public static string? CannotApplyReason(DateTime sessionDate, DateTime today, string? attendanceStatus, string? existingLeaveStatus)
        {
            if (existingLeaveStatus != null)
            {
                return $"You have already applied for leave for this class ({existingLeaveStatus.ToLower()}).";
            }
            if (attendanceStatus == DKMConstants.AttendanceStatus_Present || attendanceStatus == DKMConstants.AttendanceStatus_Late)
            {
                return $"You were marked {attendanceStatus.ToLower()} for this class.";
            }

            var opens = DKMConstants.LeaveWindowOpens(sessionDate);
            var closes = DKMConstants.LeaveWindowCloses(sessionDate);
            if (today.Date < opens)
            {
                return $"Leave for this class opens on {opens:d MMM yyyy} ({DKMConstants.LeaveApply_DaysBeforeClass} days before the class).";
            }
            if (today.Date > closes)
            {
                return $"Leave for this class closed on {closes:d MMM yyyy} ({DKMConstants.LeaveApply_DaysAfterClass} days after the class).";
            }
            return null;
        }

        public async Task<DKMLeaveApplicationDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var result = await QueryWithNames(_db, _db.DKMLeaveApplications.Where(l => l.Id == id));
                return result.FirstOrDefault() ?? new DKMLeaveApplicationDTO();
            }
        }

        public async Task<IEnumerable<DKMLeaveApplicationDTO>> GetAll(string? status)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var query = _db.DKMLeaveApplications.AsQueryable();
                if (!string.IsNullOrEmpty(status))
                {
                    query = query.Where(l => l.Status == status);
                }
                return await QueryWithNames(_db, query);
            }
        }

        // Applications routed to the classes assigned to this instructor (DKMStudentQuery.ClassIdsTaughtBy): the ones they teach
        // and the classes of the batches they head or are a buddy of.
        public async Task<IEnumerable<DKMLeaveApplicationDTO>> GetAllByInstructor(Guid instructorId, string? status)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var classIds = await DKMStudentQuery.ClassIdsTaughtBy(_db, instructorId).ToListAsync();
                var query = _db.DKMLeaveApplications.Where(l => l.DKMClassId != null && classIds.Contains(l.DKMClassId.Value));
                if (!string.IsNullOrEmpty(status))
                {
                    query = query.Where(l => l.Status == status);
                }
                return await QueryWithNames(_db, query);
            }
        }

        public async Task<IEnumerable<DKMLeaveApplicationDTO>> GetAllByStudent(int dkmStudentId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                return await QueryWithNames(_db, _db.DKMLeaveApplications.Where(l => l.DKMStudentId == dkmStudentId));
            }
        }

        // Approve or reject. Only a Pending application can be decided, so a decision is never overwritten.
        public async Task<DKMLeaveApplicationDTO> Decide(int id, bool approve, string? remarks, Guid decidedByUserId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.DKMLeaveApplications.FirstOrDefaultAsync(l => l.Id == id);
                if (objFromDb == null || objFromDb.Status != DKMConstants.LeaveStatus_Pending)
                {
                    throw new InvalidOperationException("Only pending leave applications can be approved or rejected.");
                }

                objFromDb.Status = approve ? DKMConstants.LeaveStatus_Approved : DKMConstants.LeaveStatus_Rejected;
                objFromDb.DecisionRemarks = remarks;
                objFromDb.DecidedByUserId = decidedByUserId;
                objFromDb.DecidedDate = DateTime.UtcNow.AddHours(8);
                objFromDb.UpdatedByUserId = decidedByUserId;
                objFromDb.UpdatedDate = DateTime.UtcNow.AddHours(8);

                await _db.SaveChangesAsync();
                return _mapper.Map<DKMLeaveApplication, DKMLeaveApplicationDTO>(objFromDb);
            }
        }

        // Who is emailed when a student applies for leave and when it is approved or rejected (since 2026-10-29): the
        // instructors of the application's class, and the head instructor and buddies of the class's batch (of the student's
        // batch when the class has none). Their login emails, each once.
        public async Task<List<string>> GetNotifyEmails(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var leave = await _db.DKMLeaveApplications.AsNoTracking().FirstOrDefaultAsync(l => l.Id == id);
                if (leave == null)
                {
                    return new List<string>();
                }

                var userIds = new List<Guid>();
                var dkmClass = leave.DKMClassId == null ? null : await _db.DKMClasses.AsNoTracking().FirstOrDefaultAsync(c => c.Id == leave.DKMClassId);
                if (dkmClass != null)
                {
                    userIds.Add(dkmClass.InstructorId);
                    if (dkmClass.SecondInstructorId != null) userIds.Add(dkmClass.SecondInstructorId.Value);
                }
                var batchId = dkmClass?.TVETCompanyId
                    ?? await _db.TVETEnrollments.Where(e => e.Id == leave.DKMStudentId).Select(e => e.CompanyId).FirstOrDefaultAsync();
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

        public async Task<DKMLeaveBalanceDTO> GetLeaveBalance(int dkmStudentId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var student = await DKMStudentQuery.Enrollments(_db).FirstOrDefaultAsync(e => e.Id == dkmStudentId);
                if (student == null)
                {
                    return new DKMLeaveBalanceDTO();
                }

                var approvedLeave = await _db.DKMLeaveApplications
                    .Where(l => l.DKMStudentId == dkmStudentId && l.Status == DKMConstants.LeaveStatus_Approved)
                    .ToListAsync();
                var marked = await (from a in _db.DKMAttendances
                                    join ses in _db.DKMAttendanceSessions on a.DKMAttendanceSessionId equals ses.Id
                                    where a.DKMStudentId == dkmStudentId
                                       && (a.Status == DKMConstants.AttendanceStatus_Absent || a.Status == DKMConstants.AttendanceStatus_Late)
                                    select new { a.DKMAttendanceSessionId, a.Status, ses.SessionDate, ses.Session })
                                   .ToListAsync();
                var uncovered = marked
                    .Where(a => !approvedLeave.Any(l => LeaveCoversSession(l, a.DKMAttendanceSessionId, a.SessionDate, a.Session)))
                    .ToList();

                // Every absence uses up leave, applied for or not. An absence covered by approved leave is already
                // in daysTaken, so only the uncovered ones are added. Lateness uses up leave too: half a day for every
                // 3 Late sessions (DKMConstants.LateDays); a late class on approved leave is counted once, as leave.
                var daysTaken = approvedLeave.Sum(l => l.Days);
                var absentWithoutLeaveDays = uncovered.Count(a => a.Status == DKMConstants.AttendanceStatus_Absent) * DKMConstants.AbsenceDaysPerSession;
                var lateSessions = uncovered.Count(a => a.Status == DKMConstants.AttendanceStatus_Late);
                var lateDays = DKMConstants.LateDays(lateSessions);
                var absenceDays = daysTaken + absentWithoutLeaveDays + lateDays;
                // The student's own quota, or else their programme's (Programme page), or else the module's default.
                var programmeQuota = await _db.SKMDKMProgrammes.Where(p => p.Id == student.SKMDKMProgrammeId).Select(p => p.LeaveQuota).FirstOrDefaultAsync();
                var leaveQuota = Services.SKMDKMAttendancePolicy.LeaveQuota(student.LeaveQuota, programmeQuota, SKMDKMConstants.Module_DKM);

                return new DKMLeaveBalanceDTO
                {
                    DKMStudentId = dkmStudentId,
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
        public static bool LeaveCoversSession(DKMLeaveApplication leave, int dkmAttendanceSessionId, DateTime sessionDate, string session) =>
            leave.DKMAttendanceSessionId == dkmAttendanceSessionId
            || (leave.LeaveDate.Date == sessionDate.Date && DKMConstants.LeaveCoversAttendanceSession(leave.Session, session));

        private async Task<List<DKMLeaveApplicationDTO>> QueryWithNames(ApplicationDbContext _db, IQueryable<DKMLeaveApplication> applications)
        {
            var data = await (from l in applications
                              join s in _db.TVETEnrollments on l.DKMStudentId equals s.Id
                              join p in _db.TVETStudents on s.TVETStudentId equals p.Id
                              join c in _db.DKMClasses on l.DKMClassId equals (int?)c.Id into lc
                              from c in lc.DefaultIfEmpty()
                              join ses in _db.DKMAttendanceSessions on l.DKMAttendanceSessionId equals (int?)ses.Id into ls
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
                var dto = _mapper.Map<DKMLeaveApplication, DKMLeaveApplicationDTO>(x.Leave);
                dto.StudentName = x.StudentName;
                dto.StudentNumber = x.StudentNumber;
                dto.StudentEduEmail = x.EduEmail;                dto.ClassName = x.ClassName;
                dto.AttendanceSession = x.AttendanceSession;
                return dto;
            }).ToList();
        }
    }
}
