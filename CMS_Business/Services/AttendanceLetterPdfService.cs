using CMS_Business.Repository.IRepository;
using Google;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS_Business.Services
{
    public interface IAttendanceLetterPdfService
    {
        Task<string> ResolveTemplateUrlAsync(string letterType);
        Dictionary<string, string> BuildPlaceholders(string studentName, string studentNumber, string className, string? programmeName, double percentageAbsent, DateTime issueDate, DateTime? firstWarningDate, DateTime? secondWarningDate, DateTime? appealDeadline);
        Task<byte[]> BuildAttendanceLetterPdfAsync(string googleDocTemplateUrl, Dictionary<string, string> placeholders);
    }

    // Mirrors OfferLetterService's Google Docs template pipeline (see GoogleWorkspaceService) so
    // attendance warning/barring letters render via Google's own PDF engine instead of the old
    // Syncfusion-drawn PDF.
    public class AttendanceLetterPdfService : IAttendanceLetterPdfService
    {
        private readonly IDocumentTemplateRepository _documentTemplateRepository;
        private readonly IGoogleWorkspaceService _googleWorkspaceService;

        public AttendanceLetterPdfService(
            IDocumentTemplateRepository documentTemplateRepository,
            IGoogleWorkspaceService googleWorkspaceService)
        {
            _documentTemplateRepository = documentTemplateRepository;
            _googleWorkspaceService = googleWorkspaceService;
        }

        // Maps AttendanceLetterMonitor's LetterWarning1/LetterWarning2/LetterBarring constants
        // ("Warning1"/"Warning2"/"Barring") to the DocumentTemplate.TemplateKey values set up in
        // Admin > Document Templates for the attendance letter Google Docs.
        public static string ResolveTemplateKey(string letterType) => letterType switch
        {
            "Warning1" => "FirstWarning",
            "Warning2" => "SecondWarning",
            "Barring" => "Barring",
            _ => letterType
        };

        public async Task<string> ResolveTemplateUrlAsync(string letterType)
        {
            var template = await _documentTemplateRepository.GetByKey(ResolveTemplateKey(letterType));
            return template?.GoogleDocUrl ?? "";
        }

        public Dictionary<string, string> BuildPlaceholders(string studentName, string studentNumber, string className, string? programmeName, double percentageAbsent, DateTime issueDate, DateTime? firstWarningDate, DateTime? secondWarningDate, DateTime? appealDeadline)
        {
            return new Dictionary<string, string>
            {
                { "StudentName", studentName ?? "" },
                { "StudentNumber", studentNumber ?? "" },
                { "ClassName", className ?? "" },
                { "Programme.Name", programmeName ?? "" },
                { "PercentageAbsent", percentageAbsent.ToString("0.##") + "%" },
                { "GenerateDate", issueDate.ToString("dd MMMM yyyy") },
                { "FirstWarningDate", firstWarningDate?.ToString("dd MMMM yyyy") ?? "" },
                { "SecondWarningDate", secondWarningDate?.ToString("dd MMMM yyyy") ?? "" },
                { "AppealDeadline", appealDeadline?.ToString("dd MMMM yyyy") ?? "" },
            };
        }

        public async Task<byte[]> BuildAttendanceLetterPdfAsync(string googleDocTemplateUrl, Dictionary<string, string> placeholders)
        {
            var fileId = _googleWorkspaceService.ExtractFileIdFromUrl(googleDocTemplateUrl);
            if (fileId == null)
            {
                throw new InvalidOperationException("Invalid Google Doc template URL.");
            }

            try
            {
                return await _googleWorkspaceService.FillTemplateAndExportPdfAsync(fileId, placeholders);
            }
            catch (GoogleApiException gex)
            {
                // Not an HttpRequestException, so this bypasses callers' catch(HttpRequestException)
                // block for the old docx-download failure mode - bake the same actionable guidance in
                // here so it still surfaces through their generic catch(Exception) branch.
                throw new InvalidOperationException(
                    $"Google API error while generating the PDF (HTTP {(int)gex.HttpStatusCode}). " +
                    "Make sure the Google Doc template is shared with the account used for " +
                    $"GoogleWorkspace OAuth (Viewer access is enough) and that the URL in Admin > Document " +
                    $"Templates is correct. Details: {gex.Message}",
                    gex);
            }
        }
    }
}
