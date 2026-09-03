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
    /// Azure Function to automatically send probation letters to students with GPA <= 2.00
    /// 5 minutes after the semester's ResultDate (exam release date).
    /// Runs every 5 minutes to check if any semester's ResultDate has just passed.
    /// </summary>
    public class ProbationLetterEmailFunction
    {
        private readonly IResultSlipDataRepository _resultSlipDataRepository;
        private readonly ISemesterRepository _semesterRepository;
        private readonly IStudentRepository _studentRepository;
        private readonly IEnrollmentRepository _enrollmentRepository;
        private readonly IProgrammeRepository _programmeRepository;
        private readonly ISchoolRepository _schoolRepository;
        private readonly IUserRepository _userRepository;
        private readonly IExtendedEmailSender _emailSender;
        private readonly IConfiguration _configuration;

        private const double GPA_THRESHOLD = 2.00;

        // ===== TEST MODE: Set to true to bypass time window check =====
        // TODO: Remove before deploying to production
        private const bool TEST_MODE = true;
        // ===============================================================

        public ProbationLetterEmailFunction(
            IResultSlipDataRepository resultSlipDataRepository,
            ISemesterRepository semesterRepository,
            IStudentRepository studentRepository,
            IEnrollmentRepository enrollmentRepository,
            IProgrammeRepository programmeRepository,
            ISchoolRepository schoolRepository,
            IUserRepository userRepository,
            IExtendedEmailSender emailSender,
            IConfiguration configuration)
        {
            _resultSlipDataRepository = resultSlipDataRepository ?? throw new ArgumentNullException(nameof(resultSlipDataRepository));
            _semesterRepository = semesterRepository ?? throw new ArgumentNullException(nameof(semesterRepository));
            _studentRepository = studentRepository ?? throw new ArgumentNullException(nameof(studentRepository));
            _enrollmentRepository = enrollmentRepository ?? throw new ArgumentNullException(nameof(enrollmentRepository));
            _programmeRepository = programmeRepository ?? throw new ArgumentNullException(nameof(programmeRepository));
            _schoolRepository = schoolRepository ?? throw new ArgumentNullException(nameof(schoolRepository));
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
            _emailSender = emailSender ?? throw new ArgumentNullException(nameof(emailSender));
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }

        /// <summary>
        /// Timer function that runs every 5 minutes to check for probation letter sending.
        /// Cron expression: "0 */5 * * * *" = every 5 minutes
        /// </summary>
        [FunctionName("ProbationLetterEmailFunction")]
        public async Task Run([TimerTrigger("0 */5 * * * *")] TimerInfo timer, ILogger log)
        {
            var nowMYT = DateTime.UtcNow.AddHours(8); // Malaysia Time
            log.LogInformation("ProbationLetterEmailFunction triggered at MYT {Time}", nowMYT);

            try
            {
                // Get current semester
                var currentSemester = await _semesterRepository.GetCurrentSem();
                if (currentSemester == null || currentSemester.Id == 0)
                {
                    log.LogInformation("No current semester found. Skipping probation letter check.");
                    return;
                }

                // Check if ResultDate (exam release date) has passed within the last 10 minutes
                // This gives a window to catch the 5-minute mark after release
                var resultDate = currentSemester.ResultDate;
                var fiveMinutesAfterRelease = resultDate.AddMinutes(5);
                var tenMinutesAfterRelease = resultDate.AddMinutes(10);

                // Only process if we are within the 5-10 minute window after ResultDate
                // This ensures we send exactly once, ~5 minutes after the release
                if (!TEST_MODE && (nowMYT < fiveMinutesAfterRelease || nowMYT > tenMinutesAfterRelease))
                {
                    log.LogInformation("Not within probation letter sending window. ResultDate: {ResultDate}, Current MYT: {Now}", resultDate, nowMYT);
                    return;
                }

                log.LogInformation("Within probation letter window. Processing students with GPA <= {Threshold} for semester {Semester}", GPA_THRESHOLD, currentSemester.Name);

                // Get students with low GPA who haven't received probation letter
                var studentsForProbation = await _resultSlipDataRepository.GetStudentsWithLowGPAForProbation(currentSemester.Id, GPA_THRESHOLD);

                if (studentsForProbation == null || !studentsForProbation.Any())
                {
                    log.LogInformation("No students found requiring probation letters for semester {Semester}", currentSemester.Name);
                    return;
                }

                log.LogInformation("Found {Count} students requiring probation letters", studentsForProbation.Count());

                int successCount = 0;
                int failCount = 0;

                foreach (var resultSlip in studentsForProbation)
                {
                    try
                    {
                        // Get student details
                        var student = await _studentRepository.Get(resultSlip.StudentId);
                        if (student == null)
                        {
                            log.LogWarning("Student not found with ID {StudentId}", resultSlip.StudentId);
                            failCount++;
                            continue;
                        }

                        // Get enrollment
                        var enrollment = await _enrollmentRepository.GetByStudentIDActivePending(resultSlip.StudentId);
                        if (enrollment == null)
                        {
                            log.LogWarning("No active enrollment found for student {StudentId}", resultSlip.StudentId);
                            failCount++;
                            continue;
                        }

                        // Get programme
                        ProgrammeDTO programme = null;
                        if (enrollment.ProgrammeId.HasValue)
                        {
                            programme = await _programmeRepository.Get(enrollment.ProgrammeId.Value);
                        }

                        // Build CC list: HOS, HOP, and Registry emails
                        var ccEmails = new List<string>();

                        // Add HOP email
                        if (programme?.HOPId != null)
                        {
                            var hopEmail = await _userRepository.GetEmail(programme.HOPId.Value);
                            if (!string.IsNullOrWhiteSpace(hopEmail))
                                ccEmails.Add(hopEmail);
                        }

                        // Add HOS email (from School linked to enrollment)
                        if (enrollment.SchoolId.HasValue)
                        {
                            var school = await _schoolRepository.Get(enrollment.SchoolId.Value);
                            if (school?.HOSId != null)
                            {
                                var hosEmail = await _userRepository.GetEmail(school.HOSId.Value);
                                if (!string.IsNullOrWhiteSpace(hosEmail))
                                    ccEmails.Add(hosEmail);
                            }
                        }

                        // Add Registry emails from configuration
                        var registryEmailsConfig = _configuration.GetValue<string>("RegistryEmails");
                        if (!string.IsNullOrWhiteSpace(registryEmailsConfig))
                        {
                            var registryEmails = registryEmailsConfig.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                .Select(e => e.Trim())
                                .Where(e => !string.IsNullOrWhiteSpace(e));
                            ccEmails.AddRange(registryEmails);
                        }

                        // Send probation letter to student, CC to HOS, HOP, and Registry
                        var emailResult = await _emailSender.SendProbationLetterAsync(
                            student, 
                            enrollment, 
                            programme, 
                            currentSemester, 
                            resultSlip.GPA, 
                            resultSlip.CGPA ?? 0,
                            ccEmails);

                        if (emailResult.Success)
                        {
                            // Update the ProbationLetterSentDate
                            await _resultSlipDataRepository.UpdateProbationLetterSentDate(
                                resultSlip.StudentId, 
                                resultSlip.SemesterId, 
                                nowMYT);

                            log.LogInformation("Probation letter sent successfully to student {StudentName} ({StudentId})", 
                                student.FormalName, resultSlip.StudentId);
                            successCount++;
                        }
                        else
                        {
                            log.LogWarning("Failed to send probation letter to student {StudentId}: {Error}", 
                                resultSlip.StudentId, emailResult.ErrorMessage);
                            failCount++;
                        }
                    }
                    catch (Exception exStudent)
                    {
                        log.LogError(exStudent, "Error processing probation letter for student {StudentId}", resultSlip.StudentId);
                        failCount++;
                    }
                }

                log.LogInformation("Probation letter processing complete. Success: {Success}, Failed: {Failed}", successCount, failCount);
            }
            catch (Exception ex)
            {
                log.LogError(ex, "ProbationLetterEmailFunction failed: {Message}", ex.Message);
                throw;
            }
        }
    }
}
