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
                                  join s in _db.DKMStudents on a.DKMStudentId equals s.Id
                                  where a.DKMAttendanceSessionId == dkmAttendanceSessionId
                                  orderby s.Name
                                  select new { Attendance = a, StudentName = s.Name, s.StudentNumber })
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
                var data = await (from a in _db.DKMAttendances
                                  join ses in _db.DKMAttendanceSessions on a.DKMAttendanceSessionId equals ses.Id
                                  join c in _db.DKMClasses on ses.DKMClassId equals c.Id
                                  where a.DKMStudentId == dkmStudentId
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
