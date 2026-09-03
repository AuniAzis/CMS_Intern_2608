using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using CMS_Models;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Auth.OAuth2.Flows;
using Google.Apis.Auth.OAuth2.Responses;
using Google.Apis.Docs.v1;
using Google.Apis.Docs.v1.Data;
using Google.Apis.Download;
using Google.Apis.Drive.v3;
using Google.Apis.Services;
using Google.Apis.Util.Store;
using Microsoft.Extensions.Options;

namespace CMS_Business.Services
{
    // Low-level Google Workspace (Docs + Drive API) primitives, shared by any feature that needs to
    // fill a Google Doc template with data and export a PDF using Google's own renderer - instead of
    // downloading the docx and rendering it ourselves with Syncfusion, which doesn't reliably embed
    // fonts on Azure App Service for Linux. Used by OfferLetterService (simple case: one
    // ReplaceAllText per placeholder via FillTemplateAndExportPdfAsync). The Transcript feature
    // (complex case - dynamic per-semester tables, watermark image editing) uses the raw
    // GetDocumentAsync/BatchUpdateAsync primitives directly instead of the convenience helper.
    public interface IGoogleWorkspaceService
    {
        string? ExtractFileIdFromUrl(string googleDriveOrDocsUrl);

        Task<string> CopyFileAsync(string fileId, string? copyName = null, CancellationToken cancellationToken = default);

        Task<byte[]> ExportFileAsync(string fileId, string mimeType = "application/pdf", CancellationToken cancellationToken = default);

        Task DeleteFileAsync(string fileId, CancellationToken cancellationToken = default);

        Task<Document> GetDocumentAsync(string documentId, CancellationToken cancellationToken = default);

        Task<BatchUpdateDocumentResponse> BatchUpdateAsync(string documentId, IList<Request> requests, CancellationToken cancellationToken = default);

        // Composed helper for the simple "fill flat placeholders, export PDF" flow: copies the
        // template, runs one ReplaceAllTextRequest per placeholder, exports the copy as PDF, deletes
        // the copy. Only handles literal {{Key}} substitution - features needing richer formatting
        // (dynamic tables, image replacement) should call the primitives above directly instead.
        Task<byte[]> FillTemplateAndExportPdfAsync(string templateFileId, IDictionary<string, string> placeholders, CancellationToken cancellationToken = default);
    }

    public class GoogleWorkspaceService : IGoogleWorkspaceService, IDisposable
    {
        private readonly GoogleWorkspaceSettings _settings;
        private readonly Lazy<UserCredential> _credential;
        private readonly Lazy<DriveService> _drive;
        private readonly Lazy<DocsService> _docs;
        private readonly HttpClient _httpClient = new HttpClient();

        public GoogleWorkspaceService(IOptions<GoogleWorkspaceSettings> options)
        {
            _settings = options.Value;
            // Lazy: an unrelated call (e.g. OfferLetterService.ResolveFilenamePrefix) must never fail
            // just because this service got constructed - the credential is only built on first real use.
            _credential = new Lazy<UserCredential>(BuildCredential);
            _drive = new Lazy<DriveService>(() => new DriveService(BuildInitializer()));
            _docs = new Lazy<DocsService>(() => new DocsService(BuildInitializer()));
        }

        private UserCredential BuildCredential()
        {
            if (string.IsNullOrWhiteSpace(_settings.ClientId) || string.IsNullOrWhiteSpace(_settings.ClientSecret)
                || string.IsNullOrWhiteSpace(_settings.RefreshToken))
            {
                throw new InvalidOperationException(
                    "GoogleWorkspace OAuth credentials are not configured. Set " +
                    "\"GoogleWorkspace__ClientId\", \"GoogleWorkspace__ClientSecret\" and " +
                    "\"GoogleWorkspace__RefreshToken\" as Azure App Service Application Settings in " +
                    "production (or via `dotnet user-secrets` locally) - see the one-time OAuth consent " +
                    "tool used to obtain the refresh token.");
            }

            // A real person's Google account authorizes this once (one-time interactive OAuth consent);
            // from then on the stored refresh token is exchanged for fresh access tokens automatically.
            // Files created via the Docs/Drive API are owned by that person, drawing from their normal
            // Drive storage quota - unlike a bare service account, which has zero quota of its own.
            var flow = new GoogleAuthorizationCodeFlow(new GoogleAuthorizationCodeFlow.Initializer
            {
                ClientSecrets = new ClientSecrets { ClientId = _settings.ClientId, ClientSecret = _settings.ClientSecret },
                Scopes = new[] { DocsService.Scope.Documents, DriveService.Scope.Drive },
                DataStore = new NullDataStore(), // nothing to persist - the durable refresh token lives in config
            });

            var token = new TokenResponse { RefreshToken = _settings.RefreshToken };
            return new UserCredential(flow, "cms-pdf-generation", token);
        }

        private BaseClientService.Initializer BuildInitializer()
        {
            return new BaseClientService.Initializer
            {
                HttpClientInitializer = _credential.Value,
                ApplicationName = "CMS-0-1 PDF Generation",
            };
        }

        public string? ExtractFileIdFromUrl(string googleDriveOrDocsUrl)
        {
            if (string.IsNullOrWhiteSpace(googleDriveOrDocsUrl)) return null;
            try
            {
                var uri = new Uri(googleDriveOrDocsUrl.Trim());
                var segments = uri.AbsolutePath.Split('/', StringSplitOptions.RemoveEmptyEntries);
                int dIndex = Array.IndexOf(segments, "d");
                if (dIndex >= 0 && dIndex + 1 < segments.Length)
                {
                    return segments[dIndex + 1];
                }
            }
            catch { }
            return null;
        }

        public async Task<string> CopyFileAsync(string fileId, string? copyName = null, CancellationToken cancellationToken = default)
        {
            var metadata = new Google.Apis.Drive.v3.Data.File
            {
                Name = copyName ?? $"tmp-copy-{Guid.NewGuid():N}",
            };

            var request = _drive.Value.Files.Copy(metadata, fileId);
            request.Fields = "id";
            var copy = await request.ExecuteAsync(cancellationToken);
            return copy.Id;
        }

        public async Task<byte[]> ExportFileAsync(string fileId, string mimeType = "application/pdf", CancellationToken cancellationToken = default)
        {
            // The Drive Files.export endpoint has a known bug (Google Issue Tracker #379170478):
            // for any document using the newer "Tabs" feature - even a single, default-named tab -
            // it prepends an extra page showing the tab's name before the real content. The Docs
            // UI's own "File > Download > PDF" doesn't do this. This tab-scoped export URL (used by
            // Docs UI internally) avoids the bug; Files.export is kept for non-PDF mime types.
            if (mimeType == "application/pdf")
            {
                var accessToken = await _credential.Value.GetAccessTokenForRequestAsync(null, cancellationToken);
                var url = $"https://docs.google.com/document/u/0/export?format=pdf&id={fileId}&tab=t.0";
                using var pdfRequest = new HttpRequestMessage(HttpMethod.Get, url);
                pdfRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                using var response = await _httpClient.SendAsync(pdfRequest, cancellationToken);
                if (!response.IsSuccessStatusCode)
                {
                    throw new InvalidOperationException(
                        $"Failed to export Drive file {fileId} as PDF (HTTP {(int)response.StatusCode}).");
                }
                return await response.Content.ReadAsByteArrayAsync(cancellationToken);
            }

            var request = _drive.Value.Files.Export(fileId, mimeType);
            using var stream = new MemoryStream();
            var progress = await request.DownloadAsync(stream, cancellationToken);
            if (progress.Status == DownloadStatus.Failed)
            {
                throw progress.Exception ?? new InvalidOperationException($"Failed to export Drive file {fileId} as {mimeType}.");
            }
            return stream.ToArray();
        }

        public async Task DeleteFileAsync(string fileId, CancellationToken cancellationToken = default)
        {
            await _drive.Value.Files.Delete(fileId).ExecuteAsync(cancellationToken);
        }

        public async Task<Document> GetDocumentAsync(string documentId, CancellationToken cancellationToken = default)
        {
            return await _docs.Value.Documents.Get(documentId).ExecuteAsync(cancellationToken);
        }

        public async Task<BatchUpdateDocumentResponse> BatchUpdateAsync(string documentId, IList<Request> requests, CancellationToken cancellationToken = default)
        {
            var body = new BatchUpdateDocumentRequest { Requests = requests };
            return await _docs.Value.Documents.BatchUpdate(body, documentId).ExecuteAsync(cancellationToken);
        }

        public async Task<byte[]> FillTemplateAndExportPdfAsync(string templateFileId, IDictionary<string, string> placeholders, CancellationToken cancellationToken = default)
        {
            var copyId = await CopyFileAsync(templateFileId, cancellationToken: cancellationToken);
            try
            {
                if (placeholders != null && placeholders.Count > 0)
                {
                    var requests = placeholders.Select(kvp => new Request
                    {
                        ReplaceAllText = new ReplaceAllTextRequest
                        {
                            ContainsText = new SubstringMatchCriteria { Text = "{{" + kvp.Key + "}}", MatchCase = true },
                            ReplaceText = kvp.Value ?? string.Empty,
                        }
                    }).ToList<Request>();

                    await BatchUpdateAsync(copyId, requests, cancellationToken);
                }

                return await ExportFileAsync(copyId, "application/pdf", cancellationToken);
            }
            finally
            {
                try { await DeleteFileAsync(copyId, cancellationToken); }
                catch { /* best-effort cleanup; don't let a delete failure mask the real result/exception above */ }
            }
        }

        public void Dispose()
        {
            if (_drive.IsValueCreated) _drive.Value.Dispose();
            if (_docs.IsValueCreated) _docs.Value.Dispose();
            _httpClient.Dispose();
        }
    }
}
