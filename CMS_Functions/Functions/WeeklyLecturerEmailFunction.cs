using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using CMS_Business.Repository.IRepository;
using CMSWeb_Server.Service.IService;
using Microsoft.Azure.WebJobs;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using CMS_Models;

namespace CMS_Functions.Functions
{
    /// <summary>
    /// Weekly lecturer reminder email for classes with students exceeding absence threshold.
    /// Runs every Friday 15:30 Malaysia Time (UTC+8) -> 07:30 UTC.
    /// Cron: 0 30 7 * * 5
    /// </summary>
    public class WeeklyLecturerEmailFunction
    {
        private readonly IUserRepository _userRepository;
        private readonly IExtendedEmailSender _emailSender;
        private readonly ISemesterRepository _semesterRepository;
        private readonly IClassRepository _classRepository;
        private readonly IAttendanceStudentRepository _attendanceStudentRepository;
        private readonly IConfiguration _configuration; // injected config

        private const double Threshold = 10.0; // % absence threshold
        private const string ConnErrMarker = "ConnectionString property has not been initialized";

        public WeeklyLecturerEmailFunction(
            IUserRepository userRepository,
            IExtendedEmailSender emailSender,
            ISemesterRepository semesterRepository,
            IClassRepository classRepository,
            IAttendanceStudentRepository attendanceStudentRepository,
            IConfiguration configuration)
        {
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
            _emailSender = emailSender ?? throw new ArgumentNullException(nameof(emailSender));
            _semesterRepository = semesterRepository ?? throw new ArgumentNullException(nameof(semesterRepository));
            _classRepository = classRepository ?? throw new ArgumentNullException(nameof(classRepository));
            _attendanceStudentRepository = attendanceStudentRepository ?? throw new ArgumentNullException(nameof(attendanceStudentRepository));
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }

        private string? GetConnectionString()
        {
            // Preferred explicit key (Azure Functions local.settings Values)
            var cs = _configuration["SqlConnectionString"];
            if (!string.IsNullOrWhiteSpace(cs)) return cs;

            // Fallback to ConnectionStrings:DefaultConnection pattern
            cs = _configuration["ConnectionStrings:DefaultConnection"];
            return string.IsNullOrWhiteSpace(cs) ? null : cs;
        }

        [FunctionName("WeeklyLecturerEmailFunction")]

        //public async Task Run([TimerTrigger("0 */1 * * * *")] TimerInfo timer, ILogger log)

        public async Task Run([TimerTrigger("0 30 7 * * 5")] TimerInfo timer, ILogger log)
        {
            log.LogInformation("WeeklyLecturerEmailFunction triggered at MYT {Time}", DateTime.UtcNow.AddHours(8));

            var connString = GetConnectionString();
            if (string.IsNullOrWhiteSpace(connString))
            {
                log.LogError("SqlConnectionString/DefaultConnection missing. Skipping processing.");
                return;
            }

            try
            {
                var currentSemester = await _semesterRepository.GetCurrentSem();
                if (currentSemester == null)
                {
                    log.LogInformation("No current semester. Skipping weekly lecturer email.");
                    return;
                }

                var allClassesRaw = await _classRepository.GetAll();
                if (allClassesRaw == null)
                {
                    log.LogWarning("Class repository returned null. Skipping.");
                    return;
                }

                // Filter classes for current semester
                var allClasses = allClassesRaw
                    .Where(c => c.SemesterId == currentSemester.Id)
                    .ToList();

                if (!allClasses.Any())
                {
                    log.LogInformation("No classes found for current semester {Sem}", currentSemester.Name);
                    return;
                }

                // Pre-flight: test attendance repo on one class only; abort early if connection string issue.
                var testClass = allClasses.First();
                try
                {
                    var testAttendance = await _attendanceStudentRepository.GetReportAttendance(testClass.Id);
                    _ = testAttendance?.Any();
                }
                catch (Exception exTest)
                {
                    if (exTest.Message.Contains(ConnErrMarker, StringComparison.OrdinalIgnoreCase))
                    {
                        log.LogError(exTest, "Pre-flight attendance repository failed (class {ClassId}). Connection string not initialized. Aborting run.", testClass.Id);
                        return;
                    }
                    log.LogWarning(exTest, "Pre-flight attendance repository threw non-connection error; continuing.");
                }

                // Group classes by lecturer
                var classesByLecturer = allClasses.GroupBy(c => c.LecturerId);
                int lecturersEmailed = 0;
                bool abortDueToConn = false;

                foreach (var lecturerGroup in classesByLecturer)
                {
                    if (abortDueToConn) break;

                    var lecturerId = lecturerGroup.Key;
                    string lecturerEmail;
                    try
                    {
                        lecturerEmail = await _userRepository.GetEmail(lecturerId);
                    }
                    catch (Exception exEmail)
                    {
                        log.LogError(exEmail, "Failed retrieving email for lecturer {LecturerId}", lecturerId);
                        continue;
                    }
                    if (string.IsNullOrWhiteSpace(lecturerEmail))
                    {
                        log.LogWarning("Lecturer {LecturerId} has no email. Skipping.", lecturerId);
                        continue;
                    }

                    var highAbsenceRecords = new List<(string ClassName, string StudentName, double PercentageAbsent)>();

                    foreach (var cls in lecturerGroup)
                    {
                        if (abortDueToConn) break;
                        try
                        {
                            var attendanceDetails = await _attendanceStudentRepository.GetReportAttendance(cls.Id);
                            if (attendanceDetails == null || !attendanceDetails.Any())
                            {
                                log.LogInformation("Skipping ClassId {ClassId} - no attendance records.", cls.Id);
                                continue;
                            }

                            var grouped = attendanceDetails
                                .GroupBy(a => new { a.StudentId, a.StdName })
                                .Select(g => new
                                {
                                    g.Key.StudentId,
                                    g.Key.StdName,
                                    PercentageAbsent = g.Max(x => x.PercentageAbsent),
                                    ClassName = cls.Name ?? $"Class {cls.Id}"
                                })
                                .Where(x => x.PercentageAbsent >= Threshold)
                                .ToList();

                            foreach (var row in grouped)
                            {
                                highAbsenceRecords.Add((row.ClassName, row.StdName, row.PercentageAbsent));
                            }
                        }
                        catch (Exception exCls)
                        {
                            log.LogError(exCls, "Error processing attendance for ClassId {ClassId}. ConnectionStringPresent={HasConn}", cls.Id, !string.IsNullOrWhiteSpace(connString));
                            if (exCls.Message.Contains(ConnErrMarker, StringComparison.OrdinalIgnoreCase))
                            {
                                abortDueToConn = true;
                                log.LogError("Aborting remaining processing due to connection string initialization failure.");
                            }
                        }
                    }

                    if (abortDueToConn) break;
                    if (!highAbsenceRecords.Any()) continue;

                    var tableRows = string.Join("", highAbsenceRecords
                        .OrderByDescending(r => r.PercentageAbsent)
                        .ThenBy(r => r.ClassName)
                        .ThenBy(r => r.StudentName)
                        .Select((r, idx) =>
                            $"<tr><td>{idx + 1}</td><td>{System.Net.WebUtility.HtmlEncode(r.ClassName)}</td><td>{System.Net.WebUtility.HtmlEncode(r.StudentName)}</td><td>{r.PercentageAbsent:0.##}%</td></tr>"));

                    string htmlBody = $@"<html><body><p>Dear Lecturer,</p>
<p>The following students in your classes have absence rates at or above {Threshold}% as of {DateTime.UtcNow.AddHours(8):dd MMM yyyy} (MYT) in <strong>{System.Net.WebUtility.HtmlEncode(currentSemester.Name)}</strong>.</p>
<table style='border-collapse:collapse;width:100%;' border='1' cellpadding='4'>
<thead><tr style='background:#f0f0f0'><th>#</th><th>Class</th><th>Student</th><th>% Absent</th></tr></thead>
<tbody>{tableRows}</tbody></table>
<p>Please review and take appropriate follow-up actions with these students.</p>
<p><i>This is an automated weekly email. Do not reply.</i></p></body></html>";

                    string subject = $"[CMS] Weekly Absence Alert ({highAbsenceRecords.Count} student(s) >= {Threshold}%)";

                    try
                    {
                        await _emailSender.SendEmailAsync(lecturerEmail, subject, htmlBody);
                        //await _emailSender.SendEmailAsync("nurul-auni.azis@vitrox.edu.my", subject, htmlBody);
                        lecturersEmailed++;
                    }
                    catch (Exception exSend)
                    {
                        log.LogError(exSend, "Failed sending absence alert email to Lecturer {LecturerId}", lecturerId);
                    }
                }

                if (abortDueToConn)
                {
                    log.LogWarning("Weekly lecturer absence alert aborted early due to connection string failure.");
                    return;
                }

                log.LogInformation("Weekly lecturer absence alert sent to {Count} lecturer(s).", lecturersEmailed);
            }
            catch (Exception ex)
            {
                log.LogError(ex, "WeeklyLecturerEmailFunction failed: {Message}", ex.Message);
                throw;
            }
        }
    }
}
