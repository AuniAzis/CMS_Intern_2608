using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using CMS_Business.Repository.IRepository;
using CMSWeb_Server.Service.IService; // for IExtendedEmailSender
using Microsoft.Azure.WebJobs;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using CMS_Models;

namespace CMS_Functions.Functions
{
    /// <summary>
    /// Weekly (Friday 2:00 PM MYT / 06:00 UTC) email to lecturers listing students who have ANY unmarked (NULL) attendance sessions
    /// for their classes in the current semester, up to current week (cutoff at study week start).
    /// </summary>
    public class WeeklyNullAttendanceEmailFunction
    {
        private readonly IUserRepository _userRepository;
        private readonly IExtendedEmailSender _emailSender;
        private readonly ISemesterRepository _semesterRepository;
        private readonly IClassRepository _classRepository;
        private readonly IAttendanceStudentRepository _attendanceStudentRepository;
        private readonly IEnrollmentRepository _enrollmentRepository;
        private readonly IPublicHolidayRepository _publicHolidayRepository;
        private readonly IConfiguration _configuration;

        public WeeklyNullAttendanceEmailFunction(
            IUserRepository userRepository,
            IExtendedEmailSender emailSender,
            ISemesterRepository semesterRepository,
            IClassRepository classRepository,
            IAttendanceStudentRepository attendanceStudentRepository,
            IEnrollmentRepository enrollmentRepository,
            IPublicHolidayRepository publicHolidayRepository,
            IConfiguration configuration)
        {
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
            _emailSender = emailSender ?? throw new ArgumentNullException(nameof(emailSender));
            _semesterRepository = semesterRepository ?? throw new ArgumentNullException(nameof(semesterRepository));
            _classRepository = classRepository ?? throw new ArgumentNullException(nameof(classRepository));
            _attendanceStudentRepository = attendanceStudentRepository ?? throw new ArgumentNullException(nameof(attendanceStudentRepository));
            _enrollmentRepository = enrollmentRepository ?? throw new ArgumentNullException(nameof(enrollmentRepository));
            _publicHolidayRepository = publicHolidayRepository ?? throw new ArgumentNullException(nameof(publicHolidayRepository));
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }

        private string? GetConnectionString()
        {
            var cs = _configuration["SqlConnectionString"];
            if (!string.IsNullOrWhiteSpace(cs)) return cs;
            cs = _configuration["ConnectionStrings:DefaultConnection"];
            return string.IsNullOrWhiteSpace(cs) ? null : cs;
        }

        [FunctionName("WeeklyNullAttendanceEmailFunction")]
        // Actual schedule: Friday 06:00 UTC (14:00 MYT)
        //public async Task Run([TimerTrigger("0 */1 * * * *")] TimerInfo timer, ILogger log)

        public async Task Run([TimerTrigger("0 0 6 * * 5")] TimerInfo timer, ILogger log)
        {
            log.LogInformation("WeeklyNullAttendanceEmailFunction triggered at UTC {Time}", DateTime.UtcNow.AddHours(8));

            var connString = GetConnectionString();
            if (string.IsNullOrWhiteSpace(connString))
            {
                log.LogError("Connection string missing; aborting.");
                return;
            }

            SemesterDTO? currentSemester;
            try
            {
                currentSemester = await _semesterRepository.GetCurrentSem();
            }
            catch (Exception ex)
            {
                log.LogError(ex, "Failed retrieving current semester.");
                return;
            }
            if (currentSemester == null || currentSemester.Id == 0)
            {
                log.LogInformation("No current semester detected.");
                return;
            }

            // Compute cutoff and current week (same logic as page)
            DateTime semesterStart = currentSemester.StartDate.Date;
            DateTime studyWeekStart = currentSemester.StudyWeekStartDate.Date;
            DateTime todayLocal = DateTime.UtcNow.AddHours(8).Date; // MYT
            DateTime cutoffDate = todayLocal > studyWeekStart ? studyWeekStart : todayLocal;
            if (cutoffDate < semesterStart) cutoffDate = semesterStart;

            // Fetch public holidays for the semester to exclude full-week holidays from week numbering
            IEnumerable<PublicHolidayDTO> publicHolidays = new List<PublicHolidayDTO>();
            try
            {
                publicHolidays = await _publicHolidayRepository.GetPublicHolidays(semesterStart, currentSemester.EndDate.Date);
            }
            catch (Exception ex)
            {
                log.LogWarning(ex, "Failed retrieving public holidays; week numbers may not account for full-week holidays.");
            }

            int currentWeek = AdjustedWeekNumber(cutoffDate, semesterStart, publicHolidays);
            if (currentWeek < 1) currentWeek = 1;

            IEnumerable<ClassDTO>? allClasses;
            try
            {
                allClasses = await _classRepository.GetAll();
            }
            catch (Exception ex)
            {
                log.LogError(ex, "Failed retrieving classes.");
                return;
            }
            if (allClasses == null)
            {
                log.LogInformation("Class repository returned null.");
                return;
            }

            var semesterClasses = allClasses.Where(c => c.SemesterId == currentSemester.Id).ToList();
            if (!semesterClasses.Any())
            {
                log.LogInformation("No classes found for semester {SemesterName}", currentSemester.Name);
                return;
            }

            // lecturerId -> list of student null attendance entries
            var nullAttendanceByLecturer = new Dictionary<Guid, List<NullAttendanceEntry>>();

            foreach (var cls in semesterClasses)
            {
                IEnumerable<AttendanceStudentDTO>? attendanceDetails = null;
                try
                {
                    attendanceDetails = await _attendanceStudentRepository.GetReportAttendanceNoAutoAbsent(cls.Id);
                }
                catch (Exception ex)
                {
                    log.LogError(ex, "Error retrieving attendance report for ClassId {ClassId}", cls.Id);
                    continue;
                }
                if (attendanceDetails == null) continue;

                var upToCutoff = attendanceDetails.Where(a => a.AttendanceDate.Date <= cutoffDate).ToList();
                if (!upToCutoff.Any()) continue; // skip classes with no sessions yet

                var grouped = upToCutoff
                    .GroupBy(a => new { a.StudentId, a.StdName })
                    .Select(g => new
                    {
                        g.Key.StudentId,
                        g.Key.StdName,
                        TotalSessions = g.Count(),
                        NullRecords = g.Where(x => string.IsNullOrWhiteSpace(x.Status)).ToList()
                    })
                    .Where(g => g.NullRecords.Any());

                foreach (var st in grouped)
                {
                    string studentNumber = "-";
                    try
                    {
                        var enrollment = await _enrollmentRepository.GetByStudentIDActivePending(st.StudentId);
                        if (enrollment != null && !string.IsNullOrWhiteSpace(enrollment.StudentNumber))
                        {
                            studentNumber = enrollment.StudentNumber;
                        }
                    }
                    catch (Exception exEnroll)
                    {
                        log.LogWarning(exEnroll, "Failed fetching enrollment for student {StudentId}", st.StudentId);
                    }

                    var nullWeeks = st.NullRecords
                        .Select(r => AdjustedWeekNumber(r.AttendanceDate, semesterStart, publicHolidays))
                        .Distinct()
                        .OrderBy(w => w)
                        .ToList();

                    if (!nullAttendanceByLecturer.ContainsKey(cls.LecturerId))
                    {
                        nullAttendanceByLecturer[cls.LecturerId] = new List<NullAttendanceEntry>();
                    }
                    nullAttendanceByLecturer[cls.LecturerId].Add(new NullAttendanceEntry
                    {
                        ClassId = cls.Id,
                        ClassName = cls.Name ?? ($"Class {cls.Id}"),
                        StudentId = st.StudentId,
                        StudentName = st.StdName,
                        StudentNumber = studentNumber,
                        TotalSessions = st.TotalSessions,
                        NullSessionCount = st.NullRecords.Count,
                        NullWeeks = nullWeeks,
                        EarliestNullWeek = nullWeeks.FirstOrDefault(),
                        CurrentWeek = currentWeek
                    });
                }
            }

            int emailsSent = 0;
            foreach (var kvp in nullAttendanceByLecturer)
            {
                var lecturerId = kvp.Key;
                var entries = kvp.Value;
                if (entries == null || entries.Count == 0) continue;

                string email;
                try
                {
                    email = await _userRepository.GetEmail(lecturerId);
                }
                catch (Exception exEmail)
                {
                    log.LogError(exEmail, "Failed retrieving email for lecturer {LecturerId}", lecturerId);
                    continue;
                }
                if (string.IsNullOrWhiteSpace(email))
                {
                    log.LogWarning("Lecturer {LecturerId} has no email; skipping null attendance notification.", lecturerId);
                    continue;
                }

                var groupedByClass = entries
                    .GroupBy(e => new { e.ClassId, e.ClassName })
                    .OrderBy(g => g.Key.ClassName)
                    .ToList();

                // Build HTML table
                var tableRows = new List<string>();
                int rowCounter = 1;
                foreach (var classGroup in groupedByClass)
                {
                    foreach (var entry in classGroup.OrderBy(e => e.StudentName))
                    {
                        tableRows.Add($"<tr>" +
                            $"<td>{rowCounter}</td>" +
                            $"<td>{System.Net.WebUtility.HtmlEncode(classGroup.Key.ClassName)}</td>" +
                            $"<td>{System.Net.WebUtility.HtmlEncode(entry.StudentNumber)}</td>" +
                            $"<td>{System.Net.WebUtility.HtmlEncode(entry.StudentName)}</td>" +
                            $"<td>{entry.TotalSessions}</td>" +
                            $"<td><span style='color:#d9534f;font-weight:bold'>{entry.NullSessionCount}</span></td>" +
                            $"<td>{System.Net.WebUtility.HtmlEncode(string.Join(",", entry.NullWeeks))}</td>" +
                            $"<td>{entry.EarliestNullWeek}</td>" +
                            $"<td>{entry.CurrentWeek}</td>" +
                            "</tr>");
                        rowCounter++;
                    }
                }
                var tableBody = string.Join("", tableRows);

                var subject = $"[CMS] Weekly Unmarked Attendance Alert ({entries.Count} record(s))";
                var body = $@"<html><body>" +
                    $"<p>Dear Lecturer,</p>" +
                    $"<p>The following students in your classes for <strong>{System.Net.WebUtility.HtmlEncode(currentSemester.Name)}</strong> have one or more attendance sessions with <strong>NULL (unmarked)</strong> status up to week {currentWeek} (cut-off {cutoffDate:dd MMM yyyy}).</p>" +
                    $"<table style='border-collapse:collapse;width:100%;' border='1' cellpadding='4'>" +
                    $"<thead style='background:#f0f0f0'><tr>" +
                    "<th>#</th><th>Class</th><th>Student No</th><th>Student Name</th><th>Total Sessions</th><th>Unmarked</th><th>Weeks Unmarked</th><th>Earliest Week</th><th>Current Week</th>" +
                    "</tr></thead><tbody>" + tableBody + "</tbody></table>" +
                    "<p>Please update the attendance records for these sessions promptly to ensure accurate tracking.</p>" +
                    "<p><i>This is an automated weekly email (Friday 2:30 PM MYT). Do not reply.</i></p>" +
                    "</body></html>";

                try
                {
                    await _emailSender.SendEmailAsync(email, subject, body);
                    //await _emailSender.SendEmailAsync("nurul-auni.azis@vitrox.edu.my", subject, body);
                    emailsSent++;
                }
                catch (Exception exSend)
                {
                    log.LogError(exSend, "Failed sending null attendance email to Lecturer {LecturerId}", lecturerId);
                }
            }

            if (emailsSent == 0)
            {
                log.LogInformation("No unmarked attendance records found; no emails sent.");
            }
            else
            {
                log.LogInformation("Weekly null attendance alert sent to {Count} lecturer(s).", emailsSent);
            }
        }

        private static int WeekNumber(DateTime date, DateTime semesterStart) => (int)Math.Floor((date.Date - semesterStart).TotalDays / 7) + 1;

        /// <summary>
        /// Calculate adjusted week number excluding full-week holidays (Mon-Fri covered by merged public holidays).
        /// </summary>
        private static int AdjustedWeekNumber(DateTime date, DateTime semesterStart, IEnumerable<PublicHolidayDTO> holidays)
        {
            int days = (date.Date - semesterStart.Date).Days;
            if (days < 0) return 0;

            int rawWeek = (days / 7) + 1;

            if (holidays != null && holidays.Any())
            {
                // Merge overlapping/adjacent holidays
                var merged = MergeHolidayPeriods(holidays);
                int skippedWeeks = 0;
                for (int w = 1; w < rawWeek; w++)
                {
                    DateTime weekStart = semesterStart.Date.AddDays((w - 1) * 7);
                    DateTime weekEnd = weekStart.AddDays(4); // Friday
                    if (merged.Any(m => m.Start.Date <= weekStart.Date && m.End.Date >= weekEnd.Date))
                    {
                        skippedWeeks++;
                    }
                }
                return rawWeek - skippedWeeks;
            }

            return rawWeek;
        }

        private static List<(DateTime Start, DateTime End)> MergeHolidayPeriods(IEnumerable<PublicHolidayDTO> holidays)
        {
            var sorted = holidays.OrderBy(h => h.StartDate).ToList();
            var merged = new List<(DateTime Start, DateTime End)>();
            foreach (var h in sorted)
            {
                if (merged.Count > 0 && h.StartDate.Date <= merged[merged.Count - 1].End.Date.AddDays(1))
                {
                    var last = merged[merged.Count - 1];
                    merged[merged.Count - 1] = (last.Start, h.EndDate.Date > last.End.Date ? h.EndDate : last.End);
                }
                else
                {
                    merged.Add((h.StartDate, h.EndDate));
                }
            }
            return merged;
        }

        private class NullAttendanceEntry
        {
            public int ClassId { get; set; }
            public string ClassName { get; set; } = string.Empty;
            public int StudentId { get; set; }
            public string StudentName { get; set; } = string.Empty;
            public string StudentNumber { get; set; } = string.Empty;
            public int TotalSessions { get; set; }
            public int NullSessionCount { get; set; }
            public List<int> NullWeeks { get; set; } = new();
            public int EarliestNullWeek { get; set; }
            public int CurrentWeek { get; set; }
        }
    }
}
