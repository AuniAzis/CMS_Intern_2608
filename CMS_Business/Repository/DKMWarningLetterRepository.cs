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
                var student = (await DKMStudentQuery.ToDtos(_db, DKMStudentQuery.Enrollments(_db).Where(e => e.Id == objDTO.DKMStudentId))).FirstOrDefault();
                if (student == null)
                {
                    throw new InvalidOperationException("Student not found.");
                }

                var summary = (await BuildSummaries(_db, new List<DKMStudentDTO> { student })).Single();
                var cannotSendReason = CannotSendReason(objDTO.LetterType, summary.AbsenceDays, summary.Letters.Select(l => l.LetterType), summary.LetterThresholds);
                if (cannotSendReason != null)
                {
                    throw new InvalidOperationException(cannotSendReason);
                }
                // Unlike SKM, a DKM Final Warning doesn't have to arrange a meeting; the registry may still add one.

                var obj = _mapper.Map<DKMWarningLetterDTO, DKMWarningLetter>(objDTO);
                obj.Id = 0;
                obj.DKMClassId = summary.LatestClassId;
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
                var students = DKMStudentQuery.Enrollments(_db).Where(s => s.Status == DKMConstants.StudentStatus_Active);
                if (instructorId != null)
                {
                    students = DKMStudentQuery.TaughtBy(_db, instructorId.Value).Where(s => s.Status == DKMConstants.StudentStatus_Active);
                }

                var result = await BuildSummaries(_db, await DKMStudentQuery.ToDtos(_db, students));
                return result.OrderByDescending(s => s.AbsenceDays).ThenBy(s => s.StudentName).ToList();
            }
        }

        public async Task<DKMAbsenceSummaryDTO> GetAbsenceSummary(int dkmStudentId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var student = (await DKMStudentQuery.ToDtos(_db, DKMStudentQuery.Enrollments(_db).Where(e => e.Id == dkmStudentId))).FirstOrDefault();
                if (student == null)
                {
                    return new DKMAbsenceSummaryDTO();
                }
                return (await BuildSummaries(_db, new List<DKMStudentDTO> { student })).Single();
            }
        }

        /// <summary>
        /// The one place the letter rule lives: why this letter can NOT be sent now, or null when it can.
        /// Letters go out once each, in order W1 -> W2 -> FW (the SKM Level 4 / DKM policy has no reminder), and only
        /// once the student's absence (sessions marked Absent without approved leave, 0.5 day each) reaches the
        /// letter's threshold: the student's programme's (thresholds, from the Programme page), or else the module's default of
        /// W1 2 days, W2 4, FW 6 (DKMConstants.WarningLetterThresholdDays).
        /// </summary>
        public static string? CannotSendReason(string letterType, double absenceDays, IEnumerable<string> sentLetterTypes,
                                               IReadOnlyDictionary<string, double>? thresholds = null)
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

            // The student's programme's day for the letter (Programme page), or else the module's default.
            var threshold = thresholds != null && thresholds.TryGetValue(letterType, out var days) ? days : DKMConstants.WarningLetterThresholdDays(letterType);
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
        private async Task<List<DKMAbsenceSummaryDTO>> BuildSummaries(ApplicationDbContext _db, List<DKMStudentDTO> students)
        {
            var studentIds = students.Select(s => s.Id).ToList();
            var memberships = await _db.DKMClassStudents.Where(cs => studentIds.Contains(cs.DKMStudentId)).ToListAsync();
            // When each letter is due for each student's programme (Programme page; blank = the module's default)
            var programmeIds = students.Where(s => s.SKMDKMProgrammeId != null).Select(s => s.SKMDKMProgrammeId!.Value).Distinct().ToList();
            var thresholdRows = await _db.SKMDKMProgrammeLetterThresholds.Where(t => programmeIds.Contains(t.SKMDKMProgrammeId)).ToListAsync();
            var batchIds = students.Where(s => s.BatchId != null).Select(s => s.BatchId!.Value).Distinct().ToList();
            var headInstructors = await _db.TVETCompanies.Where(b => batchIds.Contains(b.Id) && b.HeadInstructorId != null)
                .ToDictionaryAsync(b => b.Id, b => b.HeadInstructorId!.Value);
            var absences = await (from a in _db.DKMAttendances
                                  join ses in _db.DKMAttendanceSessions on a.DKMAttendanceSessionId equals ses.Id
                                  join c in _db.DKMClasses on ses.DKMClassId equals c.Id
                                  where studentIds.Contains(a.DKMStudentId) && a.Status == DKMConstants.AttendanceStatus_Absent
                                  orderby ses.SessionDate, ses.Session descending
                                  select new { Attendance = a, ses.SessionDate, ses.Session, ses.DKMClassId, ClassName = c.Name })
                                 .ToListAsync();
            var classIds = memberships.Select(m => m.DKMClassId).Concat(absences.Select(a => a.DKMClassId)).Distinct().ToList();
            var classes = await _db.DKMClasses.Where(c => classIds.Contains(c.Id)).ToListAsync();
            var approvedLeave = await _db.DKMLeaveApplications
                .Where(l => studentIds.Contains(l.DKMStudentId) && l.Status == DKMConstants.LeaveStatus_Approved)
                .ToListAsync();
            var letters = await _db.DKMWarningLetters
                .Where(w => studentIds.Contains(w.DKMStudentId))
                .OrderBy(w => w.SentDate)
                .ToListAsync();

            return students.Select(student =>
            {
                var myLeave = approvedLeave.Where(l => l.DKMStudentId == student.Id).ToList();
                var myAbsences = absences.Where(a => a.Attendance.DKMStudentId == student.Id).ToList();
                // A student is in one class per course: the letters name their intake and go to its head instructor,
                // or else to the instructor of the class of their latest absence (or the class they joined last).
                var myMemberships = memberships.Where(m => m.DKMStudentId == student.Id).ToList();
                var latestClassId = myAbsences.LastOrDefault()?.DKMClassId
                                    ?? myMemberships.OrderByDescending(m => m.CreatedDate).Select(m => (int?)m.DKMClassId).FirstOrDefault();
                var latestClass = classes.FirstOrDefault(c => c.Id == latestClassId);
                var instructorId = student.BatchId != null && headInstructors.TryGetValue(student.BatchId.Value, out var head)
                    ? head
                    : latestClass?.InstructorId ?? Guid.Empty;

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
                var thresholds = Services.SKMDKMAttendancePolicy.Thresholds(SKMDKMConstants.Module_DKM, thresholdRows.Where(r => r.SKMDKMProgrammeId == student.SKMDKMProgrammeId));

                return new DKMAbsenceSummaryDTO
                {
                    DKMStudentId = student.Id,
                    StudentName = student.Name,
                    StudentNumber = student.StudentNumber,
                    EduEmail = student.EduEmail,
                    Programme = student.Programme,
                    StudentStatus = student.Status,
                    DKMClassIds = myMemberships.Select(m => m.DKMClassId).ToList(),
                    ClassName = student.BatchName ?? student.ClassNames,
                    InstructorId = instructorId,
                    LatestClassId = latestClassId,
                    BatchId = student.BatchId,
                    UnexcusedAbsences = unexcused,
                    ExcusedSessions = myAbsences.Count - unexcused.Count,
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
