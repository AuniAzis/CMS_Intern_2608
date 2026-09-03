using CMS_Business.Repository.IRepository;
using CMS_Models;
using CMSWeb_Server.Service.IService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.Extensions.Logging;
using Syncfusion.Pdf.Graphics;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Syncfusion.Pdf.Graphics;
using Syncfusion.Pdf;
using Syncfusion.Drawing;
using Syncfusion.Pdf.Grid;
using CMS_DataAccess;
using CMS_Business.Repository;
using DocumentFormat.OpenXml.Office2010.Excel;

namespace CMS_Functions.Functions
{
    public class StudentResultEmailFunctions
    {
        private readonly ISemesterRepository _semesterRepository;
        private readonly IFinalResultRepository _finalResultRepository;
        private readonly IExtendedEmailSender _emailSender;
        private readonly IPublicHolidayRepository _publicHolidayRepository;
        private readonly IStudentRepository _studentRepository;
        private readonly IEnrollmentRepository _enrollmentRepository;
        private readonly IProgrammeRepository _programmeRepository;
        private readonly IEnrollmentClassRepository _enrollmentClassRepository;
        private readonly IUserRepository _userRepository;

        public StudentResultEmailFunctions(
             ISemesterRepository semesterRepository,
             IFinalResultRepository finalResultRepository,
             IExtendedEmailSender emailSender,
             IPublicHolidayRepository publicHolidayRepository,
             IStudentRepository studentRepository,
             IEnrollmentRepository enrollmentRepository,
             IProgrammeRepository programmeRepository,
             IEnrollmentClassRepository enrollmentClassRepository,
             IUserRepository userRepository)
        {
            _semesterRepository = semesterRepository ?? throw new ArgumentNullException(nameof(semesterRepository));
            _finalResultRepository = finalResultRepository ?? throw new ArgumentNullException(nameof(finalResultRepository));
            _emailSender = emailSender ?? throw new ArgumentNullException(nameof(emailSender));
            _publicHolidayRepository = publicHolidayRepository ?? throw new ArgumentNullException(nameof(publicHolidayRepository));
            _studentRepository = studentRepository ?? throw new ArgumentNullException(nameof(studentRepository));
            _enrollmentRepository = enrollmentRepository ?? throw new ArgumentNullException(nameof(enrollmentRepository));
            _programmeRepository = programmeRepository ?? throw new ArgumentNullException(nameof(programmeRepository));
            _enrollmentClassRepository = enrollmentClassRepository ?? throw new ArgumentNullException(nameof(enrollmentClassRepository));
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
        }

        [FunctionName("GetEnrolledActiveStudent")]
        public async Task<IActionResult> GetOpenTicket(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = null)] HttpRequest req,
            ILogger log)
        {
            try
            {
                var currentSem = await _semesterRepository.GetCurrentSem();

                var studentLists = await _finalResultRepository.GetAllStudentList(currentSem.Id);

                return new OkObjectResult(studentLists);
            }
            catch (Exception ex)
            {
                log.LogError(ex, "An error occurred while getting open tickets.");
                return new StatusCodeResult(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// Runs twice daily at 9:00 AM and 3:00 PM, Monday through Friday.
        /// Determines reminder level: >1 day = Lv1 , >3 days = Lv2 , >4 days = Lv3
        /// Calls ExecuteAsync, for execution
        /// Calls tktRepo.GetAll_OpenTickets()
        /// Calls publicHolidayRepo, to calculate working days
        /// Calls userRepo to retrieve email
        /// Finally, Calls SendTicketReminderEmailAsync in EmailSender.cs
        /// Logs Trigger Execution Summary
        /// </summary>
        [FunctionName("StudentResultEmailFunctions")]
        //public async Task Run([TimerTrigger("0 0 14 * * *")] TimerInfo myTimer, ILogger log)
        //public async Task Run([TimerTrigger("0 50 0 * * *")] TimerInfo myTimer, ILogger log)

        //public async Task Run([TimerTrigger("0 * * * * *")] TimerInfo myTimer, ILogger log) // For test
        ////public async Task Run([TimerTrigger("0 0 9,15 * * 1-5")] TimerInfo myTimer, ILogger log)
        //{
        //    log.LogInformation($"Student result function executed at: {DateTime.Now}");

        //    try
        //    {
        //        await ExecuteAsync(log);
        //    }
        //    catch (Exception ex)
        //    {
        //        log.LogError(ex, "An error occurred while executing StudentResultEmailFunctions");
        //        throw;
        //    }
        //}

        // TicketReminderFunction.cs
        private async Task ExecuteAsync(ILogger log)
        {
            // Lists to store student email
            List<string> TicketReminderSent_Admin = new List<string>();
            List<string> StudentActiveList = new List<string>();
            IEnumerable<EnrollmentClassDTO> EnrollmentClassDataWithIndustrial = new List<EnrollmentClassDTO>();
            IEnumerable<FinalResultDTO> FinalResultSummarySemesterWithIndustrial = new List<FinalResultDTO>();
            IEnumerable<FinalResultDTO> FinalResultSummarySemesterRetake = new List<FinalResultDTO>();
            IEnumerable<FinalResultDTO> FinalResultSummarySemester = new List<FinalResultDTO>();

            // Stopwatch to measure execution time
            Stopwatch stopwatch = Stopwatch.StartNew();

            // Retrieve active semester, result date, lists student
            var currentSem = await _semesterRepository.GetCurrentSem();
            //if (currentSem.ResultDate == DateTime.UtcNow && currentSem.AutoSendResult == true)
                if (currentSem.ResultDate.Date == DateTime.UtcNow.Date && currentSem.AutoSendResult)

                {
                    //var studentLists = await _finalResultRepository.GetAllStudentListTESTdata();

                    var studentLists = await _finalResultRepository.GetAllStudentList(currentSem.Id);

                double GPA;
                double CGPA;
                double finalGPA;
                //double finalGPA3;
                decimal finalGPA3;
                double finalCGPA;
                int totalCH;
                int totalAllCH;
                string status;
                string overallstatus;
                int semCount = 0;
                bool ShowStatus;

                foreach (var student in studentLists)
                {
                    try
                    {
                        var currentDate = DateTime.UtcNow.AddHours(8);
                        var studentDetail = await _studentRepository.Get(student.StudentId);
                        var Enrollment = await _enrollmentRepository.GetLatestEnrollmentByStudentID(student.StudentId);
                        var Semester = await _semesterRepository.Get(Enrollment.SemesterId.Value);
                        var Programme = await _programmeRepository.Get(Enrollment.ProgrammeId.Value);
                        var EnrollmentClassData = await _enrollmentClassRepository.GetStudentResultBySemv3(student.StudentId, currentSem.Id);
                        var SemesterSeq = await _semesterRepository.GetSemesterWithSeqLatest(student.StudentId, Enrollment.Id);

                        foreach (var sem in SemesterSeq)
                        {
                            if (sem.Id == currentSem.Id)
                            {
                                semCount = sem.SequenceNumber;
                            }
                        }

                        if (EnrollmentClassData.Any(e => e.CourseName == "Industrial Training"))
                        {
                            EnrollmentClassDataWithIndustrial = await _enrollmentClassRepository.GetStudentResultBySemv3(Enrollment.StudentId, currentSem.Id - 1);

                            GPA = Math.Round(EnrollmentClassDataWithIndustrial.Sum(x => x.GPxCH), 2);
                            totalCH = EnrollmentClassDataWithIndustrial.Sum(x => x.CreditHour);

                            FinalResultSummarySemesterWithIndustrial = await _finalResultRepository.GetStudentResultByCumulativeSemesterFinalResultv2(Enrollment.StudentId, Enrollment.Id, currentSem.Id - 1);

                            if (FinalResultSummarySemesterWithIndustrial.GroupBy(x => x.CourseId).Any(g => g.Count() > 1 && g.All(x => x.IsRetake == true)))
                            {
                                CGPA = FinalResultSummarySemesterWithIndustrial.Sum(x => x.GPxCH);
                                totalAllCH = FinalResultSummarySemesterWithIndustrial.Sum(x => x.CreditHour);
                            }
                            else if (FinalResultSummarySemesterWithIndustrial.GroupBy(x => x.CourseId).Any(g => g.Count() > 1))
                            {
                                // FinalResultSummarySemesterRetake = FinalResultSummarySemester.Where(x => !x.IsRetake).ToList();

                                FinalResultSummarySemesterRetake = FinalResultSummarySemesterWithIndustrial.GroupBy(x => x.CourseId).SelectMany(g => g.Count() > 1
                                ? g.Where(x => !x.IsRetake) // For duplicates, include only non-retake entries
                                : g) // For non-duplicates, include all entries
                            .ToList();

                                CGPA = FinalResultSummarySemesterRetake.Sum(x => x.GPxCH);
                                totalAllCH = FinalResultSummarySemesterRetake.Sum(x => x.CreditHour);
                            }
                            else
                            {
                                CGPA = FinalResultSummarySemesterWithIndustrial.Sum(x => x.GPxCH);
                                totalAllCH = FinalResultSummarySemesterWithIndustrial.Sum(x => x.CreditHour);
                            }

                            double gpaDouble = GPA / totalCH;
                            decimal gpaDecimal = Math.Round((decimal)gpaDouble, 2, MidpointRounding.AwayFromZero);
                            // finalGPA = Math.Round((decimal)gpaDouble, 2, MidpointRounding.AwayFromZero);
                            finalGPA = ((double)gpaDecimal);
                            finalGPA = EnrollmentClassData.Sum(x => x.GradePointObtain);


                            // finalGPA = Math.Round(GPA / totalCH, 2, MidpointRounding.AwayFromZero);
                            // finalGPA3 = Math.Round(GPA / totalCH, 2);

                            finalCGPA = Math.Round(CGPA / totalAllCH, 2, MidpointRounding.AwayFromZero);
                        }
                        else
                        {
                            GPA = Math.Round(EnrollmentClassData.Sum(x => x.GPxCH), 2);
                            totalCH = EnrollmentClassData.Sum(x => x.CreditHour);

                            FinalResultSummarySemester = await _finalResultRepository.GetStudentResultByCumulativeSemesterFinalResultv2(Enrollment.StudentId, Enrollment.Id, currentSem.Id);

                            if (FinalResultSummarySemester
                .GroupBy(x => x.CourseId)
                .Any(g => g.Count() > 1 && g.All(x => x.IsRetake == true))) //retake 1 time but still fail
                            {
                                FinalResultSummarySemester = FinalResultSummarySemester
                                .GroupBy(x => x.CourseId)
                                .SelectMany(g =>
                                    g.Count() > 1 && g.All(x => x.IsRetake)
                                        ? (IEnumerable<FinalResultDTO>)new[] { g.OrderByDescending(x => x.ClassId).First() }
                                        : g
                                ).ToList();

                                CGPA = FinalResultSummarySemester.Sum(x => x.GPxCH);
                                totalAllCH = FinalResultSummarySemester.Sum(x => x.CreditHour);
                            }

                            else if (FinalResultSummarySemester.GroupBy(x => x.CourseId).Any(g => g.Count() > 1 && g.All(x => x.IsRetake == true))) //kiv
                            {
                                CGPA = FinalResultSummarySemester.Sum(x => x.GPxCH);
                                totalAllCH = FinalResultSummarySemester.Sum(x => x.CreditHour);
                            }

                            else if (FinalResultSummarySemester.GroupBy(x => x.CourseId).Any(g => g.Count() > 1 && g.Any(x => x.IsResit == true) && g.All(x => x.IsRetake == false))) //resit 1 time,  1 fail 1 pass, no retake same subject
                            {

                                FinalResultSummarySemesterRetake = FinalResultSummarySemester.GroupBy(x => x.CourseId).SelectMany(g => g.Count() > 1
                                ? g.Where(x => !x.IsResit) // For duplicates, include only non-retake entries
                                : g) // For non-duplicates, include all entries
                            .ToList();

                                CGPA = FinalResultSummarySemesterRetake.Sum(x => x.GPxCH);
                                totalAllCH = FinalResultSummarySemesterRetake.Sum(x => x.CreditHour);
                            }

                            else if (FinalResultSummarySemester.GroupBy(x => x.CourseId).Any(g => g.Count() > 1)) //retake 1 time 1 fail 1 pass
                            {
                                // FinalResultSummarySemesterRetake = FinalResultSummarySemester.Where(x => !x.IsRetake).ToList();

                                FinalResultSummarySemesterRetake = FinalResultSummarySemester.GroupBy(x => x.CourseId).SelectMany(g => g.Count() > 1
                                ? g.Where(x => !x.IsRetake) // For duplicates, include only non-retake entries
                                : g) // For non-duplicates, include all entries
                            .ToList();

                                CGPA = FinalResultSummarySemesterRetake.Sum(x => x.GPxCH);
                                totalAllCH = FinalResultSummarySemesterRetake.Sum(x => x.CreditHour);
                            }

                            else if (FinalResultSummarySemester.GroupBy(x => x.CourseId).Any(g => g.Count() > 1 && g.Any(x => x.IsResit == true) || g.Count() > 1 && g.Any(x => x.IsRetake == true))) //resit 1 time, retake 1 time  1 fail 1 pass, no retake same subject
                            {
                                FinalResultSummarySemester = FinalResultSummarySemester
                                .GroupBy(x => x.CourseId)
                                .SelectMany(g =>
                                    g.Count() > 1 && g.All(x => !x.IsRetake) || g.All(x => !x.IsResit)
                                        ? (IEnumerable<FinalResultDTO>)new[] { g.OrderByDescending(x => x.ClassId).First() }
                                        : g
                                ).ToList();

                                CGPA = FinalResultSummarySemester.Sum(x => x.GPxCH);
                                totalAllCH = FinalResultSummarySemester.Sum(x => x.CreditHour);
                            }
                            else
                            {
                                CGPA = FinalResultSummarySemester.Sum(x => x.GPxCH);
                                totalAllCH = FinalResultSummarySemester.Sum(x => x.CreditHour);
                            }

                            double gpaDouble = GPA / totalCH;
                            decimal gpaDecimal = Math.Round((decimal)gpaDouble, 2, MidpointRounding.AwayFromZero);
                            // finalGPA = Math.Round((decimal)gpaDouble, 2, MidpointRounding.AwayFromZero);
                            finalGPA = ((double)gpaDecimal);

                            Console.WriteLine(gpaDecimal); // Output: 2.73
                                                           // finalGPA = Math.Round(GPA / totalCH, 2, MidpointRounding.AwayFromZero);
                            finalGPA3 = Math.Round((decimal)GPA / totalCH, 2);
                            finalCGPA = Math.Round(CGPA / totalAllCH, 2, MidpointRounding.AwayFromZero);
                        }
                        Console.Write(GPA + "  " + finalGPA);
                        //Console.Write(GPA + "  " + finalGPA3);
                        // Console.Write(CGPA + "  " + finalCGPA);
                        if (finalGPA >= 2.00)
                        {
                            status = "Pass";
                        }
                        else if (finalGPA <= 1.49)
                        {
                            status = "Fail";
                        }
                        else
                        {
                            status = "Warning";
                        }

                        if (finalCGPA >= 2.00)
                        {
                            overallstatus = "Pass";
                        }
                        else if (finalCGPA <= 1.49)
                        {
                            overallstatus = "Fail";
                        }
                        else
                        {
                            overallstatus = "Warning";
                        }
                        ShowStatus = true;

                        var studentEmail = studentDetail.VitroxEmail;
                        log.LogInformation($"Student email #{studentEmail} ");

                        //await _emailSender.SendStudentResultAsync(student);
                        //var pdfBytes = GeneratePdfBytes(studentDetail, Enrollment, Semester, Programme, EnrollmentClassData, semCount, currentSem, finalGPA, finalCGPA, status, overallstatus, totalCH);
                        //await _emailSender.SendPdfEmailAsync(studentDetail, pdfBytes, currentSem);
                        //log.LogInformation($"Student email 2 #{studentDetail.VitroxEmail} ");
                    }
                    catch
                    {
                    }
                }



                // Stop stopwatch, Calc execution time
                stopwatch.Stop();
                var elapsedTime = stopwatch.Elapsed;

                log.LogInformation($"Total execution time: {elapsedTime.TotalSeconds} seconds. Result successfully sent.");
            }
            else
            {
                // Stop stopwatch, Calc execution time
                stopwatch.Stop();
                var elapsedTime = stopwatch.Elapsed;

                log.LogInformation($"Total execution time: {elapsedTime.TotalSeconds} seconds. Not result date yet.");

            }
        }

        private byte[] GeneratePdfBytes(StudentDTO student, EnrollmentDTO Enrollment, SemesterDTO Semester, ProgrammeDTO Programme, IEnumerable<EnrollmentClassDTO> EnrollmentClassData, int semCount, SemesterDTO currentSem, double finalGPA, double finalCGPA, string status, string overallstatus, int totalCH)
        {
            // Create a new PDF document
            PdfDocument document = new PdfDocument();
            PdfPage page = document.Pages.Add();
            PdfGraphics graphics = page.Graphics;

            RectangleF bounds = new RectangleF(0, 0, document.Pages[0].GetClientSize().Width, 700);
            Syncfusion.Pdf.PdfPageTemplateElement header = new Syncfusion.Pdf.PdfPageTemplateElement(bounds);
            document.Template.Top = header;

            string logofilename = "D:\\repos\\CMS-0-1\\CMSWeb_Server\\wwwroot\\images\\NEW_logo.png";

            FileStream logoStream = new(logofilename, FileMode.Open, FileAccess.Read);
            PdfImage image = new PdfBitmap(logoStream);

            header.Graphics.DrawImage(image, new PointF(210, 0), new SizeF(100, 80));


            PdfStandardFont companyaNameFont = new(PdfFontFamily.Helvetica, 18, PdfFontStyle.Bold);
            PdfStringFormat stringFormat = new();

            stringFormat.Alignment = PdfTextAlignment.Center;


            // Create a font
            PdfFont font = new PdfStandardFont(PdfFontFamily.Helvetica, 18, PdfFontStyle.Bold);
            PdfStringFormat format = new PdfStringFormat();
            format.Alignment = PdfTextAlignment.Center;

            // Title
            //graphics.DrawString("STATEMENT OF RESULTS", new PdfStandardFont(PdfFontFamily.Helvetica, 16, PdfFontStyle.Bold), PdfBrushes.Black, new PointF(0, 90), stringFormat);

            string addressText = "STATEMENT OF RESULTS";
            header.Graphics.DrawString(addressText, companyaNameFont, PdfBrushes.Black, new RectangleF(0, 90, page.GetClientSize().Width, page.GetClientSize().Height), stringFormat);

            //// Student details
            float y = 120;

            PdfGrid grid = new PdfGrid();
            grid.Columns.Add(4);
            grid.Columns[0].Width = 85;
            grid.Columns[1].Width = 210;
            grid.Columns[2].Width = 120;

            PdfGridRowStyle pdfGridRowStyle = new PdfGridRowStyle();
            pdfGridRowStyle.Font = new PdfStandardFont(PdfFontFamily.Helvetica, 10);
            pdfGridRowStyle.TextBrush = PdfBrushes.Black;

            #region Student Result

            PdfGridRow row1 = grid.Rows.Add();
            row1.Cells[0].Value = " STUDENT NAME";
            row1.Cells[1].Value = ": " + student.FormalName + " (NRIC:" + student.NRIC + ")";
            row1.Cells[2].Value = " SEMESTER";
            row1.Cells[3].Value = ": " + currentSem.Name + " SEMESTER " + semCount;
            row1.Cells[0].Style.Borders.Right = new PdfPen(PdfBrushes.Transparent, 1f);
            row1.Cells[1].Style.Borders.Left = new PdfPen(PdfBrushes.Transparent, 1f);
            row1.Cells[2].Style.Borders.Right = new PdfPen(PdfBrushes.Transparent, 1f);
            row1.Cells[3].Style.Borders.Left = new PdfPen(PdfBrushes.Transparent, 1f);

            PdfGridRow row2 = grid.Rows.Add();
            row2.Cells[0].Value = " STUDENT NO";
            row2.Cells[1].Value = ": " + Enrollment.StudentNumber;
            row2.Cells[2].Value = " YEAR OF ADMISSION";
            row2.Cells[3].Value = ": " + Semester.Name;
            row2.Cells[0].Style.Borders.Right = new PdfPen(PdfBrushes.Transparent, 1f);
            row2.Cells[1].Style.Borders.Left = new PdfPen(PdfBrushes.Transparent, 1f);
            row2.Cells[2].Style.Borders.Right = new PdfPen(PdfBrushes.Transparent, 1f);
            row2.Cells[3].Style.Borders.Left = new PdfPen(PdfBrushes.Transparent, 1f);

            PdfGridRow row3 = grid.Rows.Add();
            row3.Cells[0].Value = " PROGRAMME";
            row3.Cells[1].Value = ": " + Programme.Name;
            row3.Cells[2].Value = " TOTAL NO OF COURSE";
            row3.Cells[3].Value = ": " + EnrollmentClassData.Count();
            row3.Cells[0].Style.Borders.Right = new PdfPen(PdfBrushes.Transparent, 1f);
            row3.Cells[1].Style.Borders.Left = new PdfPen(PdfBrushes.Transparent, 1f);
            row3.Cells[2].Style.Borders.Right = new PdfPen(PdfBrushes.Transparent, 1f);
            row3.Cells[3].Style.Borders.Left = new PdfPen(PdfBrushes.Transparent, 1f);

            grid.Rows[0].Style = pdfGridRowStyle;
            grid.Rows[1].Style = pdfGridRowStyle;
            grid.Rows[2].Style = pdfGridRowStyle;

            // Draw the grid
            grid.Draw(page, new PointF(0, y));

            #endregion Student Result

            #region Course details
            //Create a new PdfGrid.
            PdfGrid pdfGrid1 = new PdfGrid();

            pdfGrid1.Columns.Add(5);
            pdfGrid1.Columns[0].Width = 80;
            pdfGrid1.Columns[2].Width = 60;
            pdfGrid1.Columns[3].Width = 60;
            pdfGrid1.Columns[4].Width = 80;

            //Create an instance of PdfGridRowStyle.
            PdfGridRowStyle pdfGridRowStyle1 = new PdfGridRowStyle();
            pdfGridRowStyle1.Font = new PdfStandardFont(PdfFontFamily.Helvetica, 10);
            pdfGridRowStyle1.TextBrush = PdfBrushes.Black;

            // Create an instance of PdfGridCellStyle for center alignment.
            PdfGridCellStyle headerCellStyle = new PdfGridCellStyle();
            headerCellStyle.Font = new PdfStandardFont(PdfFontFamily.Helvetica, 10);
            headerCellStyle.StringFormat = new PdfStringFormat() { Alignment = PdfTextAlignment.Center };

            //Add Header
            pdfGrid1.Headers.Add(1);
            PdfGridRow pdfGridHeader = pdfGrid1.Headers[0];
            pdfGridHeader.Cells[0].Value = "CODE";
            pdfGridHeader.Cells[1].Value = "COURSE NAME";
            pdfGridHeader.Cells[2].Value = "GRADE";
            pdfGridHeader.Cells[3].Value = "CREDIT HOURS";
            pdfGridHeader.Cells[4].Value = "REMARKS";

            // Set style for the header row.
            foreach (PdfGridCell cell in pdfGridHeader.Cells)
            {
                cell.Style = headerCellStyle;
            }

            if (EnrollmentClassData.Count() > 0)
            {
                foreach (var item in EnrollmentClassData)
                {
                    PdfGridRow pdfGrid1Row1 = pdfGrid1.Rows.Add();
                    pdfGrid1Row1.Cells[0].Value = " " + item.Code;
                    pdfGrid1Row1.Cells[1].Value = " " + item.CourseName;
                    pdfGrid1Row1.Cells[2].Value = " " + item.GradeObtain;
                    pdfGrid1Row1.Cells[3].Value = " " + item.CreditHour;
                    pdfGrid1Row1.Cells[4].Value = " " + item.Remarks;

                    // Set specific cell alignment.
                    pdfGrid1Row1.Cells[0].Style = new PdfGridCellStyle()
                    {
                        StringFormat = new PdfStringFormat() { Alignment = PdfTextAlignment.Center },
                        Font = new PdfStandardFont(PdfFontFamily.Helvetica, 10),
                        Borders =
                        {
                            Top = new PdfPen(PdfBrushes.Transparent, 1f),
                            Bottom = new PdfPen(PdfBrushes.Transparent, 1f),
                            Right = new PdfPen(PdfBrushes.Transparent, 1f)
                        }
                    };

                    pdfGrid1Row1.Cells[1].Style = new PdfGridCellStyle()
                    {
                        StringFormat = new PdfStringFormat() { Alignment = PdfTextAlignment.Left },
                        Font = new PdfStandardFont(PdfFontFamily.Helvetica, 10),
                        Borders =
                        {
                            All = new PdfPen(PdfBrushes.Transparent, 1f)
                        }
                    };
                    pdfGrid1Row1.Cells[2].Style = new PdfGridCellStyle()
                    {
                        StringFormat = new PdfStringFormat() { Alignment = PdfTextAlignment.Center },
                        Font = new PdfStandardFont(PdfFontFamily.Helvetica, 10),
                        Borders =
                        {
                            All = new PdfPen(PdfBrushes.Transparent, 1f)
                        }
                    };
                    pdfGrid1Row1.Cells[3].Style = new PdfGridCellStyle()
                    {
                        StringFormat = new PdfStringFormat() { Alignment = PdfTextAlignment.Center },
                        Font = new PdfStandardFont(PdfFontFamily.Helvetica, 10),
                        Borders =
                        {
                            All = new PdfPen(PdfBrushes.Transparent, 1f)
                        }
                    };

                    pdfGrid1Row1.Cells[4].Style = new PdfGridCellStyle()
                    {
                        StringFormat = new PdfStringFormat() { Alignment = PdfTextAlignment.Left },
                        Font = new PdfStandardFont(PdfFontFamily.Helvetica, 10),
                        Borders =
                        {
                            Top = new PdfPen(PdfBrushes.Transparent, 1f),
                            Bottom = new PdfPen(PdfBrushes.Transparent, 1f),
                            Left = new PdfPen(PdfBrushes.Transparent, 1f)
                        }
                    };
                }
            }

            PdfGridRow lastRow = pdfGrid1.Rows.Add();
            lastRow.Cells[1].Value = " TOTAL";
            lastRow.Cells[3].Value = " " + totalCH;

            lastRow.Cells[0].Style = new PdfGridCellStyle()
            {
                Borders =
                        {
                            Right = new PdfPen(PdfBrushes.Transparent, 1f)
                        }
            };

            lastRow.Cells[1].Style = new PdfGridCellStyle()
            {
                StringFormat = new PdfStringFormat() { Alignment = PdfTextAlignment.Left },
                Font = new PdfStandardFont(PdfFontFamily.Helvetica, 10, PdfFontStyle.Bold),
                Borders =
                        {
                            Right = new PdfPen(PdfBrushes.Transparent, 1f),
                            Left = new PdfPen(PdfBrushes.Transparent, 1f)
                        }
            };

            lastRow.Cells[2].Style = new PdfGridCellStyle()
            {
                Borders =
                        {
                            Right = new PdfPen(PdfBrushes.Transparent, 1f),
                            Left = new PdfPen(PdfBrushes.Transparent, 1f)
                        }
            };

            lastRow.Cells[3].Style = new PdfGridCellStyle()
            {
                StringFormat = new PdfStringFormat() { Alignment = PdfTextAlignment.Center },
                Font = new PdfStandardFont(PdfFontFamily.Helvetica, 10),
                Borders =
                        {
                            Right = new PdfPen(PdfBrushes.Transparent, 1f),
                            Left = new PdfPen(PdfBrushes.Transparent, 1f)
                        }
            };


            lastRow.Cells[4].Style = new PdfGridCellStyle()
            {
                Borders =
                        {
                            Left = new PdfPen(PdfBrushes.Transparent, 1f)
                        }
            };

            // Calculate the total height of the rows in the grid
            float totalRowHeight = 0f;
            foreach (PdfGridRow row in grid.Rows)
            {
                totalRowHeight += row.Height;
            }

            // If there are any additional spacings or margins, add them here
            float additionalSpace = 20f; // Adjust this value as needed

            // Calculate the approximate height of the grid
            float gridHeight = totalRowHeight + additionalSpace;

            // Set position and size for drawing the PdfGrid inside the header template
            RectangleF gridPosition1 = new RectangleF(0, y + gridHeight, header.Width, 200); // Adjust coordinates as needed

            // Draw the PdfGrid inside the header template
            pdfGrid1.Draw(header.Graphics, gridPosition1);

            #endregion Course details

            #region gpa details

            //Create a new PdfGrid.
            PdfGrid pdfGrid2 = new PdfGrid();

            //Add columns.
            pdfGrid2.Columns.Add(4);

            //Create an instance of PdfGridRowStyle.
            PdfGridRowStyle pdfGridRowStyle2 = new PdfGridRowStyle();
            pdfGridRowStyle1.Font = new PdfStandardFont(PdfFontFamily.Helvetica, 10);
            pdfGridRowStyle1.TextBrush = PdfBrushes.Black;


            //Add rows.
            PdfGridRow pdfGrid2Row1 = pdfGrid2.Rows.Add();
            if (EnrollmentClassData.Any(e => e.CourseName != "Industrial Training"))
            {
                pdfGrid2Row1.Cells[0].Value = " GPA";
                pdfGrid2Row1.Cells[1].Value = " " + finalGPA.ToString("N2");
                if (semCount != 1)
                {
                    pdfGrid2Row1.Cells[2].Value = " CGPA";
                    pdfGrid2Row1.Cells[3].Value = " " + finalCGPA.ToString("N2");
                }

            }
            pdfGrid2Row1.Cells[0].Style.Font = new PdfStandardFont(PdfFontFamily.Helvetica, 10, PdfFontStyle.Bold);
            pdfGrid2Row1.Cells[1].Style.Font = new PdfStandardFont(PdfFontFamily.Helvetica, 10);
            pdfGrid2Row1.Cells[2].Style.Font = new PdfStandardFont(PdfFontFamily.Helvetica, 10, PdfFontStyle.Bold);
            pdfGrid2Row1.Cells[3].Style.Font = new PdfStandardFont(PdfFontFamily.Helvetica, 10);
            pdfGrid2Row1.Cells[0].Style.Borders.Right = new PdfPen(PdfBrushes.Transparent, 1f);
            pdfGrid2Row1.Cells[0].Style.Borders.Bottom = new PdfPen(PdfBrushes.Transparent, 1f);
            pdfGrid2Row1.Cells[1].Style.Borders.Left = new PdfPen(PdfBrushes.Transparent, 1f);
            pdfGrid2Row1.Cells[1].Style.Borders.Bottom = new PdfPen(PdfBrushes.Transparent, 1f);
            pdfGrid2Row1.Cells[2].Style.Borders.Right = new PdfPen(PdfBrushes.Transparent, 1f);
            pdfGrid2Row1.Cells[2].Style.Borders.Bottom = new PdfPen(PdfBrushes.Transparent, 1f);
            pdfGrid2Row1.Cells[3].Style.Borders.Left = new PdfPen(PdfBrushes.Transparent, 1f);
            pdfGrid2Row1.Cells[3].Style.Borders.Bottom = new PdfPen(PdfBrushes.Transparent, 1f);

            PdfGridRow pdfGrid2Row2 = pdfGrid2.Rows.Add();
            pdfGrid2Row2.Cells[0].Value = " STATUS";
            pdfGrid2Row2.Cells[1].Value = " " + status;
            if (semCount != 1)
            {
                pdfGrid2Row2.Cells[2].Value = " OVERALL STATUS";
                pdfGrid2Row2.Cells[3].Value = " " + overallstatus;
            }

            pdfGrid2Row2.Cells[0].Style.Font = new PdfStandardFont(PdfFontFamily.Helvetica, 10, PdfFontStyle.Bold);
            pdfGrid2Row2.Cells[1].Style.Font = new PdfStandardFont(PdfFontFamily.Helvetica, 10);
            pdfGrid2Row2.Cells[2].Style.Font = new PdfStandardFont(PdfFontFamily.Helvetica, 10, PdfFontStyle.Bold);
            pdfGrid2Row2.Cells[3].Style.Font = new PdfStandardFont(PdfFontFamily.Helvetica, 10);
            pdfGrid2Row2.Cells[0].Style.Borders.Right = new PdfPen(PdfBrushes.Transparent, 1f);
            pdfGrid2Row2.Cells[0].Style.Borders.Top = new PdfPen(PdfBrushes.Transparent, 1f);
            pdfGrid2Row2.Cells[1].Style.Borders.Top = new PdfPen(PdfBrushes.Transparent, 1f);
            pdfGrid2Row2.Cells[1].Style.Borders.Right = new PdfPen(PdfBrushes.Transparent, 1f);
            pdfGrid2Row2.Cells[1].Style.Borders.Left = new PdfPen(PdfBrushes.Transparent, 1f);
            pdfGrid2Row2.Cells[2].Style.Borders.Right = new PdfPen(PdfBrushes.Transparent, 1f);
            pdfGrid2Row2.Cells[2].Style.Borders.Top = new PdfPen(PdfBrushes.Transparent, 1f);
            pdfGrid2Row2.Cells[3].Style.Borders.Left = new PdfPen(PdfBrushes.Transparent, 1f);
            pdfGrid2Row2.Cells[3].Style.Borders.Top = new PdfPen(PdfBrushes.Transparent, 1f);

            // Calculate the total height of the rows in the grid
            float totalRowHeight1 = 0f;
            foreach (PdfGridRow row in pdfGrid1.Rows)
            {
                totalRowHeight1 += row.Height;
            }

            // If there are any additional spacings or margins, add them here
            float additionalSpace1 = 40f; // Adjust this value as needed

            // Calculate the approximate height of the grid
            float gridHeight1 = totalRowHeight1 + additionalSpace1;

            // Set position and size for drawing the PdfGrid inside the header template
            RectangleF gridPosition2 = new RectangleF(0, gridPosition1.Y + gridHeight1, header.Width, 200); // Adjust coordinates as needed

            // Draw the PdfGrid inside the header template
            pdfGrid2.Draw(header.Graphics, gridPosition2);

            #endregion gpa details

            #region Mark details

            //font format
            PdfStandardFont comFont = new(PdfFontFamily.Helvetica, 10);

            //Header
            string comText = "THIS IS COMPUTER GENERATED NO SIGNATURE REQUIRED";
            header.Graphics.DrawString(comText, comFont, PdfBrushes.Black, new RectangleF(0, 490, page.GetClientSize().Width, page.GetClientSize().Height));

            PdfStandardFont noteFont = new(PdfFontFamily.Helvetica, 8, PdfFontStyle.Bold);

            //Header
            string noteText = "Explanatory Notes on Grading Scheme";
            header.Graphics.DrawString(noteText, noteFont, PdfBrushes.Black, new RectangleF(0, 510, page.GetClientSize().Width, page.GetClientSize().Height));

            //Create a new PdfGrid.
            PdfGrid pdfGridNote = new PdfGrid();

            //Add two columns.
            pdfGridNote.Columns.Add(7);

            //Create an instance of PdfGridRowStyle.
            PdfGridRowStyle pdfGridNoteRowStyle = new PdfGridRowStyle();
            pdfGridNoteRowStyle.Font = new PdfStandardFont(PdfFontFamily.Helvetica, 8, PdfFontStyle.Bold);
            pdfGridNoteRowStyle.TextBrush = PdfBrushes.Black;

            //Add rows.
            PdfGridRow pdfGridNoteRow = pdfGridNote.Rows.Add();
            pdfGridNoteRow.Cells[0].Value = "Marks";
            pdfGridNoteRow.Cells[1].Value = "Grade";
            pdfGridNoteRow.Cells[2].Value = "Grade Point";
            pdfGridNoteRow.Cells[4].Value = "Marks";
            pdfGridNoteRow.Cells[5].Value = "Grade";
            pdfGridNoteRow.Cells[6].Value = "Grade Point";

            PdfGridRow pdfGridNoteRow1 = pdfGridNote.Rows.Add();
            pdfGridNoteRow1.Cells[0].Value = "80 - 100";
            pdfGridNoteRow1.Cells[1].Value = "A";
            pdfGridNoteRow1.Cells[2].Value = "4.00";
            pdfGridNoteRow1.Cells[4].Value = "40 - 44";
            pdfGridNoteRow1.Cells[5].Value = "D+";
            pdfGridNoteRow1.Cells[6].Value = "1.33";

            PdfGridRow pdfGridNoteRow2 = pdfGridNote.Rows.Add();
            pdfGridNoteRow2.Cells[0].Value = "75 - 79";
            pdfGridNoteRow2.Cells[1].Value = "A-";
            pdfGridNoteRow2.Cells[2].Value = "3.67";
            pdfGridNoteRow2.Cells[4].Value = "35 - 39";
            pdfGridNoteRow2.Cells[5].Value = "D";
            pdfGridNoteRow2.Cells[6].Value = "1.00";

            PdfGridRow pdfGridNoteRow3 = pdfGridNote.Rows.Add();
            pdfGridNoteRow3.Cells[0].Value = "70 - 74";
            pdfGridNoteRow3.Cells[1].Value = "B+";
            pdfGridNoteRow3.Cells[2].Value = "3.33";
            pdfGridNoteRow3.Cells[4].Value = "0 - 34";
            pdfGridNoteRow3.Cells[5].Value = "E";
            pdfGridNoteRow3.Cells[6].Value = "0.00";

            PdfGridRow pdfGridNoteRow4 = pdfGridNote.Rows.Add();
            pdfGridNoteRow4.Cells[0].Value = "65 - 69";
            pdfGridNoteRow4.Cells[1].Value = "B";
            pdfGridNoteRow4.Cells[2].Value = "3.00";
            pdfGridNoteRow4.Cells[4].Value = "Resit & Pass";
            pdfGridNoteRow4.Cells[5].Value = "*C";
            pdfGridNoteRow4.Cells[6].Value = "2.00";

            PdfGridRow pdfGridNoteRow5 = pdfGridNote.Rows.Add();
            pdfGridNoteRow5.Cells[0].Value = "60 - 64";
            pdfGridNoteRow5.Cells[1].Value = "B-";
            pdfGridNoteRow5.Cells[2].Value = "2.67";
            pdfGridNoteRow5.Cells[4].Value = "Exemption";
            pdfGridNoteRow5.Cells[5].Value = "EX";
            pdfGridNoteRow5.Cells[6].Value = "-";

            PdfGridRow pdfGridNoteRow6 = pdfGridNote.Rows.Add();
            pdfGridNoteRow6.Cells[0].Value = "55 - 59";
            pdfGridNoteRow6.Cells[1].Value = "C+";
            pdfGridNoteRow6.Cells[2].Value = "2.33";
            pdfGridNoteRow6.Cells[4].Value = "Barred";
            pdfGridNoteRow6.Cells[5].Value = "BR";
            pdfGridNoteRow6.Cells[6].Value = "-";

            PdfGridRow pdfGridNoteRow7 = pdfGridNote.Rows.Add();
            pdfGridNoteRow7.Cells[0].Value = "50 - 54";
            pdfGridNoteRow7.Cells[1].Value = "C";
            pdfGridNoteRow7.Cells[2].Value = "2.00";
            pdfGridNoteRow7.Cells[4].Value = "Pass";
            pdfGridNoteRow7.Cells[5].Value = "P";
            pdfGridNoteRow7.Cells[6].Value = "-";

            PdfGridRow pdfGridNoteRow8 = pdfGridNote.Rows.Add();
            pdfGridNoteRow8.Cells[0].Value = "45 - 49";
            pdfGridNoteRow8.Cells[1].Value = "C-";
            pdfGridNoteRow8.Cells[2].Value = "1.67";
            pdfGridNoteRow8.Cells[4].Value = "Fail";
            pdfGridNoteRow8.Cells[5].Value = "F";
            pdfGridNoteRow8.Cells[6].Value = "-";

            // Iterate through each row
            foreach (PdfGridRow row in pdfGridNote.Rows)
            {
                // Iterate through each cell in the row
                foreach (PdfGridCell cell in row.Cells)
                {
                    // Set cell border to transparent
                    cell.Style.Borders.All = new PdfPen(PdfBrushes.Transparent, 1f);
                }

                // Center align text in the cell at index 1
                row.Cells[1].StringFormat = new PdfStringFormat() { Alignment = PdfTextAlignment.Center };
                row.Cells[2].StringFormat = new PdfStringFormat() { Alignment = PdfTextAlignment.Center };
                row.Cells[5].StringFormat = new PdfStringFormat() { Alignment = PdfTextAlignment.Center };
                row.Cells[6].StringFormat = new PdfStringFormat() { Alignment = PdfTextAlignment.Center };
            }

            // Iterate through each row
            foreach (PdfGridRow row in pdfGridNote.Rows)
            {
                // Iterate through each cell in the row
                foreach (PdfGridCell cell in row.Cells)
                {
                    // Set cell border to transparent
                    cell.Style.Borders.All = new PdfPen(PdfBrushes.Transparent, 1f);
                }
            }

            // // Set position and size for drawing the PdfGrid inside the header template
            RectangleF gridNotePosition = new RectangleF(0, 525, header.Width, 200); // Adjust coordinates as needed

            //Set style for the PdfGridRow.
            pdfGridNote.Rows[0].Style = pdfGridNoteRowStyle;

            // // Draw the PdfGrid inside the header template
            pdfGridNote.Draw(header.Graphics, gridNotePosition);

            #endregion Mark details

            // Save to stream and return bytes
            using (MemoryStream stream = new MemoryStream())
            {
                document.Save(stream);
                return stream.ToArray();
            }
        }
    }
}
