using CMS_Business.Repository.IRepository;
using CMS_Models;
using Google;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CMS_Business.Services
{
    public interface IOfferLetterService
    {
        string ResolveFilenamePrefix(bool hasConditions);
        string ResolveEnrollmentType(bool hasConditions);
        Task<string> ResolveTemplateUrlAsync(bool hasConditions);
        Task<string> ResolveTemplateUrlAsync(int? programmeConditionId, int? programmeDocumentTemplateId = null);
        string GetGoogleDocExportUrl(string googleDocUrl);
        Dictionary<string, string> BuildPlaceholders(EnrollmentDTO enrollment, StudentDTO student, ProgrammeDTO programme, SchoolDTO school, SemesterDTO semester, StudentAddressDTO studentAddress, StaffDTO staff, IEnumerable<string> conditionDescriptions);
        Task<byte[]> BuildOfferLetterPdfAsync(string googleDocTemplateUrl, Dictionary<string, string> placeholders);
    }

    // Shared by StudentV2.razor and ProgrammeEnrollment.razor so the placeholder-fill/PDF-export
    // pipeline and the conditional-vs-normal template/prefix logic aren't duplicated a third time.
    public class OfferLetterService : IOfferLetterService
    {
        private readonly IDocumentTemplateRepository _documentTemplateRepository;
        private readonly IProgrammeConditionRepository _programmeConditionRepository;
        private readonly IGoogleWorkspaceService _googleWorkspaceService;

        public OfferLetterService(
            IDocumentTemplateRepository documentTemplateRepository,
            IProgrammeConditionRepository programmeConditionRepository,
            IGoogleWorkspaceService googleWorkspaceService)
        {
            _documentTemplateRepository = documentTemplateRepository;
            _programmeConditionRepository = programmeConditionRepository;
            _googleWorkspaceService = googleWorkspaceService;
        }

        public string ResolveFilenamePrefix(bool hasConditions) => hasConditions ? "Conditional Offer Letter" : "Offer Letter";

        public string ResolveEnrollmentType(bool hasConditions) => hasConditions ? "Conditional" : "Normal";

        public async Task<string> ResolveTemplateUrlAsync(bool hasConditions)
        {
            if (hasConditions)
            {
                var conditionalTemplate = await _documentTemplateRepository.GetByKey("ConditionalOfferLetter");
                if (conditionalTemplate != null && !string.IsNullOrWhiteSpace(conditionalTemplate.GoogleDocUrl))
                {
                    return conditionalTemplate.GoogleDocUrl;
                }
            }

            var defaultTemplate = await _documentTemplateRepository.GetByKey("OfferLetter");
            return defaultTemplate?.GoogleDocUrl ?? "";
        }

        public async Task<string> ResolveTemplateUrlAsync(int? programmeConditionId, int? programmeDocumentTemplateId = null)
        {
            if (programmeConditionId != null)
            {
                var condition = await _programmeConditionRepository.Get(programmeConditionId.Value);
                if (condition != null && condition.DocumentTemplateId != null)
                {
                    var specificTemplate = await _documentTemplateRepository.Get(condition.DocumentTemplateId.Value);
                    if (specificTemplate != null && specificTemplate.IsActive && !string.IsNullOrWhiteSpace(specificTemplate.GoogleDocUrl))
                    {
                        return specificTemplate.GoogleDocUrl;
                    }
                }
            }
            else if (programmeDocumentTemplateId != null)
            {
                // Normal (non-conditional) enrollment: prefer this programme's own template, if it has one,
                // over the shared generic "OfferLetter" template.
                var programmeTemplate = await _documentTemplateRepository.Get(programmeDocumentTemplateId.Value);
                if (programmeTemplate != null && programmeTemplate.IsActive && !string.IsNullOrWhiteSpace(programmeTemplate.GoogleDocUrl))
                {
                    return programmeTemplate.GoogleDocUrl;
                }
            }

            return await ResolveTemplateUrlAsync(programmeConditionId != null);
        }

        public string GetGoogleDocExportUrl(string googleDocUrl)
        {
            if (string.IsNullOrWhiteSpace(googleDocUrl)) return null;
            try
            {
                var uri = new Uri(googleDocUrl.Trim());
                var segments = uri.AbsolutePath.Split('/', StringSplitOptions.RemoveEmptyEntries);
                int dIndex = Array.IndexOf(segments, "d");
                if (dIndex >= 0 && dIndex + 1 < segments.Length)
                {
                    var fileId = segments[dIndex + 1];
                    return $"https://docs.google.com/document/d/{fileId}/export?format=docx";
                }
            }
            catch { }
            return null;
        }

        public Dictionary<string, string> BuildPlaceholders(EnrollmentDTO enrollment, StudentDTO student, ProgrammeDTO programme, SchoolDTO school, SemesterDTO semester, StudentAddressDTO studentAddress, StaffDTO staff, IEnumerable<string> conditionDescriptions)
        {
            string date = enrollment?.OfferLetterDate?.ToString("dd MMMM yyyy") ?? DateTime.Now.ToString("dd MMMM yyyy");

            return new Dictionary<string, string>
            {
                { "StudentName", student?.FormalName ?? "" },
                { "StudentNumber", enrollment?.StudentNumber ?? "" },
                { "NRIC", student?.NRIC ?? "" },
                { "Passport", student?.Passport ?? "" },
                { "Programme.Name", programme?.Name ?? "" },
                { "School.Name", school?.Name ?? "" },
                { "StudyMode", enrollment?.ModeOfStudy ?? "" },
                { "Duration", (enrollment?.Duration?.ToString() ?? "") + " years" },
                { "Orientation.Date", semester?.OrientationDate.ToString("dd MMMM yyyy") ?? "" },
                { "GenerateDate", date },
                { "StudentAddress.Line1", studentAddress?.Line1 ?? "" },
                { "StudentAddress.Line2", studentAddress?.Line2 ?? "" },
                { "StudentAddress.PostCode", studentAddress?.PostCode ?? "" },
                { "StudentAddress.City", studentAddress?.City ?? "" },
                { "StudentAddress.State", studentAddress?.State ?? "" },
                { "Staff.Name", staff?.Name ?? "" },
                { "Staff.Designation", staff?.Designation ?? "" },
                { "Conditions", conditionDescriptions != null ? string.Join("; ", conditionDescriptions) : "" },
            };
        }

        public async Task<byte[]> BuildOfferLetterPdfAsync(string googleDocTemplateUrl, Dictionary<string, string> placeholders)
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
                    "Make sure the Google Doc template is shared with the service account (Viewer access " +
                    $"is enough) and that the URL in Admin > Document Templates is correct. Details: {gex.Message}",
                    gex);
            }
        }
    }
}
