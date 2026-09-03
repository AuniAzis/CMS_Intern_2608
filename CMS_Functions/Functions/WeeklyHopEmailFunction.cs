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
    /// Weekly HOP reminder email for classes with students exceeding absence threshold.
    /// Runs every Friday 15:45 Malaysia Time (UTC+8) -> 07:45 UTC.
    /// Cron: 0 45 7 * * 5
    /// </summary>
    public class WeeklyHopEmailFunction
    {
        private readonly IUserRepository _userRepository;
        private readonly IExtendedEmailSender _emailSender;
        private readonly ISemesterRepository _semesterRepository;
        private readonly IClassRepository _classRepository;
        private readonly IAttendanceStudentRepository _attendanceStudentRepository;
        private readonly IProgrammeRepository _programmeRepository;
        private readonly IConfiguration _configuration;

        private const double Threshold = 10.0; // % absence threshold (>= 10%)
        private const string ConnErrMarker = "ConnectionString property has not been initialized";

        public WeeklyHopEmailFunction(
            IUserRepository userRepository,
            IExtendedEmailSender emailSender,
            ISemesterRepository semesterRepository,
            IClassRepository classRepository,
            IAttendanceStudentRepository attendanceStudentRepository,
            IProgrammeRepository programmeRepository,
            IConfiguration configuration)
        {
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
            _emailSender = emailSender ?? throw new ArgumentNullException(nameof(emailSender));
            _semesterRepository = semesterRepository ?? throw new ArgumentNullException(nameof(semesterRepository));
            _classRepository = classRepository ?? throw new ArgumentNullException(nameof(classRepository));
            _attendanceStudentRepository = attendanceStudentRepository ?? throw new ArgumentNullException(nameof(attendanceStudentRepository));
            _programmeRepository = programmeRepository ?? throw new ArgumentNullException(nameof(programmeRepository));
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }

        private string? GetConnectionString()
        {
            var cs = _configuration["SqlConnectionString"];
            if (!string.IsNullOrWhiteSpace(cs)) return cs;

            cs = _configuration["ConnectionStrings:DefaultConnection"];
            return string.IsNullOrWhiteSpace(cs) ? null : cs;
        }

        [FunctionName("WeeklyHopEmailFunction")]
        public async Task Run([TimerTrigger("0 */2 * * * *")] TimerInfo timer, ILogger log)

        //public async Task Run([TimerTrigger("0 45 7 * * 5")] TimerInfo timer, ILogger log)
        {
            log.LogInformation("WeeklyHopEmailFunction triggered at MYT {Time}", DateTime.UtcNow.AddHours(8));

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
                    log.LogInformation("No current semester. Skipping weekly HOP email.");
                    return;
                }

                var allClassesRaw = await _classRepository.GetAll();
                if (allClassesRaw == null)
                {
                    log.LogWarning("Class repository returned null. Skipping.");
                    return;
                }

                // Filter classes for current semester and with a ProgrammeId
                var allClasses = allClassesRaw
                    .Where(c => c.SemesterId == currentSemester.Id && c.ProgrammeId > 0)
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

                // Build user lookup for lecturer/HOP names
                var userLookups = _userRepository.GetAllUsers() ?? new List<UserLookup>();
                string GetUserName(Guid id)
                {
                    var u = userLookups.FirstOrDefault(x => x.LecturerId == id || x.HOPId == id);
                    if (u != null && !string.IsNullOrWhiteSpace(u.Name)) return u.Name;
                    // Fallback to email local-part as a name if available
                    var email = userLookups.FirstOrDefault(x => x.LecturerId == id || x.HOPId == id)?.Email;
                    if (string.IsNullOrWhiteSpace(email)) return id.ToString();
                    var local = email.Split('@')[0].Replace('.', ' ');
                    return System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(local);
                }

                var classesByProgramme = allClasses.GroupBy(c => c.ProgrammeId);
                int hopsEmailed = 0;
                bool abortDueToConn = false;

                foreach (var programmeGroup in classesByProgramme)
                {
                    if (abortDueToConn) break;

                    var programmeId = programmeGroup.Key;
                    ProgrammeDTO? programme = null;
                    try
                    {
                        programme = await _programmeRepository.Get(programmeId);
                    }
                    catch (Exception exProg)
                    {
                        log.LogError(exProg, "Failed to load programme {ProgrammeId}", programmeId);
                        continue;
                    }
                    if (programme == null || programme.HOPId == null)
                    {
                        log.LogWarning("Programme {ProgrammeId} has no HOP assigned. Skipping.", programmeId);
                        continue;
                    }

                    var hopId = programme.HOPId.Value;
                    var hopEmail = await _userRepository.GetEmail(hopId);
                    if (string.IsNullOrWhiteSpace(hopEmail))
                    {
                        log.LogWarning("HOP {HopId} has no email. Skipping programme {ProgrammeName}.", hopId, programme.Name);
                        continue;
                    }
                    var hopName = GetUserName(hopId);

                    var highAbsenceRecords = new List<(string ClassName, string LecturerName, string StudentName, double PercentageAbsent)>();

                    foreach (var cls in programmeGroup)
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

                            var lecturerName = GetUserName(cls.LecturerId);

                            var grouped = attendanceDetails
                                .GroupBy(a => new { a.StudentId, a.StdName })
                                .Select(g => new
                                {
                                    g.Key.StudentId,
                                    g.Key.StdName,
                                    PercentageAbsent = g.Max(x => x.PercentageAbsent),
                                    ClassName = cls.Name ?? $"Class {cls.Id}",
                                    LecturerName = lecturerName
                                })
                                .Where(x => x.PercentageAbsent >= Threshold) // use >= 10%
                                .ToList();

                            foreach (var row in grouped)
                            {
                                highAbsenceRecords.Add((row.ClassName, row.LecturerName, row.StdName, row.PercentageAbsent));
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

                    hopsEmailed++;

                    var tableRows = string.Join("", highAbsenceRecords
                        .OrderByDescending(r => r.PercentageAbsent)
                        .ThenBy(r => r.ClassName)
                        .ThenBy(r => r.StudentName)
                        .Select((r, idx) =>
                            $"<tr><td>{idx + 1}</td><td>{System.Net.WebUtility.HtmlEncode(r.ClassName)}</td><td>{System.Net.WebUtility.HtmlEncode(r.LecturerName)}</td><td>{System.Net.WebUtility.HtmlEncode(r.StudentName)}</td><td>{r.PercentageAbsent:0.##}%</td></tr>"));

                    string htmlBody = $@"<html><body><p>Dear {System.Net.WebUtility.HtmlEncode(hopName)},</p>
<p>The following students in the <strong>{System.Net.WebUtility.HtmlEncode(programme.Name)}</strong> programme have absence rates at or above {Threshold}% as of {DateTime.UtcNow.AddHours(8):dd MMM yyyy} (MYT) in <strong>{System.Net.WebUtility.HtmlEncode(currentSemester.Name)}</strong>.</p>
<table style='border-collapse:collapse;width:100%;' border='1' cellpadding='4'>
<thead><tr style='background:#f0f0f0'><th>#</th><th>Class</th><th>Lecturer</th><th>Student</th><th>% Absent</th></tr></thead>
<tbody>{tableRows}</tbody></table>
<p>Please review and coordinate follow-up actions with the respective lecturers.</p>
<p><i>This is an automated weekly email (Friday 3:45 PM MYT). Do not reply.</i></p></body></html>";

                    string subject = $"[CMS] Weekly Programme Absence Alert - {programme.Name} ({highAbsenceRecords.Count} student(s) ? {Threshold}%)";
                    await _emailSender.SendEmailAsync(hopEmail, subject, htmlBody);
                }

                if (abortDueToConn)
                {
                    log.LogWarning("Weekly HOP absence alert aborted early due to connection string failure.");
                    return;
                }

                log.LogInformation("Weekly HOP absence alert sent to {Count} HOP(s).", hopsEmailed);
            }
            catch (Exception ex)
            {
                log.LogError(ex, "WeeklyHopEmailFunction failed: {Message}", ex.Message);
                throw;
            }
        }
    }
}