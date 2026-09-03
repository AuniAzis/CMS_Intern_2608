using CMS_Business.Repository.IRepository;
using Google;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS_Business.Services
{
    public interface IFinalCertificatePdfService
    {
        Task<string> ResolveTemplateUrlAsync(string logoVariant);
        Dictionary<string, string> BuildPlaceholders(string studentName, string studentNumber, string? programmeName, string? schoolName, string? intakeCode, double cgpa, DateTime completionDate, string? serialNo);
        Task<byte[]> BuildFinalCertificatePdfAsync(string googleDocTemplateUrl, Dictionary<string, string> placeholders);
    }

    // Classification of Honours banding shared by the certificate wording ("has been awarded ... with
    // Merit") and the GraduatedDiplomaList grid/legend, so the CGPA cutoffs live in exactly one place.
    public static class HonoursClassification
    {
        public const string Distinction = "Distinction";
        public const string Merit = "Merit";
        public const string Pass = "Pass";

        public static string Resolve(double cgpa) => cgpa switch
        {
            >= 3.67 => Distinction,
            >= 3.00 => Merit,
            >= 2.00 => Pass,
            _ => ""
        };

        // Certificates only spell out the honours suffix for Distinction/Merit - a plain Pass is stated
        // as just "... has been awarded Diploma in X" with no trailing honours phrase.
        public static string ToSuffix(string classification) => classification switch
        {
            Distinction => "Distinction",
            Merit => "Merit",
            Pass => "Pass",
            _ => ""
        };
    }

    // Mirrors OfferLetterService/AttendanceLetterPdfService's Google Docs template pipeline (see
    // GoogleWorkspaceService) - two DocumentTemplate rows (old vs new ViTrox logo baked into the Doc
    // itself) share the same flat placeholder set, selected only by which logo variant was clicked.
    public class FinalCertificatePdfService : IFinalCertificatePdfService
    {
        private readonly IDocumentTemplateRepository _documentTemplateRepository;
        private readonly IGoogleWorkspaceService _googleWorkspaceService;

        public FinalCertificatePdfService(
            IDocumentTemplateRepository documentTemplateRepository,
            IGoogleWorkspaceService googleWorkspaceService)
        {
            _documentTemplateRepository = documentTemplateRepository;
            _googleWorkspaceService = googleWorkspaceService;
        }

        // Maps GraduatedDiplomaList's "CertOldLogo"/"CertNewLogo" button choice to the
        // DocumentTemplate.TemplateKey values set up in Admin > Document Templates for the two Final
        // Certificate Google Docs.
        public static string ResolveTemplateKey(string logoVariant) => logoVariant switch
        {
            "CertOldLogo" => "FinalCertificateOldLogo",
            "CertNewLogo" => "FinalCertificateNewLogo",
            _ => logoVariant
        };

        public async Task<string> ResolveTemplateUrlAsync(string logoVariant)
        {
            var template = await _documentTemplateRepository.GetByKey(ResolveTemplateKey(logoVariant));
            return template?.GoogleDocUrl ?? "";
        }

        public Dictionary<string, string> BuildPlaceholders(string studentName, string studentNumber, string? programmeName, string? schoolName, string? intakeCode, double cgpa, DateTime completionDate, string? serialNo)
        {
            var classification = HonoursClassification.Resolve(cgpa);
            return new Dictionary<string, string>
            {
                { "StudentName", studentName ?? "" },
                { "StudentNumber", studentNumber ?? "" },
                // "Qualification" mirrors the Doc's own "has been awarded {{Qualification}}" wording;
                // Programme.Name is kept alongside it since the rest of the codebase's Google Doc
                // templates (OfferLetter, Transcript, ...) all key off that same token name.
                { "Qualification", programmeName ?? "" },
                { "Programme.Name", programmeName ?? "" },
                { "School.Name", schoolName ?? "" },
                { "IntakeCode", intakeCode ?? "" },
                { "CGPA", cgpa.ToString("0.00") },
                { "Classification", classification },
                { "HonoursSuffix", HonoursClassification.ToSuffix(classification) },
                // completionDate is Enrollment.GraduatedDate (set on the Enrollment Edit page once
                // Status = Graduated). Month + year only, taking the 1st of the month AFTER it - a
                // completion date is a semester-level concept, not a specific day, and
                // results/graduation are only finalized the month after Graduated Month Year.
                { "CompletionDate", new DateTime(completionDate.Year, completionDate.Month, 1).AddMonths(1).ToString("dd MMMM yyyy").ToUpper() },
                // Signature-block date, same 1st-of-next-month value as CompletionDate above.
                { "RegistrarDate", "DATE: " + new DateTime(completionDate.Year, completionDate.Month, 1).AddMonths(1).ToString("dd MMMM yyyy").ToUpper() },
                { "GenerateDate", DateTime.UtcNow.AddHours(8).ToString("dd MMMM yyyy") },
                // Typed in manually on the Enrollment Edit page once Status = Graduated (see
                // EnrollmentUpsert.razor) - this is a read-only lookup, never allocated here.
                { "SerialNo", serialNo ?? "" },
            };
        }

        public async Task<byte[]> BuildFinalCertificatePdfAsync(string googleDocTemplateUrl, Dictionary<string, string> placeholders)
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
