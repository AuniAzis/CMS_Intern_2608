namespace CMSWeb_Server.Service
{
    /// <summary>
    /// Runtime-toggleable email test mode. When Enabled, every email sent through
    /// EmailSender.SendEmailAsync is redirected to TestRecipientEmail instead of the
    /// real recipients (original To/CC are noted in the subject).
    /// Seeded from appsettings "EmailTestMode" on startup; changes made in the admin UI
    /// apply immediately but reset to the appsettings values on app restart.
    /// </summary>
    public class EmailTestModeService
    {
        public bool Enabled { get; set; }
        public string TestRecipientEmail { get; set; }

        public EmailTestModeService(IConfiguration config)
        {
            Enabled = config.GetValue<bool>("EmailTestMode:Enabled");
            TestRecipientEmail = config["EmailTestMode:TestRecipientEmail"] ?? "";
        }
    }
}
