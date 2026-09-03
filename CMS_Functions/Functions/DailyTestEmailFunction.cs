using CMSWeb_Server.Service.IService;
using Microsoft.Azure.WebJobs;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace CMS_Functions.Functions
{
    /// <summary>
    /// Sends a simple test email every working day (Monday-Friday) at 4:30 PM Malaysia Time (UTC+8).
    /// Cron below is in UTC (Azure Functions default). 16:30 MYT == 08:30 UTC.
    /// Schedule: 0 30 8 * * 1-5
    /// </summary>
    public class DailyTestEmailFunction
    {
        private readonly IExtendedEmailSender _emailSender;
        private const string RecipientEmail = "nurul-auni.azis@vitrox.edu.my"; // hard-coded

        public DailyTestEmailFunction(IExtendedEmailSender emailSender)
        {
            _emailSender = emailSender ?? throw new ArgumentNullException(nameof(emailSender));
        }

        [FunctionName("DailyTestEmailFunction")]
        public async Task Run([TimerTrigger("0 30 23 * * 0-4")] TimerInfo timer, ILogger log)
        {
            var nowMyT = DateTime.UtcNow.AddHours(8);
            log.LogInformation("DailyTestEmailFunction triggered at MYT {Time:yyyy-MM-dd HH:mm:ss}", nowMyT);

            try
            {
                var subject = "[CMS] Daily Test Email (" + nowMyT.ToString("dd MMM yyyy HH:mm") + " MYT)";
                var html =
                    "<p>This is an automated test email sent at 7:30 AM Malaysia Time on a working day.</p>" +
                    $"<p>Timestamp (UTC): {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}<br/>" +
                    $"Timestamp (MYT): {nowMyT:yyyy-MM-dd HH:mm:ss}</p>" +
                    "<p>If you receive this, the DailyTestEmailFunction is running correctly.</p>" +
                    "<p><i>Do not reply.</i></p>";

                await _emailSender.SendEmailAsync(RecipientEmail, subject, html);
                log.LogInformation("Daily test email sent successfully to {Recipient}", RecipientEmail);
            }
            catch (Exception ex)
            {
                log.LogError(ex, "Failed to send daily test email: {Message}", ex.Message);
                throw;
            }
        }
    }
}
