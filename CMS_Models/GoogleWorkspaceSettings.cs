namespace CMS_Models
{
    public class GoogleWorkspaceSettings
    {
        // OAuth 2.0 client credentials for a "Desktop app" OAuth Client ID created in Google Cloud
        // Console (APIs & Services > Credentials). Not secret on their own, but kept alongside
        // RefreshToken for convenience.
        public string ClientId { get; set; } = "";
        public string ClientSecret { get; set; } = "";

        // Long-lived refresh token obtained once via a one-time interactive OAuth consent flow (a real
        // person signs into their Google account and grants Docs+Drive access) - see the one-time
        // console tool used to generate it. Files created via the Docs/Drive API (template copies) are
        // then owned by that real person's account, so they draw from that person's normal Drive
        // storage quota instead of a service account's (which is zero by default). Sensitive - set via
        // the "GoogleWorkspace__RefreshToken" Azure App Service Application Setting in production, or
        // `dotnet user-secrets set "GoogleWorkspace:RefreshToken" "..."` locally. Do not paste the real
        // value into appsettings.json / appsettings.Development.json - both are committed to this repo.
        public string RefreshToken { get; set; } = "";
    }
}
