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
                var student = (await SKMStudentQuery.ToDtos(_db, SKMStudentQuery.Enrollments(_db).Where(e => e.Id == objDTO.SKMStudentId))).FirstOrDefault();
                if (student == null)
                {
                    throw new InvalidOperationException("Student not found.");
                }

                var summary = (await BuildSummaries(_db, new List<SKMStudentDTO> { student })).Single();
                var cannotSendReason = CannotSendReason(objDTO.LetterType, summary.AbsenceDays, summary.Letters.Select(l => l.LetterType), summary.LetterThresholds);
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
                obj.SKMClassId = summary.LatestClassId;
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
                var students = SKMStudentQuery.Enrollments(_db).Where(s => s.Status == SKMConstants.StudentStatus_Active);
                if (instructorId != null)
                {
                    students = SKMStudentQuery.TaughtBy(_db, instructorId.Value).Where(s => s.Status == SKMConstants.StudentStatus_Active);
                }

                var result = await BuildSummaries(_db, await SKMStudentQuery.ToDtos(_db, students));
                return result.OrderByDescending(s => s.AbsenceDays).ThenBy(s => s.StudentName).ToList();
            }
        }

        public async Task<SKMAbsenceSummaryDTO> GetAbsenceSummary(int skmStudentId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var student = (await SKMStudentQuery.ToDtos(_db, SKMStudentQuery.Enrollments(_db).Where(e => e.Id == skmStudentId))).FirstOrDefault();
                if (student == null)
                {
                    return new SKMAbsenceSummaryDTO();
                }
                return (await BuildSummaries(_db, new List<SKMStudentDTO> { student })).Single();
            }
        }

        /// <summary>
        /// The one place the letter rule lives: why this letter can NOT be sent now, or null when it can.
        /// Letters go out once each, in order R1 -> W1 -> W2 -> FW, and only once the student's absence reaches the
        /// letter's threshold: the student's programme's (thresholds, from the Programme page), or else the module's default of
        /// R1 3 days, W1 6, W2 8, FW 10. Absence counts every absence, the same as the leave balance:
        /// approved leave plus sessions marked Absent without approved leave (0.5 day each) plus 0.5 day for every 3 Late
        /// sessions, see BuildSummaries.
        /// </summary>
        public static string? CannotSendReason(string letterType, double absenceDays, IEnumerable<string> sentLetterTypes,
                                               IReadOnlyDictionary<string, double>? thresholds = null)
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

            // The student's programme's day for the letter (Programme page), or else the module's default.
            var threshold = thresholds != null && thresholds.TryGetValue(letterType, out var days) ? days : SKMConstants.WarningLetterThresholdDays(letterType);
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
        // every approved leave application, plus each session marked Absent that no approved leave covers (0.5 day), plus
        // 0.5 day for every 3 sessions marked Late that no approved leave covers (SKMConstants.LateDays). Unmarked sessions
        // are not absences.
        private async Task<List<SKMAbsenceSummaryDTO>> BuildSummaries(ApplicationDbContext _db, List<SKMStudentDTO> students)
        {
            var studentIds = students.Select(s => s.Id).ToList();
            var memberships = await _db.SKMClassStudents.Where(cs => studentIds.Contains(cs.SKMStudentId)).ToListAsync();
            // When each letter is due for each student's programme (Programme page; blank = the module's default)
            var programmeIds = students.Where(s => s.SKMDKMProgrammeId != null).Select(s => s.SKMDKMProgrammeId!.Value).Distinct().ToList();
            var thresholdRows = await _db.SKMDKMProgrammeLetterThresholds.Where(t => programmeIds.Contains(t.SKMDKMProgrammeId)).ToListAsync();
            var batchIds = students.Where(s => s.BatchId != null).Select(s => s.BatchId!.Value).Distinct().ToList();
            var headInstructors = await _db.TVETCompanies.Where(b => batchIds.Contains(b.Id) && b.HeadInstructorId != null)
                .ToDictionaryAsync(b => b.Id, b => b.HeadInstructorId!.Value);
            var absences = await (from a in _db.SKMAttendances
                                  join ses in _db.SKMAttendanceSessions on a.SKMAttendanceSessionId equals ses.Id
                                  join c in _db.SKMClasses on ses.SKMClassId equals c.Id
                                  where studentIds.Contains(a.SKMStudentId) && a.Status == SKMConstants.AttendanceStatus_Absent
                                  orderby ses.SessionDate, ses.Session descending
                                  select new { Attendance = a, ses.SessionDate, ses.Session, ses.SKMClassId, ClassName = c.Name })
                                 .ToListAsync();
            var lates = await (from a in _db.SKMAttendances
                               join ses in _db.SKMAttendanceSessions on a.SKMAttendanceSessionId equals ses.Id
                               where studentIds.Contains(a.SKMStudentId) && a.Status == SKMConstants.AttendanceStatus_Late
                               select new { a.SKMStudentId, a.SKMAttendanceSessionId, ses.SessionDate, ses.Session })
                              .ToListAsync();
            var classIds = memberships.Select(m => m.SKMClassId).Concat(absences.Select(a => a.SKMClassId)).Distinct().ToList();
            var classes = await _db.SKMClasses.Where(c => classIds.Contains(c.Id)).ToListAsync();
            var approvedLeave = await _db.SKMLeaveApplications
                .Where(l => studentIds.Contains(l.SKMStudentId) && l.Status == SKMConstants.LeaveStatus_Approved)
                .ToListAsync();
            var letters = await _db.SKMWarningLetters
                .Where(w => studentIds.Contains(w.SKMStudentId))
                .OrderBy(w => w.SentDate)
                .ToListAsync();

            return students.Select(student =>
            {
                var myLeave = approvedLeave.Where(l => l.SKMStudentId == student.Id).ToList();
                var myAbsences = absences.Where(a => a.Attendance.SKMStudentId == student.Id).ToList();
                // A student is in one class per course: the letters name their intake and go to its head instructor,
                // or else to the instructor of the class of their latest absence (or the class they joined last).
                var myMemberships = memberships.Where(m => m.SKMStudentId == student.Id).ToList();
                var latestClassId = myAbsences.LastOrDefault()?.SKMClassId
                                    ?? myMemberships.OrderByDescending(m => m.CreatedDate).Select(m => (int?)m.SKMClassId).FirstOrDefault();
                var latestClass = classes.FirstOrDefault(c => c.Id == latestClassId);
                var instructorId = student.BatchId != null && headInstructors.TryGetValue(student.BatchId.Value, out var head)
                    ? head
                    : latestClass?.InstructorId ?? Guid.Empty;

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
                var lateSessions = lates.Count(a => a.SKMStudentId == student.Id
                    && !myLeave.Any(l => SKMLeaveApplicationRepository.LeaveCoversSession(l, a.SKMAttendanceSessionId, a.SessionDate, a.Session)));
                var lateDays = SKMConstants.LateDays(lateSessions);
                var absenceDays = approvedLeaveDays + absentWithoutLeaveDays + lateDays;
                var next = NextLetterType(myLetters.Select(l => l.LetterType));
                var thresholds = Services.SKMDKMAttendancePolicy.Thresholds(SKMDKMConstants.Module_SKM, thresholdRows.Where(r => r.SKMDKMProgrammeId == student.SKMDKMProgrammeId));

                return new SKMAbsenceSummaryDTO
                {
                    SKMStudentId = student.Id,
                    StudentName = student.Name,
                    StudentNumber = student.StudentNumber,
                    EduEmail = student.EduEmail,
                    Programme = student.Programme,
                    StudentStatus = student.Status,
                    SKMClassIds = myMemberships.Select(m => m.SKMClassId).ToList(),
                    ClassName = student.BatchName ?? student.ClassNames,
                    InstructorId = instructorId,
                    LatestClassId = latestClassId,
                    BatchId = student.BatchId,
                    UnexcusedAbsences = unexcused,
                    ExcusedSessions = myAbsences.Count - unexcused.Count,
                    ApprovedLeave = _mapper.Map<List<SKMLeaveApplication>, List<SKMLeaveApplicationDTO>>(
                        myLeave.OrderBy(l => l.LeaveDate).ThenBy(l => l.Session).ToList()),
                    ApprovedLeaveDays = approvedLeaveDays,
                    AbsentWithoutLeaveDays = absentWithoutLeaveDays,
                    LateSessions = lateSessions,
                    LateDays = lateDays,
                    AbsenceDays = absenceDays,
                    Letters = myLetters,
                    NextLetterType = next,
                    LetterThresholds = thresholds.ToDictionary(t => t.Key, t => t.Value),
                    NextLetterDue = next != null && CannotSendReason(next, absenceDays, myLetters.Select(l => l.LetterType), thresholds) == null
                };
            }).ToList();
        }
    }
}
