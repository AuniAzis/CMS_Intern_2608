using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_Models;
using Google;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace CMS_Business.Services
{
    public interface IDKMWarningLetterPdfService
    {
        Task<string> ResolveTemplateUrlAsync(string letterType);
        Dictionary<string, string> BuildPlaceholders(DKMAbsenceSummaryDTO summary, string letterType, DateTime issueDate, string? instructorName, string? meetingRemarks, DateTime? meetingDate, string? meetingVenue);
        Task<byte[]> BuildLetterPdfAsync(string letterType, Dictionary<string, string> placeholders);
    }

    // DKM attendance warning letters (W1, W2, FW), the DKM copy of SKMWarningLetterPdfService.
    // A Google Doc template registered in Admin > Document Templates under DKMConstants.WarningLetterTemplateKey
    // is used when there is one. Otherwise SKMWarningLetterPdfService.BuildDefaultLetterPdf draws the "DKM Warning Letter"
    // (AttendanceLetterStyle.DKM), so the TVET letter layouts, logo and signature are kept in one place for both modules.
    public class DKMWarningLetterPdfService : IDKMWarningLetterPdfService
    {
        private readonly IDocumentTemplateRepository _documentTemplateRepository;
        private readonly IGoogleWorkspaceService _googleWorkspaceService;

        public DKMWarningLetterPdfService(
            IDocumentTemplateRepository documentTemplateRepository,
            IGoogleWorkspaceService googleWorkspaceService)
        {
            _documentTemplateRepository = documentTemplateRepository;
            _googleWorkspaceService = googleWorkspaceService;
        }

        public async Task<string> ResolveTemplateUrlAsync(string letterType)
        {
            var template = await _documentTemplateRepository.GetByKey(DKMConstants.WarningLetterTemplateKey(letterType));
            return template?.GoogleDocUrl ?? "";
        }

        // Placeholder names available to a Google Doc template, e.g. {{StudentName}}. The same names as the SKM letters.
        public Dictionary<string, string> BuildPlaceholders(DKMAbsenceSummaryDTO summary, string letterType, DateTime issueDate, string? instructorName, string? meetingRemarks, DateTime? meetingDate, string? meetingVenue)
        {
            string SentDate(string type) => summary.Letters.FirstOrDefault(l => l.LetterType == type)?.SentDate.ToString("d MMMM yyyy") ?? "";

            return new Dictionary<string, string>
            {
                { "LetterTitle", DKMConstants.WarningLetterTitle(letterType) },
                { "StudentName", summary.StudentName ?? "" },
                { "StudentNumber", summary.StudentNumber ?? "" },
                { "Programme", summary.Programme ?? "" },
                { "ClassName", summary.ClassName ?? "" },
                { "InstructorName", instructorName ?? "" },
                { "AbsenceDays", summary.AbsenceDays.ToString("0.#") },
                { "AbsenceDates", FormatAbsenceDates(summary.UnexcusedAbsences) },
                { "GenerateDate", issueDate.ToString("d MMMM yyyy") },
                // No ReminderDate: DKM has no First Reminder (DKMConstants.WarningLetters_All).
                { "FirstWarningDate", SentDate(DKMConstants.WarningLetter_W1) },
                { "SecondWarningDate", SentDate(DKMConstants.WarningLetter_W2) },
                { "MeetingRemarks", meetingRemarks ?? "" },
                { "MeetingDate", meetingDate?.ToString("dddd, d MMMM yyyy, h:mm tt") ?? "" },
                { "MeetingVenue", meetingVenue ?? "" },
                { "FinalWarningConsequence", letterType == DKMConstants.WarningLetter_FW ? DKMConstants.FinalWarningConsequence : "" },
            };
        }

        // "3 October 2026, 5 October 2026 (morning) and 8 October 2026". A date on its own means both sessions that day.
        private static string FormatAbsenceDates(IEnumerable<DKMAttendanceDTO> absences)
        {
            var parts = absences
                .Where(a => a.SessionDate != null)
                .GroupBy(a => a.SessionDate!.Value.Date)
                .OrderBy(day => day.Key)
                .Select(day => day.Select(a => a.Session).Distinct().Count() > 1
                    ? day.Key.ToString("d MMMM yyyy")
                    : $"{day.Key:d MMMM yyyy} ({day.First().Session?.ToLowerInvariant()})")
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
                var logoPath = Path.Combine(Environment.CurrentDirectory, "wwwroot", "images", SKMWarningLetterPdfService.LetterLogoFileName);
                return SKMWarningLetterPdfService.BuildDefaultLetterPdf(AttendanceLetterStyle.DKM, letterType, placeholders, logoPath, SKMWarningLetterPdfService.LoadSignatureImage());
            }

            var fileId = _googleWorkspaceService.ExtractFileIdFromUrl(googleDocTemplateUrl);
            if (fileId == null)
            {
                throw new InvalidOperationException($"Invalid Google Doc template URL for {DKMConstants.WarningLetterTemplateKey(letterType)}.");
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
    }
}
