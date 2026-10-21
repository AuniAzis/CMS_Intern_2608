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
                                  join s in _db.SKMStudents on a.SKMStudentId equals s.Id
                                  where a.SKMAttendanceSessionId == skmAttendanceSessionId
                                  orderby s.Name
                                  select new { Attendance = a, StudentName = s.Name, s.StudentNumber })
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
                var data = await (from a in _db.SKMAttendances
                                  join ses in _db.SKMAttendanceSessions on a.SKMAttendanceSessionId equals ses.Id
                                  join c in _db.SKMClasses on ses.SKMClassId equals c.Id
                                  where a.SKMStudentId == skmStudentId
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
