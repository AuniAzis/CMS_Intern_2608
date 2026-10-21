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
    public class SKMWarningLetterRepository : ISKMWarningLetterRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;

        public SKMWarningLetterRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<SKMWarningLetterDTO> Create(SKMWarningLetterDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var student = await _db.SKMStudents.FirstOrDefaultAsync(s => s.Id == objDTO.SKMStudentId);
                if (student == null)
                {
                    throw new InvalidOperationException("Student not found.");
                }

                var summary = (await BuildSummaries(_db, new List<SKMStudent> { student })).Single();
                var cannotSendReason = CannotSendReason(objDTO.LetterType, summary.AbsenceDays, summary.Letters.Select(l => l.LetterType));
                if (cannotSendReason != null)
                {
                    throw new InvalidOperationException(cannotSendReason);
                }
                if (objDTO.LetterType == SKMConstants.WarningLetter_FW && string.IsNullOrWhiteSpace(objDTO.MeetingRemarks))
                {
                    throw new InvalidOperationException("The Final Warning must say when and how the meeting about the student's absenteeism will be held.");
                }

                var obj = _mapper.Map<SKMWarningLetterDTO, SKMWarningLetter>(objDTO);
                obj.Id = 0;
                obj.SKMClassId = student.SKMClassId;
                obj.AbsenceDaysAtSend = summary.AbsenceDays;
                obj.SentDate = DateTime.UtcNow.AddHours(8);
                if (obj.LetterType != SKMConstants.WarningLetter_FW)
                {
                    obj.MeetingRemarks = null;
                    obj.MeetingDate = null;
                    obj.MeetingVenue = null;
                }
                var addedObj = _db.SKMWarningLetters.Add(obj);
                await _db.SaveChangesAsync();

                return _mapper.Map<SKMWarningLetter, SKMWarningLetterDTO>(addedObj.Entity);
            }
        }

        public async Task<IEnumerable<SKMWarningLetterDTO>> GetAllByStudent(int skmStudentId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.SKMWarningLetters
                    .Where(w => w.SKMStudentId == skmStudentId)
                    .OrderBy(w => w.SentDate)
                    .ToListAsync();
                return _mapper.Map<IEnumerable<SKMWarningLetter>, IEnumerable<SKMWarningLetterDTO>>(data);
            }
        }

        public async Task<IEnumerable<SKMAbsenceSummaryDTO>> GetAbsenceSummaries(Guid? instructorId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var students = _db.SKMStudents.Where(s => s.Status == SKMConstants.StudentStatus_Active);
                if (instructorId != null)
                {
                    var classIds = await _db.SKMClasses.Where(c => c.InstructorId == instructorId.Value).Select(c => c.Id).ToListAsync();
                    students = students.Where(s => s.SKMClassId != null && classIds.Contains(s.SKMClassId.Value));
                }

                var result = await BuildSummaries(_db, await students.ToListAsync());
                return result.OrderByDescending(s => s.AbsenceDays).ThenBy(s => s.StudentName).ToList();
            }
        }

        public async Task<SKMAbsenceSummaryDTO> GetAbsenceSummary(int skmStudentId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var student = await _db.SKMStudents.FirstOrDefaultAsync(s => s.Id == skmStudentId);
                if (student == null)
                {
                    return new SKMAbsenceSummaryDTO();
                }
                return (await BuildSummaries(_db, new List<SKMStudent> { student })).Single();
            }
        }

        /// <summary>
        /// The one place the letter rule lives: why this letter can NOT be sent now, or null when it can.
        /// Letters go out once each, in order R1 -> W1 -> W2 -> FW, and only once the student's absence reaches the
        /// letter's threshold: R1 3 days, W1 6, W2 8, FW 10. Absence counts every absence, the same as the leave balance:
        /// approved leave plus sessions marked Absent without approved leave (0.5 day each), see BuildSummaries.
        /// </summary>
        public static string? CannotSendReason(string letterType, double absenceDays, IEnumerable<string> sentLetterTypes)
        {
            var order = SKMConstants.WarningLetters_All.ToList();
            var index = order.IndexOf(letterType);
            if (index < 0)
            {
                return "Unknown letter type.";
            }

            var sent = sentLetterTypes.ToHashSet();
            var title = SKMConstants.WarningLetterTitle(letterType);
            if (sent.Contains(letterType))
            {
                return $"The {title} has already been sent.";
            }
            if (index > 0 && !sent.Contains(order[index - 1]))
            {
                return $"The {SKMConstants.WarningLetterTitle(order[index - 1])} must be sent first.";
            }

            var threshold = SKMConstants.WarningLetterThresholdDays(letterType);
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
            return SKMConstants.WarningLetters_All.FirstOrDefault(t => !sent.Contains(t));
        }

        // Absence for each student, counted exactly as SKMLeaveApplicationRepository.GetLeaveBalance counts Absence Days:
        // every approved leave application, plus each session marked Absent that no approved leave covers (0.5 day).
        // Unmarked and Late sessions are not absences.
        private async Task<List<SKMAbsenceSummaryDTO>> BuildSummaries(ApplicationDbContext _db, List<SKMStudent> students)
        {
            var studentIds = students.Select(s => s.Id).ToList();
            var classIds = students.Where(s => s.SKMClassId != null).Select(s => s.SKMClassId!.Value).Distinct().ToList();

            var classes = await _db.SKMClasses.Where(c => classIds.Contains(c.Id)).ToListAsync();
            var absences = await (from a in _db.SKMAttendances
                                  join ses in _db.SKMAttendanceSessions on a.SKMAttendanceSessionId equals ses.Id
                                  join c in _db.SKMClasses on ses.SKMClassId equals c.Id
                                  where studentIds.Contains(a.SKMStudentId) && a.Status == SKMConstants.AttendanceStatus_Absent
                                  orderby ses.SessionDate, ses.Session descending
                                  select new { Attendance = a, ses.SessionDate, ses.Session, ClassName = c.Name })
                                 .ToListAsync();
            var approvedLeave = await _db.SKMLeaveApplications
                .Where(l => studentIds.Contains(l.SKMStudentId) && l.Status == SKMConstants.LeaveStatus_Approved)
                .ToListAsync();
            var letters = await _db.SKMWarningLetters
                .Where(w => studentIds.Contains(w.SKMStudentId))
                .OrderBy(w => w.SentDate)
                .ToListAsync();

            return students.Select(student =>
            {
                var skmClass = classes.FirstOrDefault(c => c.Id == student.SKMClassId);
                var myLeave = approvedLeave.Where(l => l.SKMStudentId == student.Id).ToList();
                var myAbsences = absences.Where(a => a.Attendance.SKMStudentId == student.Id).ToList();

                var unexcused = myAbsences
                    .Where(a => !myLeave.Any(l => SKMLeaveApplicationRepository.LeaveCoversSession(l, a.Attendance.SKMAttendanceSessionId, a.SessionDate, a.Session)))
                    .Select(a =>
                    {
                        var dto = _mapper.Map<SKMAttendance, SKMAttendanceDTO>(a.Attendance);
                        dto.SessionDate = a.SessionDate;
                        dto.Session = a.Session;
                        dto.ClassName = a.ClassName;
                        return dto;
                    })
                    .ToList();

                var myLetters = _mapper.Map<IEnumerable<SKMWarningLetter>, IEnumerable<SKMWarningLetterDTO>>(
                    letters.Where(w => w.SKMStudentId == student.Id)).ToList();
                var approvedLeaveDays = myLeave.Sum(l => l.Days);
                var absentWithoutLeaveDays = unexcused.Count * SKMConstants.AbsenceDaysPerSession;
                var absenceDays = approvedLeaveDays + absentWithoutLeaveDays;
                var next = NextLetterType(myLetters.Select(l => l.LetterType));

                return new SKMAbsenceSummaryDTO
                {
                    SKMStudentId = student.Id,
                    StudentName = student.Name,
                    StudentNumber = student.StudentNumber,
                    EduEmail = student.EduEmail,
                    Programme = student.Programme,
                    StudentStatus = student.Status,
                    SKMClassId = student.SKMClassId,
                    ClassName = skmClass?.Name,
                    InstructorId = skmClass?.InstructorId ?? Guid.Empty,
                    UnexcusedAbsences = unexcused,
                    ExcusedSessions = myAbsences.Count - unexcused.Count,
                    ApprovedLeave = _mapper.Map<List<SKMLeaveApplication>, List<SKMLeaveApplicationDTO>>(
                        myLeave.OrderBy(l => l.LeaveDate).ThenBy(l => l.Session).ToList()),
                    ApprovedLeaveDays = approvedLeaveDays,
                    AbsentWithoutLeaveDays = absentWithoutLeaveDays,
                    AbsenceDays = absenceDays,
                    Letters = myLetters,
                    NextLetterType = next,
                    NextLetterDue = next != null && CannotSendReason(next, absenceDays, myLetters.Select(l => l.LetterType)) == null
                };
            }).ToList();
        }
    }
}
