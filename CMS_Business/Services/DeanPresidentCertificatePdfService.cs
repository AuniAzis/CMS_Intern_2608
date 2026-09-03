using CMS_Business.Repository.IRepository;
using Google;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS_Business.Services
{
    public interface IDeanPresidentCertificatePdfService
    {
        Task<string> ResolveTemplateUrlAsync();
        Dictionary<string, string> BuildPlaceholders(string studentName, string studentNumber, string? nric, string? passport, string? programmeName, string? semesterName, string listType);
        Task<byte[]> BuildCertificatePdfAsync(string googleDocTemplateUrl, Dictionary<string, string> placeholders);
    }

    // Single Google Doc template shared by both Dean's List and President's List (per the "[CMS]
    // President & Dean's List_.._final design" sample) - the two variants only differ in the
    // ListType/ListTypeHeading wording, so no separate old/new-logo-style template pair is needed.
    // Mirrors CompletionLetterPdfService/AttendanceLetterPdfService's GoogleWorkspaceService pipeline.
    public class DeanPresidentCertificatePdfService : IDeanPresidentCertificatePdfService
    {
        private const string TemplateKey = "DeanPresidentCertificate";

        private readonly IDocumentTemplateRepository _documentTemplateRepository;
        private readonly IGoogleWorkspaceService _googleWorkspaceService;

        public DeanPresidentCertificatePdfService(
            IDocumentTemplateRepository documentTemplateRepository,
            IGoogleWorkspaceService googleWorkspaceService)
        {
            _documentTemplateRepository = documentTemplateRepository;
            _googleWorkspaceService = googleWorkspaceService;
        }

        public async Task<string> ResolveTemplateUrlAsync()
        {
            var template = await _documentTemplateRepository.GetByKey(TemplateKey);
            return template?.GoogleDocUrl ?? "";
        }

        public Dictionary<string, string> BuildPlaceholders(string studentName, string studentNumber, string? nric, string? passport, string? programmeName, string? semesterName, string listType)
        {
            // AcademicStatusReport's Status field is "Dean List"/"President List" - reworded here into
            // the certificate's own "Dean's List"/"President's List" phrasing, in both the bold
            // all-caps heading form and the title-case inline sentence form ("...academic excellence
            // in the {{ListTypeText}} for").
            bool isPresident = string.Equals(listType, "President List", StringComparison.OrdinalIgnoreCase);
            string listTypeText = isPresident ? "President's List" : "Dean's List";

            return new Dictionary<string, string>
            {
                { "StudentName", studentName ?? "" },
                { "StudentNumber", studentNumber ?? "" },
                { "NRIC", nric ?? "" },
                { "Passport", passport ?? "" },
                { "Programme.Name", programmeName ?? "" },
                { "SemesterName", semesterName ?? "" },
                { "ListType", listTypeText.ToUpperInvariant() },
                { "ListTypeText", listTypeText },
                { "GenerateDate", DateTime.UtcNow.AddHours(8).ToString("dd MMMM yyyy") },
            };
        }

        public async Task<byte[]> BuildCertificatePdfAsync(string googleDocTemplateUrl, Dictionary<string, string> placeholders)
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
