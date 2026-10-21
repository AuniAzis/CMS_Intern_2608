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
    public class DKMWarningLetterRepository : IDKMWarningLetterRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;

        public DKMWarningLetterRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<DKMWarningLetterDTO> Create(DKMWarningLetterDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var student = await _db.DKMStudents.FirstOrDefaultAsync(s => s.Id == objDTO.DKMStudentId);
                if (student == null)
                {
                    throw new InvalidOperationException("Student not found.");
                }

                var summary = (await BuildSummaries(_db, new List<DKMStudent> { student })).Single();
                var cannotSendReason = CannotSendReason(objDTO.LetterType, summary.AbsenceDays, summary.Letters.Select(l => l.LetterType));
                if (cannotSendReason != null)
                {
                    throw new InvalidOperationException(cannotSendReason);
                }
                // Unlike SKM, a DKM Final Warning doesn't have to arrange a meeting; the registry may still add one.

                var obj = _mapper.Map<DKMWarningLetterDTO, DKMWarningLetter>(objDTO);
                obj.Id = 0;
                obj.DKMClassId = student.DKMClassId;
                obj.AbsenceDaysAtSend = summary.AbsenceDays;
                obj.SentDate = DateTime.UtcNow.AddHours(8);
                if (obj.LetterType != DKMConstants.WarningLetter_FW)
                {
                    obj.MeetingRemarks = null;
                    obj.MeetingDate = null;
                    obj.MeetingVenue = null;
                }
                var addedObj = _db.DKMWarningLetters.Add(obj);
                await _db.SaveChangesAsync();

                return _mapper.Map<DKMWarningLetter, DKMWarningLetterDTO>(addedObj.Entity);
            }
        }

        public async Task<IEnumerable<DKMWarningLetterDTO>> GetAllByStudent(int dkmStudentId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.DKMWarningLetters
                    .Where(w => w.DKMStudentId == dkmStudentId)
                    .OrderBy(w => w.SentDate)
                    .ToListAsync();
                return _mapper.Map<IEnumerable<DKMWarningLetter>, IEnumerable<DKMWarningLetterDTO>>(data);
            }
        }

        public async Task<IEnumerable<DKMAbsenceSummaryDTO>> GetAbsenceSummaries(Guid? instructorId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var students = _db.DKMStudents.Where(s => s.Status == DKMConstants.StudentStatus_Active);
                if (instructorId != null)
                {
                    var classIds = await _db.DKMClasses.Where(c => c.InstructorId == instructorId.Value).Select(c => c.Id).ToListAsync();
                    students = students.Where(s => s.DKMClassId != null && classIds.Contains(s.DKMClassId.Value));
                }

                var result = await BuildSummaries(_db, await students.ToListAsync());
                return result.OrderByDescending(s => s.AbsenceDays).ThenBy(s => s.StudentName).ToList();
            }
        }

        public async Task<DKMAbsenceSummaryDTO> GetAbsenceSummary(int dkmStudentId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var student = await _db.DKMStudents.FirstOrDefaultAsync(s => s.Id == dkmStudentId);
                if (student == null)
                {
                    return new DKMAbsenceSummaryDTO();
                }
                return (await BuildSummaries(_db, new List<DKMStudent> { student })).Single();
            }
        }

        /// <summary>
        /// The one place the letter rule lives: why this letter can NOT be sent now, or null when it can.
        /// Letters go out once each, in order W1 -> W2 -> FW (the SKM Level 4 / DKM policy has no reminder), and only
        /// once the student's absence (sessions marked Absent without approved leave, 0.5 day each) reaches the
        /// letter's threshold: W1 2 days, W2 4, FW 6 (DKMConstants.WarningLetterThresholdDays).
        /// </summary>
        public static string? CannotSendReason(string letterType, double absenceDays, IEnumerable<string> sentLetterTypes)
        {
            var order = DKMConstants.WarningLetters_All.ToList();
            var index = order.IndexOf(letterType);
            if (index < 0)
            {
                return "Unknown letter type.";
            }

            var sent = sentLetterTypes.ToHashSet();
            var title = DKMConstants.WarningLetterTitle(letterType);
            if (sent.Contains(letterType))
            {
                return $"The {title} has already been sent.";
            }
            if (index > 0 && !sent.Contains(order[index - 1]))
            {
                return $"The {DKMConstants.WarningLetterTitle(order[index - 1])} must be sent first.";
            }

            var threshold = DKMConstants.WarningLetterThresholdDays(letterType);
            if (absenceDays < threshold)
            {
                return $"The {title} is sent from {threshold} days of absence; the student has {absenceDays} day(s).";
            }
            return null;
        }

        /// <summary>The next letter in order that hasn't been sent, or null once every letter has gone out.</summary>
        public static string? NextLetterType(IEnumerable<string> sentLetterTypes)
        {
            var sent = sentLetterTypes.ToHashSet();
            return DKMConstants.WarningLetters_All.FirstOrDefault(t => !sent.Contains(t));
        }

        // Absence for each student: sessions marked Absent, split into excused (an approved leave application
        // covers the session) and unexcused. Unmarked and Late sessions are not absences.
        private async Task<List<DKMAbsenceSummaryDTO>> BuildSummaries(ApplicationDbContext _db, List<DKMStudent> students)
        {
            var studentIds = students.Select(s => s.Id).ToList();
            var classIds = students.Where(s => s.DKMClassId != null).Select(s => s.DKMClassId!.Value).Distinct().ToList();

            var classes = await _db.DKMClasses.Where(c => classIds.Contains(c.Id)).ToListAsync();
            var absences = await (from a in _db.DKMAttendances
                                  join ses in _db.DKMAttendanceSessions on a.DKMAttendanceSessionId equals ses.Id
                                  join c in _db.DKMClasses on ses.DKMClassId equals c.Id
                                  where studentIds.Contains(a.DKMStudentId) && a.Status == DKMConstants.AttendanceStatus_Absent
                                  orderby ses.SessionDate, ses.Session descending
                                  select new { Attendance = a, ses.SessionDate, ses.Session, ClassName = c.Name })
                                 .ToListAsync();
            var approvedLeave = await _db.DKMLeaveApplications
                .Where(l => studentIds.Contains(l.DKMStudentId) && l.Status == DKMConstants.LeaveStatus_Approved)
                .ToListAsync();
            var letters = await _db.DKMWarningLetters
                .Where(w => studentIds.Contains(w.DKMStudentId))
                .OrderBy(w => w.SentDate)
                .ToListAsync();

            return students.Select(student =>
            {
                var dkmClass = classes.FirstOrDefault(c => c.Id == student.DKMClassId);
                var myLeave = approvedLeave.Where(l => l.DKMStudentId == student.Id).ToList();
                var myAbsences = absences.Where(a => a.Attendance.DKMStudentId == student.Id).ToList();

                var unexcused = myAbsences
                    .Where(a => !myLeave.Any(l => DKMLeaveApplicationRepository.LeaveCoversSession(l, a.Attendance.DKMAttendanceSessionId, a.SessionDate, a.Session)))
                    .Select(a =>
                    {
                        var dto = _mapper.Map<DKMAttendance, DKMAttendanceDTO>(a.Attendance);
                        dto.SessionDate = a.SessionDate;
                        dto.Session = a.Session;
                        dto.ClassName = a.ClassName;
                        return dto;
                    })
                    .ToList();

                var myLetters = _mapper.Map<IEnumerable<DKMWarningLetter>, IEnumerable<DKMWarningLetterDTO>>(
                    letters.Where(w => w.DKMStudentId == student.Id)).ToList();
                var absenceDays = unexcused.Count * DKMConstants.AbsenceDaysPerSession;
                var next = NextLetterType(myLetters.Select(l => l.LetterType));

                return new DKMAbsenceSummaryDTO
                {
                    DKMStudentId = student.Id,
                    StudentName = student.Name,
                    StudentNumber = student.StudentNumber,
                    EduEmail = student.EduEmail,
                    Programme = student.Programme,
                    StudentStatus = student.Status,
                    DKMClassId = student.DKMClassId,
                    ClassName = dkmClass?.Name,
                    InstructorId = dkmClass?.InstructorId ?? Guid.Empty,
                    UnexcusedAbsences = unexcused,
                    ExcusedSessions = myAbsences.Count - unexcused.Count,
                    AbsenceDays = absenceDays,
                    Letters = myLetters,
                    NextLetterType = next,
                    NextLetterDue = next != null && CannotSendReason(next, absenceDays, myLetters.Select(l => l.LetterType)) == null
                };
            }).ToList();
        }
    }
}
