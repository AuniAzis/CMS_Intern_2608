using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_Models;
using Google;
using Syncfusion.Drawing;
using Syncfusion.Pdf;
using Syncfusion.Pdf.Graphics;
using Syncfusion.Pdf.Interactive;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace CMS_Business.Services
{
    public interface ISKMWarningLetterPdfService
    {
        Task<string> ResolveTemplateUrlAsync(string letterType);
        Dictionary<string, string> BuildPlaceholders(SKMAbsenceSummaryDTO summary, string letterType, DateTime issueDate, string? instructorName, string? meetingRemarks, DateTime? meetingDate, string? meetingVenue);
        Task<byte[]> BuildLetterPdfAsync(string letterType, Dictionary<string, string> placeholders);
    }

    /// <summary>Which built-in attendance letter BuildDefaultLetterPdf draws. Each module follows its own template.</summary>
    public enum AttendanceLetterStyle
    {
        SKM,   // "SKM Reminder Letter" (R1) and "SKM Warning Letter" (W1 / W2 / FW)
        DKM,   // "DKM Warning Letter" (W1 / W2 / FW)
    }

    // SKM attendance reminder / warning letters (R1, W1, W2, FW). Follows AttendanceLetterPdfService: when a
    // Google Doc template is registered in Admin > Document Templates under the letter's key
    // (SKMConstants.WarningLetterTemplateKey), its {{Placeholders}} are filled and Google exports the PDF.
    // Until then, a built-in letter that follows the TVET letter templates is drawn with Syncfusion PDF,
    // the same way EmailSender draws the probation letter.
    public class SKMWarningLetterPdfService : ISKMWarningLetterPdfService
    {
        // Letterheads, logo and signatory of the TVET letter templates. Change them here if they change.
        public const string LetterLogoFileName = "vitrox_tvet_logo.png";

        // SKM templates: the company name in two centred grey lines, with the new registration number and website.
        private static readonly string[] SkmLetterheadNameLines = { "VITROX TECHNICAL ACADEMY", "SDN. BHD." };
        private static readonly string[] SkmLetterheadLines =
        {
            "Registration No.: 202601012649 (1674747-K)",
            "746, Block A, Persiaran Cassia Selatan 3, Taman Perindustrian Batu Kawan",
            "14110 Bandar Cassia, Penang, Malaysia",
            "Tel: (+604) 545 9988 Fax: (+604) 545 9987",
        };
        private const string SkmLetterheadWebsite = "www.vitrox.edu.my";

        // DKM template: the company name on one black line beside the logo.
        private const string DkmLetterheadCompanyName = "VITROX TECHNICAL ACADEMY SDN. BHD.";
        private static readonly string[] DkmLetterheadLines =
        {
            "Registration No.: 202001005007 (1361327-U)",
            "746, Persiaran Cassia Selatan 3, Taman Perindustrian Batu Kawan",
            "14110 Bandar Cassia, Penang, Malaysia",
            "Tel: (+604) 545 9988 Fax: (+604) 545 9987",
            "www.edu.vitrox.com",
        };

        private const string SignatoryName = "Moo Keng Hao";
        private const string SignatoryTitle = "TVET Program Coordinator";
        private const string SignatoryOrganisation = "ViTrox Technical Academy";   // under the title on the DKM letter only
        // Embedded in CMS_Business (Resources\SKMLetterSignature.png), not wwwroot, so it is never served as a public file.
        private const string SignatureResourceName = "CMS_Business.Resources.SKMLetterSignature.png";

        public static byte[]? LoadSignatureImage()
        {
            using var resource = typeof(SKMWarningLetterPdfService).Assembly.GetManifestResourceStream(SignatureResourceName);
            if (resource == null) return null;
            using var bytes = new MemoryStream();
            resource.CopyTo(bytes);
            return bytes.ToArray();
        }

        private readonly IDocumentTemplateRepository _documentTemplateRepository;
        private readonly IGoogleWorkspaceService _googleWorkspaceService;

        public SKMWarningLetterPdfService(
            IDocumentTemplateRepository documentTemplateRepository,
            IGoogleWorkspaceService googleWorkspaceService)
        {
            _documentTemplateRepository = documentTemplateRepository;
            _googleWorkspaceService = googleWorkspaceService;
        }

        public async Task<string> ResolveTemplateUrlAsync(string letterType)
        {
            var template = await _documentTemplateRepository.GetByKey(SKMConstants.WarningLetterTemplateKey(letterType));
            return template?.GoogleDocUrl ?? "";
        }

        // Placeholder names available to a Google Doc template, e.g. {{StudentName}}. Dates are written the way the SKM
        // templates write them ("24th July 2026"). AbsenceDays and AbsenceDates cover every absence the letters count:
        // approved leave, sessions marked Absent without approved leave, and lateness (0.5 day for every 3 Late sessions).
        public Dictionary<string, string> BuildPlaceholders(SKMAbsenceSummaryDTO summary, string letterType, DateTime issueDate, string? instructorName, string? meetingRemarks, DateTime? meetingDate, string? meetingVenue)
        {
            string SentDate(string type)
            {
                var letter = summary.Letters.FirstOrDefault(l => l.LetterType == type);
                return letter == null ? "" : OrdinalDate(letter.SentDate);
            }

            return new Dictionary<string, string>
            {
                { "LetterTitle", SKMConstants.WarningLetterTitle(letterType) },
                { "StudentName", summary.StudentName ?? "" },
                { "StudentNumber", summary.StudentNumber ?? "" },
                { "Programme", summary.Programme ?? "" },
                { "ClassName", summary.ClassName ?? "" },
                { "InstructorName", instructorName ?? "" },
                { "AbsenceDays", summary.AbsenceDays.ToString("0.#") },
                { "AbsenceDates", WithLateness(FormatAbsenceDates(summary.UnexcusedAbsences, summary.ApprovedLeave), summary.LateSessions, summary.LateDays) },
                { "GenerateDate", OrdinalDate(issueDate) },
                { "ReminderDate", SentDate(SKMConstants.WarningLetter_R1) },
                { "FirstWarningDate", SentDate(SKMConstants.WarningLetter_W1) },
                { "SecondWarningDate", SentDate(SKMConstants.WarningLetter_W2) },
                { "MeetingRemarks", meetingRemarks ?? "" },
                { "MeetingDate", meetingDate == null ? "" : $"{meetingDate.Value:dddd}, {OrdinalDate(meetingDate.Value)}, {meetingDate.Value:h:mm tt}" },
                { "MeetingVenue", meetingVenue ?? "" },
            };
        }

        /// <summary>A date as the SKM letters write it: "24th July 2026".</summary>
        public static string OrdinalDate(DateTime date)
        {
            var day = date.Day;
            var suffix = day % 100 is 11 or 12 or 13
                ? "th"
                : (day % 10) switch { 1 => "st", 2 => "nd", 3 => "rd", _ => "th" };
            return $"{day}{suffix} {date:MMMM yyyy}";
        }

        // The absence dates followed by the lateness the letter counts (0.5 day for every 3 Late sessions):
        // "3rd October 2026 and 8th October 2026; late for 3 class sessions (0.5 day)". Lateness that uses up no leave yet
        // (fewer than 3 sessions) is left out.
        private static string WithLateness(string absenceDates, int lateSessions, double lateDays)
        {
            if (lateDays <= 0) return absenceDates;
            var lateness = $"late for {lateSessions} class session{(lateSessions == 1 ? "" : "s")} ({lateDays:0.#} day{(lateDays == 1 ? "" : "s")})";
            return string.IsNullOrEmpty(absenceDates) ? lateness : $"{absenceDates}; {lateness}";
        }

        // Every absence the letter counts, by date: "3rd October 2026, 5th October 2026 (morning) and 8th October 2026".
        // A date on its own means both sessions that day (or a Full Day of leave).
        private static string FormatAbsenceDates(IEnumerable<SKMAttendanceDTO> absences, IEnumerable<SKMLeaveApplicationDTO> approvedLeave)
        {
            var sessions = absences
                .Where(a => a.SessionDate != null && a.Session != null)
                .Select(a => (Date: a.SessionDate!.Value.Date, Session: a.Session!))
                .Concat(approvedLeave
                    .Where(l => l.LeaveDate != null)
                    .SelectMany(l => l.Session == SKMConstants.LeaveSession_FullDay
                        ? new[] { (Date: l.LeaveDate!.Value.Date, Session: SKMConstants.AttendanceSession_Morning),
                                  (Date: l.LeaveDate!.Value.Date, Session: SKMConstants.AttendanceSession_Afternoon) }
                        : new[] { (Date: l.LeaveDate!.Value.Date,
                                   Session: l.Session == SKMConstants.LeaveSession_PM ? SKMConstants.AttendanceSession_Afternoon : SKMConstants.AttendanceSession_Morning) }));

            var parts = sessions
                .GroupBy(s => s.Date)
                .OrderBy(day => day.Key)
                .Select(day => day.Select(s => s.Session).Distinct().Count() > 1
                    ? OrdinalDate(day.Key)
                    : $"{OrdinalDate(day.Key)} ({day.First().Session.ToLowerInvariant()})")
                .ToList();
            return parts.Count <= 1
                ? string.Concat(parts)
                : $"{string.Join(", ", parts.Take(parts.Count - 1))} and {parts.Last()}";
        }

        public async Task<byte[]> BuildLetterPdfAsync(string letterType, Dictionary<string, string> placeholders)
        {
            var googleDocTemplateUrl = await ResolveTemplateUrlAsync(letterType);
            if (string.IsNullOrWhiteSpace(googleDocTemplateUrl))
            {
                var logoPath = Path.Combine(Environment.CurrentDirectory, "wwwroot", "images", LetterLogoFileName);
                return BuildDefaultLetterPdf(AttendanceLetterStyle.SKM, letterType, placeholders, logoPath, LoadSignatureImage());
            }

            var fileId = _googleWorkspaceService.ExtractFileIdFromUrl(googleDocTemplateUrl);
            if (fileId == null)
            {
                throw new InvalidOperationException($"Invalid Google Doc template URL for {SKMConstants.WarningLetterTemplateKey(letterType)}.");
            }

            try
            {
                return await _googleWorkspaceService.FillTemplateAndExportPdfAsync(fileId, placeholders);
            }
            catch (GoogleApiException gex)
            {
                throw new InvalidOperationException(
                    $"Google API error while generating the PDF (HTTP {(int)gex.HttpStatusCode}). " +
                    "Make sure the Google Doc template is shared with the account used for GoogleWorkspace OAuth " +
                    $"and that the URL in Admin > Document Templates is correct. Details: {gex.Message}",
                    gex);
            }
        }

        /// <summary>
        /// The built-in letter, used when no Google Doc template is registered for the letter type. Each module follows
        /// its own template, with the letterhead on every page and the coordinator's signature beside the student's
        /// acknowledgement:
        /// - SKM: "SKM Reminder Letter" (R1) and "SKM Warning Letter" (W1 / W2 / FW). Grey centred letterhead, an
        ///   underlined title, and the JPK 80% attendance rule. The Final Warning adds the meeting.
        /// - DKM: "DKM Warning Letter". Black letterhead beside the logo and a "Re:" line. The Final Warning adds the
        ///   policy's consequence and, when one is arranged, the meeting.
        /// </summary>
        public static byte[] BuildDefaultLetterPdf(AttendanceLetterStyle style, string letterType, IReadOnlyDictionary<string, string> p, string? logoPath, byte[]? signatureImage = null)
        {
            string P(string key) => p.TryGetValue(key, out var value) ? value : "";
            var isSkm = style == AttendanceLetterStyle.SKM;

            using var doc = new PdfDocument();
            doc.PageSettings.Size = PdfPageSize.A4;
            doc.PageSettings.Margins.All = 0; // the letterhead rule is wider than the text, so every position is set below
            var page = doc.Pages.Add();
            var pageSize = page.GetClientSize();

            // Image and font streams must stay open until the document is saved.
            var keepOpen = new List<IDisposable>();
            PdfBitmap? Bitmap(byte[]? image)
            {
                if (image == null || image.Length == 0) return null;
                try
                {
                    var imageStream = new MemoryStream(image);
                    keepOpen.Add(imageStream);
                    return new PdfBitmap(imageStream);
                }
                catch { return null; /* the letter is still valid without the image */ }
            }
            var logo = Bitmap(!string.IsNullOrEmpty(logoPath) && File.Exists(logoPath) ? File.ReadAllBytes(logoPath) : null);
            var signature = Bitmap(signatureImage);

            // Text area of each template: the SKM letters use wider text and looser lines.
            float left = isSkm ? 50 : 72;
            float bodyTop = isSkm ? 166 : 154;
            float lineHeight = isSkm ? 14 : 13;
            float paragraphGap = isSkm ? 12 : 13;
            const float bottomMargin = 60;
            float width = pageSize.Width - 2 * left;
            float bodyBottom = pageSize.Height - bottomMargin;

            var fontReg = new PdfStandardFont(PdfFontFamily.Helvetica, 10.5f);
            var fontBold = new PdfStandardFont(PdfFontFamily.Helvetica, 10.5f, PdfFontStyle.Bold);
            var fontTitle = new PdfStandardFont(PdfFontFamily.Helvetica, 10.5f, PdfFontStyle.Bold | PdfFontStyle.Underline);
            float spaceWidth = fontReg.MeasureString(" ").Width;

            float y = bodyTop;
            void NewPageIfLessThan(float height)
            {
                if (y + height <= bodyBottom) return;
                page = doc.Pages.Add();
                y = bodyTop;
            }

            // Draws one paragraph, wrapping words by hand so bold and regular text can share a justified paragraph as
            // in the templates. With markup on, "**" toggles bold; text a user typed (the meeting remark) goes in with markup off.
            void Para(string text, float? spaceAfter = null, bool justify = true, bool markup = true)
            {
                if (string.IsNullOrWhiteSpace(text)) return;

                // A word is a list of (text, font) pieces, so a bold phrase followed by "," stays one word.
                var words = new List<List<(string Text, PdfFont Font)>>();
                var word = new List<(string Text, PdfFont Font)>();
                var segments = markup ? text.Split("**") : new[] { text };
                for (int s = 0; s < segments.Length; s++)
                {
                    var font = s % 2 == 1 ? fontBold : fontReg;
                    var parts = segments[s].Replace("\r", "").Replace('\n', ' ').Split(' ');
                    for (int i = 0; i < parts.Length; i++)
                    {
                        if (i > 0 && word.Count > 0) { words.Add(word); word = new List<(string Text, PdfFont Font)>(); }
                        if (parts[i].Length > 0) word.Add((parts[i], font));
                    }
                }
                if (word.Count > 0) words.Add(word);

                float WordWidth(List<(string Text, PdfFont Font)> w) => w.Sum(piece => piece.Font.MeasureString(piece.Text).Width);

                void DrawLine(List<List<(string Text, PdfFont Font)>> lineWords, float naturalWidth, bool stretch)
                {
                    NewPageIfLessThan(lineHeight);
                    float gap = spaceWidth + (stretch && lineWords.Count > 1 ? (width - naturalWidth) / (lineWords.Count - 1) : 0);
                    float x = left;
                    foreach (var lineWord in lineWords)
                    {
                        foreach (var piece in lineWord)
                        {
                            page.Graphics.DrawString(piece.Text, piece.Font, PdfBrushes.Black, new PointF(x, y));
                            x += piece.Font.MeasureString(piece.Text).Width;
                        }
                        x += gap;
                    }
                    y += lineHeight;
                }

                var line = new List<List<(string Text, PdfFont Font)>>();
                float lineWidth = 0;
                foreach (var w in words)
                {
                    float wordWidth = WordWidth(w);
                    if (line.Count > 0 && lineWidth + spaceWidth + wordWidth > width)
                    {
                        DrawLine(line, lineWidth, justify);
                        line = new List<List<(string Text, PdfFont Font)>>();
                        lineWidth = 0;
                    }
                    lineWidth += (line.Count > 0 ? spaceWidth : 0) + wordWidth;
                    line.Add(w);
                }
                if (line.Count > 0) DrawLine(line, lineWidth, false); // the last line of a justified paragraph stays left-aligned
                y += spaceAfter ?? paragraphGap;
            }

            // The SKM letters' bold, underlined title.
            void Title(string text)
            {
                NewPageIfLessThan(lineHeight);
                page.Graphics.DrawString(text, fontTitle, PdfBrushes.Black, new PointF(left, y));
                y += lineHeight + paragraphGap;
            }

            var ordinal = letterType switch
            {
                SKMConstants.WarningLetter_W2 => "Second",
                SKMConstants.WarningLetter_FW => "Final",
                _ => "First",
            };
            var (previousType, previousDate) = letterType switch
            {
                SKMConstants.WarningLetter_W1 => (SKMConstants.WarningLetter_R1, P("ReminderDate")),
                SKMConstants.WarningLetter_W2 => (SKMConstants.WarningLetter_W1, P("FirstWarningDate")),
                SKMConstants.WarningLetter_FW => (SKMConstants.WarningLetter_W2, P("SecondWarningDate")),
                _ => ("", ""),
            };
            var followsEarlierLetter = string.IsNullOrWhiteSpace(previousDate)
                ? ""
                : $" This follows the {SKMConstants.WarningLetterTitle(previousType)} Letter issued to you on {previousDate}.";

            // The Final Warning's meeting: always arranged for SKM, optional for DKM.
            void MeetingBlock()
            {
                if (letterType != SKMConstants.WarningLetter_FW || string.IsNullOrWhiteSpace(P("MeetingRemarks"))) return;
                Para("**Meeting about your absenteeism**", spaceAfter: 2, justify: false);
                Para(P("MeetingRemarks"), spaceAfter: 2, markup: false);
                Para(string.IsNullOrWhiteSpace(P("MeetingDate")) ? "" : $"Date and time: {P("MeetingDate")}", spaceAfter: 0, justify: false, markup: false);
                Para(string.IsNullOrWhiteSpace(P("MeetingVenue")) ? "" : $"Venue: {P("MeetingVenue")}", spaceAfter: 0, justify: false, markup: false);
                y += 4;
                Para("**Your attendance at this meeting is compulsory.**", justify: false);
            }

            if (isSkm && letterType == SKMConstants.WarningLetter_R1)
            {
                // "SKM Reminder Letter"
                Para("**Private & Confidential**", spaceAfter: 0, justify: false);
                Para($"Date : {P("GenerateDate")}", spaceAfter: lineHeight, justify: false, markup: false);
                Para(P("StudentName"), spaceAfter: 0, justify: false, markup: false);
                Para(P("StudentNumber"), spaceAfter: lineHeight * 2, justify: false, markup: false);
                Title("REMINDER REGARDING ABSENCE");

                Para("I am writing to formally address your attendance record concerning your absences from classes and/or workplace duties.");
                Para($"Our records indicate that you have been absent on several occasions on **{P("AbsenceDates")}**. While we acknowledge " +
                     "that the reasons provided may be legitimate, frequent absences may affect your learning progress, practical training, " +
                     "work performance, and overall commitment to the programme.");
                Para("As our student, you are expected to maintain satisfactory attendance and make every effort to attend all scheduled " +
                     "classes and workplace assignments. In situations where absence is unavoidable, students are required to " +
                     "**notify both your supervisor and the lecturer** promptly, as well as **submit the necessary supporting documents " +
                     "(if applicable)** in accordance with the procedures outlined in the ViTrox Student Handbook.");
                Para("Please be reminded that although your leave applications may have been approved with valid reasons, **each absence " +
                     "will still affect your overall attendance percentage**. Approved leave only serves as a valid justification for your " +
                     "absence and does not exempt you from the programme's attendance requirements. As such, repeated absences, even with " +
                     "valid reasons, will continue to reduce your attendance percentage and may impact your academic progress and " +
                     "eligibility to successfully complete the programme.");
                Para("**Maintaining a minimum attendance rate of 80% is a mandatory requirement for all SKM students.** In accordance with " +
                     "the requirements set by the Jabatan Pembangunan Kemahiran (JPK), students whose attendance falls below **80%** for any " +
                     "Competency Unit (CU) or training module **will not be eligible to attend the Final Evaluation (Penilaian Akhir)**. " +
                     "Consequently, students who fail to meet this minimum attendance requirement may not fulfil the programme completion " +
                     "requirements and may risk not being awarded the **Sijil Kemahiran Malaysia (SKM)**.");
                Para("We would like to remind you to manage your remaining leave responsibly. Once your leave entitlement has been fully " +
                     "utilised, any subsequent absences may be treated in accordance with the attendance and disciplinary policies stated " +
                     "in the ViTrox Student Handbook and may be subject to further review.");
                Para("It is important that you understand the significance of maintaining good attendance throughout your training period. " +
                     "Consistent attendance is essential for your academic progress, skills development, workplace performance, and " +
                     "successful completion of the programme.");
                Para("In light of the above, this letter serves as a **formal reminder** to monitor your attendance carefully and utilise " +
                     "your remaining leave only when absolutely necessary. We strongly encourage you to remain committed to your training " +
                     "and fulfil your responsibilities as our student.");
                Para("Failure to demonstrate improvement in your attendance or continued excessive absences may result in further " +
                     "disciplinary action, including but not limited to suspension or dismissal from the programme.");
                Para("We sincerely hope that this reminder encourages you to improve your attendance and complete your training " +
                     "successfully. Should you have any questions or require assistance regarding your attendance or leave balance, " +
                     "please do not hesitate to contact our officer or lecturer.");
            }
            else if (isSkm)
            {
                // "SKM Warning Letter"
                var warning = letterType switch
                {
                    SKMConstants.WarningLetter_W2 => "second formal warning",
                    SKMConstants.WarningLetter_FW => "final formal warning",
                    _ => "formal warning",
                };
                Para("**Private & Confidential**", spaceAfter: 0, justify: false);
                Para($"Date : {P("GenerateDate")}", spaceAfter: lineHeight, justify: false, markup: false);
                Para(P("StudentName"), spaceAfter: 0, justify: false, markup: false);
                Para(P("StudentNumber"), spaceAfter: lineHeight, justify: false, markup: false);
                Title($"{ordinal.ToUpperInvariant()} WARNING LETTER REGARDING ABSENCE");
                Para($"Dear {P("StudentName")},", justify: false, markup: false);

                Para($"This letter serves as a **{warning} regarding your attendance record** concerning your repeated absences from " +
                     "classes and/or workplace duties." + followsEarlierLetter);
                Para($"Based on our records, you have been absent on the following dates: **{P("AbsenceDates")}**. Your repeated absences " +
                     "are a matter of concern, as they may negatively affect your learning progress, practical training, work performance, " +
                     "and overall commitment to the Sijil Kemahiran Malaysia (SKM) programme.");
                Para("As a student of ViTrox Technical Academy Sdn. Bhd., you are expected to maintain satisfactory attendance and fulfil " +
                     "your responsibilities throughout your training period. You are required to attend all scheduled classes and " +
                     "workplace assignments punctually. In the event of unavoidable absence, you must promptly inform both your supervisor " +
                     "and lecturer and submit the necessary supporting documents, where applicable, in accordance with the procedures " +
                     "outlined in the ViTrox Student Handbook.");
                Para("Please be reminded that **approved leave does not exempt you from the programme's minimum attendance requirements**. " +
                     "Although your leave may be approved for valid reasons, each absence will still affect your overall attendance percentage.");
                Para("All SKM students are required to maintain a **minimum attendance rate of 80%**. In accordance with the requirements set " +
                     "by the Jabatan Pembangunan Kemahiran (JPK), students whose attendance falls below 80% for any Competency Unit (CU) or " +
                     "training module will not be eligible to attend the Final Evaluation (Penilaian Akhir). Failure to meet this " +
                     "requirement may affect your eligibility to complete the programme and obtain the Sijil Kemahiran Malaysia (SKM).");
                Para("In view of the above, you are hereby **formally warned to improve and maintain your attendance immediately**. You are " +
                     "expected to take this matter seriously, manage your remaining leave responsibly, and ensure that any future absences " +
                     "are properly communicated and supported by the necessary documentation.");
                MeetingBlock();
                Para("Please be advised that **failure to demonstrate improvement or continued excessive absences may result in further " +
                     "disciplinary action**, in accordance with the ViTrox Student Handbook and applicable programme policies. Such action " +
                     "may include suspension or dismissal from the programme, subject to the applicable procedures.");
                Para("We trust that you will give this matter your immediate attention and take the necessary steps to improve your " +
                     "attendance. Should you require clarification or assistance regarding your attendance record or leave balance, please " +
                     "contact the relevant officer or lecturer.");
                Para("Kindly acknowledge receipt of this warning letter by signing and dating the acknowledgement section below.");
                Para("Thank you for your attention and cooperation.");
            }
            else
            {
                // "DKM Warning Letter"
                var servesAs = letterType switch
                {
                    SKMConstants.WarningLetter_W1 => "a formal warning",
                    SKMConstants.WarningLetter_W2 => "a second formal warning",
                    _ => "a final formal warning",
                };
                var days = P("AbsenceDays");
                var dayWord = days == "1" ? "day" : "days";

                Para("**Private & Confidential**", justify: false);
                Para($"Date: {P("GenerateDate")}", spaceAfter: 0, justify: false, markup: false);
                Para(P("StudentName"), spaceAfter: 0, justify: false, markup: false);
                Para(P("StudentNumber"), spaceAfter: 0, justify: false, markup: false);
                y += lineHeight;
                Para($"Re: **{ordinal}** Warning Letter Regarding **Absence**", justify: false);

                Para("I am writing to formally address the matter of your absence. It has come to our attention that " +
                     $"you have been **absent from classes for {days} {dayWord} on {P("AbsenceDates")}**, which is not in alignment " +
                     "with the expected standards and regulations set forth by ViTrox Technical Academy." + followsEarlierLetter);
                Para("As a student of ViTrox Technical Academy, it is essential to uphold the values of integrity, responsibility, and respect for " +
                     "others within the academic community. Unfortunately, your recent actions have been in violation of these principles, " +
                     "as listed in the ViTrox Technical Academy Student Handbook.");
                Para("It is imperative that you understand the seriousness of this situation and the potential consequences of continued " +
                     "disregard for the rules and standards set forth by our institution. Such behavior not only reflects poorly on yourself " +
                     "but also undermines the integrity of our academic community.");
                Para($"In light of the above, this letter serves as {servesAs}. You are hereby advised to rectify your behavior immediately " +
                     "and to adhere strictly to the rules and regulations outlined in the ViTrox Technical Academy Student Handbook.");
                MeetingBlock();
                Para("Failure to demonstrate improvement and compliance may result in further disciplinary action, including but not " +
                     "limited to suspension or dismissal.");
                // The Final Warning adds the DKM policy's consequence (DKMConstants.FinalWarningConsequence).
                if (letterType == SKMConstants.WarningLetter_FW && !string.IsNullOrWhiteSpace(P("FinalWarningConsequence")))
                {
                    Para($"**{P("FinalWarningConsequence")}**");
                }
                Para("We sincerely hope that this warning serves as a wake-up call and an opportunity for reflection and " +
                     "positive change. Should you have any questions or concerns regarding this matter, please do not hesitate to contact me directly.");
            }

            // Signature block, kept together on one page: coordinator on the left, student's acknowledgement on the right.
            y += 12;
            NewPageIfLessThan(isSkm ? 125 : 115);
            var g = page.Graphics;
            float rightX = left + width * (isSkm ? 0.6f : 0.66f);
            g.DrawString("Sincerely,", fontReg, PdfBrushes.Black, new PointF(left, y));
            g.DrawString("Student acknowledgement,", fontReg, PdfBrushes.Black, new PointF(rightX, y));
            if (signature != null && signature.Height > 0)
            {
                // Between "Sincerely," and the coordinator's name, as in the templates.
                const float signatureHeight = 40;
                g.DrawImage(signature, new RectangleF(left, y + (isSkm ? 24 : 15), signatureHeight * signature.Width / signature.Height, signatureHeight));
            }
            y += isSkm ? 72 : 60; // space to sign
            g.DrawString(SignatoryName, fontReg, PdfBrushes.Black, new PointF(left, y));
            g.DrawLine(new PdfPen(PdfBrushes.Black, 0.8f) { DashStyle = PdfDashStyle.Dot }, rightX, y + 10, rightX + 125, y + 10);
            y += 13;
            g.DrawString(SignatoryTitle, fontReg, PdfBrushes.Black, new PointF(left, y));
            g.DrawString("Date :", fontReg, PdfBrushes.Black, new PointF(rightX, y));
            if (!isSkm)
            {
                y += 13;
                g.DrawString(SignatoryOrganisation, fontReg, PdfBrushes.Black, new PointF(left, y));
            }

            if (isSkm)
            {
                DrawSkmLetterhead(doc, logo, keepOpen);
            }
            else
            {
                DrawDkmLetterhead(doc, logo, pageSize, left, keepOpen);
            }

            using var stream = new MemoryStream();
            doc.Save(stream);
            keepOpen.ForEach(d => d.Dispose());
            return stream.ToArray();
        }

        // SKM letterhead on every page, placed as in the SKM templates: the logo on the left; the company name in two grey
        // lines and the details in small grey type, centred to its right; the website as a blue link; a thin grey rule.
        private static void DrawSkmLetterhead(PdfDocument doc, PdfBitmap? logo, List<IDisposable> keepOpen)
        {
            const float centreX = 386, nameTop = 51, nameLineWidth = 242, nameLineGap = 18;
            const float detailsTop = 88, detailLineGap = 7.9f, ruleY = 143, ruleLeft = 53, ruleRight = 530;
            const float logoX = 63, logoTop = 53, logoWidth = 108;

            // Sized so the first line of the name is as wide as in the templates, whichever font the server has.
            var nameAt18 = CompanyNameFont(18, keepOpen).MeasureString(SkmLetterheadNameLines[0]).Width;
            var fontName = CompanyNameFont(18 * nameLineWidth / nameAt18, keepOpen);
            var fontDetails = new PdfStandardFont(PdfFontFamily.Helvetica, 6.6f);
            var fontLink = new PdfStandardFont(PdfFontFamily.Helvetica, 6.6f, PdfFontStyle.Underline);
            var nameGrey = new PdfSolidBrush(new PdfColor(153, 153, 153));
            var detailsGrey = new PdfSolidBrush(new PdfColor(128, 128, 128));
            var linkBlue = new PdfSolidBrush(new PdfColor(17, 85, 204));
            var centred = new PdfStringFormat { Alignment = PdfTextAlignment.Center };

            foreach (PdfPage letterPage in doc.Pages)
            {
                var lg = letterPage.Graphics;
                for (int i = 0; i < SkmLetterheadNameLines.Length; i++)
                {
                    lg.DrawString(SkmLetterheadNameLines[i], fontName, nameGrey, new PointF(centreX, nameTop + i * nameLineGap), centred);
                }
                float ly = detailsTop;
                foreach (var line in SkmLetterheadLines)
                {
                    lg.DrawString(line, fontDetails, detailsGrey, new PointF(centreX, ly), centred);
                    ly += detailLineGap;
                }
                var link = new PdfTextWebLink
                {
                    Url = "https://" + SkmLetterheadWebsite,
                    Text = SkmLetterheadWebsite,
                    Font = fontLink,
                    Brush = linkBlue
                };
                link.DrawTextWebLink(letterPage, new PointF(centreX - fontLink.MeasureString(SkmLetterheadWebsite).Width / 2, ly + 1));
                lg.DrawLine(new PdfPen(new PdfColor(170, 170, 170), 0.75f), ruleLeft, ruleY, ruleRight, ruleY);

                if (logo != null && logo.Width > 0)
                {
                    lg.DrawImage(logo, new RectangleF(logoX, logoTop, logoWidth, logoWidth * logo.Height / logo.Width));
                }
            }
        }

        // DKM letterhead on every page, placed as in the DKM template: the logo on the left; the company name and the
        // address lines left-aligned beside it, in black; a thick rule under both.
        private static void DrawDkmLetterhead(PdfDocument doc, PdfBitmap? logo, SizeF pageSize, float left, List<IDisposable> keepOpen)
        {
            const float letterheadX = 206, nameTop = 52, nameWidth = 300, logoWidth = 114, ruleLeft = 65;
            // Sized so the name is as wide as in the template, whichever font the server has.
            var nameAt18 = CompanyNameFont(18, keepOpen).MeasureString(DkmLetterheadCompanyName).Width;
            var fontCompany = CompanyNameFont(18 * nameWidth / nameAt18, keepOpen);
            var fontLetterhead = new PdfStandardFont(PdfFontFamily.Helvetica, 8.8f);
            foreach (PdfPage letterPage in doc.Pages)
            {
                var lg = letterPage.Graphics;
                lg.DrawString(DkmLetterheadCompanyName, fontCompany, PdfBrushes.Black, new PointF(letterheadX, nameTop));
                float ly = nameTop + fontCompany.Height;
                foreach (var line in DkmLetterheadLines)
                {
                    lg.DrawString(line, fontLetterhead, PdfBrushes.Black, new PointF(letterheadX, ly));
                    ly += 9.6f;
                }
                lg.DrawLine(new PdfPen(PdfBrushes.Black, 2), ruleLeft, ly + 8, pageSize.Width - ruleLeft, ly + 8);

                if (logo != null && logo.Width > 0)
                {
                    // Left of the company details, vertically centred on them.
                    float logoHeight = logoWidth * logo.Height / logo.Width;
                    lg.DrawImage(logo, new RectangleF(left + 4, (nameTop + 6 + ly) / 2 - logoHeight / 2, logoWidth, logoHeight));
                }
            }
        }

        // The templates' company name is in Arial Black. It is used when the server has it, otherwise Helvetica Bold.
        private static PdfFont CompanyNameFont(float size, List<IDisposable> keepOpen)
        {
            try
            {
                var fontsFolder = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);
                var arialBlack = string.IsNullOrEmpty(fontsFolder) ? "" : Path.Combine(fontsFolder, "ariblk.ttf");
                if (File.Exists(arialBlack))
                {
                    var fontStream = new MemoryStream(File.ReadAllBytes(arialBlack));
                    keepOpen.Add(fontStream);
                    return new PdfTrueTypeFont(fontStream, size);
                }
            }
            catch { /* fall back to the standard font */ }
            return new PdfStandardFont(PdfFontFamily.Helvetica, size, PdfFontStyle.Bold);
        }
    }
}
