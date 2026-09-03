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
    /// Sends a weekly email (Friday 2:30 PM MYT / 06:30 UTC) to lecturers listing their classes in the current semester
    /// that have no attendance records yet (empty attendance). Helps prompt initial attendance setup.
    /// </summary>
    public class WeeklyEmptyAttendanceEmailFunction
    {
        private readonly IUserRepository _userRepository;
        private readonly IExtendedEmailSender _emailSender;
        private readonly ISemesterRepository _semesterRepository;
        private readonly IClassRepository _classRepository;
        private readonly IAttendanceStudentRepository _attendanceStudentRepository;
        private readonly IConfiguration _configuration;

        public WeeklyEmptyAttendanceEmailFunction(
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
            var cs = _configuration["SqlConnectionString"];
            if (!string.IsNullOrWhiteSpace(cs)) return cs;
            cs = _configuration["ConnectionStrings:DefaultConnection"];
            return string.IsNullOrWhiteSpace(cs) ? null : cs;
        }

        [FunctionName("WeeklyEmptyAttendanceEmailFunction")]
        //public async Task Run([TimerTrigger("0 */5 * * * *")] TimerInfo timer, ILogger log) // for testing every 5 minutes
        public async Task Run([TimerTrigger("0 30 6 * * 5")] TimerInfo timer, ILogger log)
        {
            log.LogInformation("WeeklyEmptyAttendanceEmailFunction triggered at MYT {Time}", DateTime.UtcNow.AddHours(8));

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

            // lecturerId -> list of classes with empty attendance
            var emptyAttendanceByLecturer = new Dictionary<Guid, List<EmptyAttendanceClass>>();

            foreach (var cls in semesterClasses)
            {
                IEnumerable<AttendanceStudentDTO>? attendanceDetails = null;
                try
                {
                    attendanceDetails = await _attendanceStudentRepository.GetReportAttendance(cls.Id);
                }
                catch (Exception ex)
                {
                    log.LogError(ex, "Error retrieving attendance report for ClassId {ClassId}", cls.Id);
                    continue;
                }

                // Check if class has no attendance records (empty)
                if (attendanceDetails == null || !attendanceDetails.Any())
                {
                    if (!emptyAttendanceByLecturer.ContainsKey(cls.LecturerId))
                    {
                        emptyAttendanceByLecturer[cls.LecturerId] = new List<EmptyAttendanceClass>();
                    }
                    emptyAttendanceByLecturer[cls.LecturerId].Add(new EmptyAttendanceClass
                    {
                        ClassId = cls.Id,
                        ClassName = cls.Name ?? $"Class {cls.Id}",
                        CourseCode = cls.Code ?? "-",
                        TotalStudents = cls.TotalStudent
                    });
                }
            }

            if (!emptyAttendanceByLecturer.Any())
            {
                log.LogInformation("No classes with empty attendance found; no emails sent.");
                return;
            }

            int emailsSent = 0;
            foreach (var kvp in emptyAttendanceByLecturer)
            {
                var lecturerId = kvp.Key;
                var emptyClasses = kvp.Value;
                if (emptyClasses == null || emptyClasses.Count == 0) continue;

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
                    log.LogWarning("Lecturer {LecturerId} has no email; skipping empty attendance notification.", lecturerId);
                    continue;
                }

                // Build HTML table
                var tableRows = new List<string>();
                int rowCounter = 1;
                foreach (var cls in emptyClasses.OrderBy(c => c.ClassName))
                {
                    tableRows.Add($"<tr>" +
                        $"<td>{rowCounter}</td>" +
                        $"<td>{System.Net.WebUtility.HtmlEncode(cls.CourseCode)}</td>" +
                        $"<td>{System.Net.WebUtility.HtmlEncode(cls.ClassName)}</td>" +
                        $"<td>{cls.TotalStudents}</td>" +
                        "</tr>");
                    rowCounter++;
                }
                var tableBody = string.Join("", tableRows);

                var subject = $"[CMS] Weekly Empty Attendance Alert ({emptyClasses.Count} class(es))";
                var body = $@"<html><body>" +
                    $"<p>Dear Lecturer,</p>" +
                    $"<p>The following classes assigned to you in <strong>{System.Net.WebUtility.HtmlEncode(currentSemester.Name)}</strong> currently have <strong>no attendance records</strong>.</p>" +
                    $"<table style='border-collapse:collapse;width:100%;' border='1' cellpadding='4'>" +
                    $"<thead style='background:#f0f0f0'><tr>" +
                    "<th>#</th><th>Course Code</th><th>Class Name</th><th>Total Students</th>" +
                    "</tr></thead><tbody>" + tableBody + "</tbody></table>" +
                    "<p>Please set up attendance for these classes to ensure accurate tracking of student attendance.</p>" +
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
                    log.LogError(exSend, "Failed sending empty attendance email to Lecturer {LecturerId}", lecturerId);
                }
            }

            if (emailsSent == 0)
            {
                log.LogInformation("No emails sent (all lecturers had missing emails or send failures).");
            }
            else
            {
                log.LogInformation("Weekly empty attendance alert sent to {Count} lecturer(s).", emailsSent);
            }
        }

        private class EmptyAttendanceClass
        {
            public int ClassId { get; set; }
            public string ClassName { get; set; } = string.Empty;
            public string CourseCode { get; set; } = string.Empty;
            public int TotalStudents { get; set; }
        }
    }
}
