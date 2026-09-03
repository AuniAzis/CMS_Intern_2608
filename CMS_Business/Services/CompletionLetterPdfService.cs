using CMS_Business.Repository.IRepository;
using Google;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS_Business.Services
{
    public interface ICompletionLetterPdfService
    {
        Task<string> ResolveTemplateUrlAsync();
        Dictionary<string, string> BuildPlaceholders(
            string studentName, string studentNumber, string? nric, string? passport,
            string? programmeName, string? modeOfStudy, string? intakeName, int totalCreditHours,
            DateTime completionDate, string? registrarName, string? registrarTitle, string? gender);
        Task<byte[]> BuildCompletionLetterPdfAsync(string googleDocTemplateUrl, Dictionary<string, string> placeholders);
    }

    // Pronoun set derived from Student.Gender ("M"/"F", see StudentUpsert.razor's GenderList) - falls
    // back to singular "they/them/their" when Gender is blank or unrecognized, same as this codebase's
    // own convention of defaulting to they/them rather than guessing.
    public static class PronounSet
    {
        public static (string Subject, string Possessive, string Object) Resolve(string? gender) => gender?.Trim().ToUpperInvariant() switch
        {
            "F" => ("She", "Her", "Her"),
            "M" => ("He", "His", "Him"),
            _ => ("They", "Their", "Them")
        };
    }

    // Single Google Doc template (unlike FinalCertificatePdfService's old/new logo pair) - mirrors the
    // same GoogleWorkspaceService fill/export pipeline.
    public class CompletionLetterPdfService : ICompletionLetterPdfService
    {
        private const string TemplateKey = "CompletionLetter";

        private readonly IDocumentTemplateRepository _documentTemplateRepository;
        private readonly IGoogleWorkspaceService _googleWorkspaceService;

        public CompletionLetterPdfService(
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

        public Dictionary<string, string> BuildPlaceholders(
            string studentName, string studentNumber, string? nric, string? passport,
            string? programmeName, string? modeOfStudy, string? intakeName, int totalCreditHours,
            DateTime completionDate, string? registrarName, string? registrarTitle, string? gender)
        {
            var (subject, possessive, obj) = PronounSet.Resolve(gender);

            return new Dictionary<string, string>
            {
                { "StudentName", studentName ?? "" },
                { "StudentNumber", studentNumber ?? "" },
                { "NRIC", nric ?? "" },
                { "Passport", passport ?? "" },
                { "Qualification", programmeName ?? "" },
                { "Programme.Name", programmeName ?? "" },
                { "ModeOfStudy", modeOfStudy ?? "" },
                { "IntakeName", intakeName ?? "" },
                { "TotalCredit", totalCreditHours.ToString() },
                // Plain month + year of Enrollment.GraduatedDate itself - e.g. the specimen wording
                // "...has completed her studies in May 2026" - not rolled forward like
                // FinalCertificatePdfService's own CompletionDate token, which serves a different phrase.
                { "CompletionDate", completionDate.ToString("MMMM yyyy") },
                // Letter issue date - when it was actually generated/printed, not the completion date.
                { "GenerateDate", DateTime.UtcNow.AddHours(8).ToString("dd MMMM yyyy") },
                { "RegistrarName", (registrarName ?? "").ToUpper() },
                { "RegistrarTitle", (registrarTitle ?? "").ToUpper() },
                // Google Docs text replacement is case-sensitive (see GoogleWorkspaceService's
                // MatchCase = true), so both a sentence-initial capitalized form and a lowercase
                // mid-sentence form are provided for each of the three pronoun cases.
                { "Subject", subject },
                { "subject", subject.ToLowerInvariant() },
                { "Possessive", possessive },
                { "possessive", possessive.ToLowerInvariant() },
                { "Object", obj },
                { "object", obj.ToLowerInvariant() },
            };
        }

        public async Task<byte[]> BuildCompletionLetterPdfAsync(string googleDocTemplateUrl, Dictionary<string, string> placeholders)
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
