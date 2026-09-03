using CMS_Business.Repository.IRepository;
using CMS_Models;
using CMSWeb_Server.Service.IService;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Identity.UI.Services;
using MimeKit;
using SendGrid;
using SendGrid.Helpers.Mail;
using System.Threading.Tasks;
using MailKit.Security;
using DocumentFormat.OpenXml.Spreadsheet;
using Syncfusion.Pdf.Graphics;
using Syncfusion.Pdf;
using Syncfusion.Drawing;
using Syncfusion.Pdf.Grid;
using CMS_DataAccess;
using Microsoft.Extensions.Azure;
using System.Linq; // added

namespace CMSWeb_Server.Helper
{
    public class EmailSender : IExtendedEmailSender
    {
        private readonly IUserRepository _userRepository;
        private readonly IConfiguration _config;
        private readonly CMSWeb_Server.Service.EmailTestModeService _emailTestMode;

        List<Attachment> attachments = null;

        public string SendGridSecret { get; set; }
        public string SendGridFromEmail { get; set; }
        public string SendGridFromName { get; set; }

        private const string SmtpHost = "smtp.gmail.com";
        private const int SmtpPort = 587;
        private const SecureSocketOptions SmtpSecurity = SecureSocketOptions.StartTls;
        private const string SmtpUser = "no-reply@vitrox.edu.my";
        // private const string SmtpPass = "czguxzhhzmirshkn";
        private const string SmtpPass = "grytgdceovlksbhw"; //11/8/2026

        

        public EmailSender(IConfiguration config, IUserRepository userRepository, CMSWeb_Server.Service.EmailTestModeService emailTestMode)
        {
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
            _config = config ?? throw new ArgumentNullException(nameof(config));
            _emailTestMode = emailTestMode;

            SendGridSecret = config["SendGrid:SecretKey"];
            SendGridFromEmail = config["SendGrid:SendFromEmail"];
            SendGridFromName = config["SendGrid:SendFromName"];
        }

        /// <summary>
        /// Creates a new SmtpClient with SSL certificate validation callback to prevent SSL handshake errors.
        /// </summary>
        private SmtpClient CreateSmtpClient()
        {
            var client = new SmtpClient();
            client.ServerCertificateValidationCallback = (s, c, h, e) => true;
            return client;
        }

        /// <summary>
        /// When Email Test Mode is enabled (Admin > Email Test Mode), redirects every recipient -
        /// To and CC alike - to the single configured test address, and folds the original
        /// recipients into the subject line. Every method on this class that actually sends mail
        /// must call this before building the message, so the admin toggle is a real guarantee
        /// and not something each new send method has to remember to re-implement.
        /// </summary>
        private string ApplyEmailTestMode(string subject, ref List<string> toList, ref List<string> ccList)
        {
            if (_emailTestMode == null || !_emailTestMode.Enabled || string.IsNullOrWhiteSpace(_emailTestMode.TestRecipientEmail))
            {
                return subject;
            }

            var originalTo = string.Join(", ", toList ?? new List<string>());
            var originalCc = ccList != null && ccList.Count > 0 ? string.Join(", ", ccList) : null;
            subject = $"[TEST] {subject} (Original To: {originalTo}" + (originalCc == null ? "" : $", CC: {originalCc}") + ")";
            toList = new List<string> { _emailTestMode.TestRecipientEmail };
            ccList = new List<string>();
            return subject;
        }

        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            await SendEmailAsync(email, subject, htmlMessage, null);
        }

        public async Task SendEmailAsync(string email, string subject, string htmlMessage, string ccEmail = null)
        {
            try
            {
                var toList = new List<string> { email };
                var ccList = string.IsNullOrWhiteSpace(ccEmail) ? new List<string>() : new List<string> { ccEmail };
                subject = ApplyEmailTestMode(subject, ref toList, ref ccList);
                email = string.Join(",", toList);
                ccEmail = ccList.Count > 0 ? string.Join(",", ccList) : null;

                //var client = new SendGridClient(SendGridSecret);
                //var from = new EmailAddress(SendGridFromEmail, SendGridFromName);
                //var to = new EmailAddress(email);
                //var msg = MailHelper.CreateSingleEmail(from, to, subject, "", htmlMessage);
                //await client.SendEmailAsync(msg);

                // Using mailkit and mimekit ----------------------------------
                var emailToSend = new MimeMessage();
                //emailToSend.From.Add(MailboxAddress.Parse("no-reply@vitrox.edu.my"));
                emailToSend.From.Add(new MailboxAddress("ViTrox College", "no-reply@vitrox.edu.my"));
                //emailToSend.To.Add(MailboxAddress.Parse(email));

                // Handle multiple "To" addresses
                foreach (var addr in email.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    emailToSend.To.Add(MailboxAddress.Parse(addr.Trim()));
                }

                if (!string.IsNullOrEmpty(ccEmail))
                {
                    emailToSend.Cc.Add(MailboxAddress.Parse(ccEmail));
                }

                emailToSend.Subject = subject;
                emailToSend.Body = new TextPart(MimeKit.Text.TextFormat.Html) { Text = htmlMessage };

                //send email
                using var emailClient = CreateSmtpClient();
                emailClient.Connect(SmtpHost, SmtpPort, SmtpSecurity);
                emailClient.Authenticate(SmtpUser, SmtpPass);
                //emailClient.Connect("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls);
                //emailClient.Authenticate("no-reply@vitrox.edu.my", "czguxzhhzmirshkn");  // use app passkey, not password   go here : https://myaccount.google.com/apppasswords
                //emailClient.Authenticate("no-reply@vitrox.edu.my", "pslzskodhygyeupr");  // use app passkey, not password   go here : https://myaccount.google.com/apppasswords 13/2/26
                //emailClient.Authenticate("no-reply@vitrox.edu.my", "pslzskodhygyeupr");  // use app passkey, not password   go here : https://myaccount.google.com/apppasswords 13/2/26
                //emailClient.Authenticate("no-reply@vitrox.edu.my", "cthbqmxdvsphlrra");  // use app passkey, not password   go here : https://myaccount.google.com/apppasswords 7/8/25
                //emailClient.Authenticate("no-reply@vitrox.edu.my", "zgiivzaemeoxxmoj");  // use app passkey, not password   go here : https://myaccount.google.com/apppasswords 14/1/25
                //emailClient.Authenticate("no-reply@vitrox.edu.my", "oqqfbysaxamsvttv");  // use app passkey, not password   go here : https://myaccount.google.com/apppasswords
                //emailClient.Authenticate("no-reply@vitrox.edu.my", "sjinsxblztdbchlv");  // use app passkey, not password   go here : https://myaccount.google.com/apppasswords
                //emailClient.Authenticate("no-reply@vitrox.edu.my", "jngqxnnwhkqrlobh");
                //emailClient.Authenticate("no-reply@vitrox.edu.my", "fezynnvwbgohhmsb");
                //emailClient.Authenticate("no-reply@vitrox.edu.my", "cctbccfyawbdkkah");
                //emailClient.Authenticate("no-reply@vitrox.edu.my", "Vitrox@c@demy88");
                emailClient.Send(emailToSend);
                emailClient.Disconnect(true);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to send email to {email}: {ex.Message}", ex);
            }
        }

        public async Task SendEmailAsync_multiThread(string email, string subject, string htmlMessage)
        {
            try
            {
                var toList = new List<string> { email };
                var ccList = new List<string>();
                subject = ApplyEmailTestMode(subject, ref toList, ref ccList);

                var emailToSend = new MimeMessage();
                emailToSend.From.Add(new MailboxAddress("ViTrox College", "no-reply@vitrox.edu.my"));

                //emailToSend.From.Add(new MailboxAddress(SendGridFromName, SendGridFromEmail));
                foreach (var addr in toList)
                {
                    emailToSend.To.Add(MailboxAddress.Parse(addr));
                }

                emailToSend.Subject = subject;
                emailToSend.Body = new TextPart(MimeKit.Text.TextFormat.Html) { Text = htmlMessage };

                using var emailClient = CreateSmtpClient();
                await emailClient.ConnectAsync(SmtpHost, SmtpPort, SmtpSecurity);
                

                await emailClient.AuthenticateAsync(SmtpUser, SmtpPass); // use app passkey, not password   go here : https://myaccount.google.com/apppasswords
                //await emailClient.AuthenticateAsync("no-reply@vitrox.edu.my", "cthbqmxdvsphlrra"); // use app passkey, not password   go here : https://myaccount.google.com/apppasswords 7/8/25
                //await emailClient.AuthenticateAsync("no-reply@vitrox.edu.my", "zgiivzaemeoxxmoj"); // use app passkey, not password   go here : https://myaccount.google.com/apppasswords 14/1/25
                //await emailClient.AuthenticateAsync("no-reply@vitrox.edu.my", "oqqfbysaxamsvttv"); // use app passkey, not password   go here : https://myaccount.google.com/apppasswords
                //await emailClient.AuthenticateAsync("no-reply@vitrox.edu.my", "sjinsxblztdbchlv"); // use app passkey, not password   go here : https://myaccount.google.com/apppasswords
                await emailClient.SendAsync(emailToSend);
                await emailClient.DisconnectAsync(true);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to send email to {email}: {ex.Message}", ex);
            }
        }

        public async Task SendBulkEmailsAsync(List<string> emails, string subject, string htmlMessage)
        {
            try
            {
                if (_emailTestMode != null && _emailTestMode.Enabled && !string.IsNullOrWhiteSpace(_emailTestMode.TestRecipientEmail))
                {
                    // Redirect the whole batch to a single send instead of one email per original
                    // recipient - sending N identical copies to the same test address is just noise.
                    subject = $"[TEST] {subject} (Original To: {emails.Count} recipient(s): {string.Join(", ", emails)})";
                    emails = new List<string> { _emailTestMode.TestRecipientEmail };
                }

                using var emailClient = CreateSmtpClient();
                emailClient.Connect(SmtpHost, SmtpPort, SmtpSecurity);
                emailClient.Authenticate(SmtpUser, SmtpPass); //13/2/26
                //emailClient.Authenticate("no-reply@vitrox.edu.my", "cthbqmxdvsphlrra"); //7/8/25
                //emailClient.Authenticate("no-reply@vitrox.edu.my", "zgiivzaemeoxxmoj"); //14/1/25
                //emailClient.Authenticate("no-reply@vitrox.edu.my", "fezynnvwbgohhmsb");

                int emailCount = 0; // Counter to track the number of emails sent

                foreach (var email in emails)
                {
                    var emailToSend = new MimeMessage();
                    emailToSend.From.Add(new MailboxAddress("ViTrox College", "no-reply@vitrox.edu.my"));
                    emailToSend.To.Add(MailboxAddress.Parse(email));
                    emailToSend.Subject = subject;
                    emailToSend.Body = new TextPart(MimeKit.Text.TextFormat.Html) { Text = htmlMessage };

                    emailClient.Send(emailToSend);

                    emailCount++;

                    // Rate limiting: Pause after sending a certain number of emails to avoid hitting Gmail's limits
                    if (emailCount % 50 == 0) // Adjust this number based on your needs
                    {
                        await Task.Delay(TimeSpan.FromMinutes(1)); // Pause for 1 minute after sending 50 emails
                    }
                }

                emailClient.Disconnect(true);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task SendEmailAsync_multiThreadPDF(string email, string subject, string htmlMessage, List<Attachment> attachments = null)
        {
            try
            {
                var toList = new List<string> { email };
                var ccList = new List<string>();
                subject = ApplyEmailTestMode(subject, ref toList, ref ccList);

                var emailToSend = new MimeMessage();
                emailToSend.From.Add(new MailboxAddress("ViTrox College", "no-reply@vitrox.edu.my"));

                //emailToSend.From.Add(new MailboxAddress(SendGridFromName, SendGridFromEmail));
                foreach (var addr in toList)
                {
                    emailToSend.To.Add(MailboxAddress.Parse(addr));
                }

                emailToSend.Subject = subject;
                emailToSend.Body = new TextPart(MimeKit.Text.TextFormat.Html) { Text = htmlMessage };

                using var emailClient = CreateSmtpClient();
                await emailClient.ConnectAsync(SmtpHost, SmtpPort, SmtpSecurity);

                await emailClient.AuthenticateAsync(SmtpUser, SmtpPass); // use app passkey, not password   go here : https://myaccount.google.com/apppasswords
                //await emailClient.AuthenticateAsync("no-reply@vitrox.edu.my", "cthbqmxdvsphlrra"); // use app passkey, not password   go here : https://myaccount.google.com/apppasswords 7/8/25
                //await emailClient.AuthenticateAsync("no-reply@vitrox.edu.my", "zgiivzaemeoxxmoj"); // use app passkey, not password   go here : https://myaccount.google.com/apppasswords 14/1/25
                //await emailClient.AuthenticateAsync("no-reply@vitrox.edu.my", "oqqfbysaxamsvttv"); // use app passkey, not password   go here : https://myaccount.google.com/apppasswords
                //await emailClient.AuthenticateAsync("no-reply@vitrox.edu.my", "sjinsxblztdbchlv"); // use app passkey, not password   go here : https://myaccount.google.com/apppasswords
                await emailClient.SendAsync(emailToSend);
                await emailClient.DisconnectAsync(true);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to send email to {email}: {ex.Message}", ex);
            }
        }


        public async Task SendEmailCCAsync(string emailRecipient, string emailCC, string subject, string htmlMessage)
        {
            try
            {
                var toList = new List<string> { emailRecipient };
                var ccList = string.IsNullOrWhiteSpace(emailCC) ? new List<string>() : new List<string> { emailCC };
                subject = ApplyEmailTestMode(subject, ref toList, ref ccList);

                // Using mailkit and mimekit ----------------------------------
                var emailToSend = new MimeMessage();
                emailToSend.From.Add(new MailboxAddress("ViTrox College", "no-reply@vitrox.edu.my"));
                foreach (var addr in toList)
                {
                    emailToSend.To.Add(MailboxAddress.Parse(addr));
                }
                foreach (var addr in ccList)
                {
                    emailToSend.Cc.Add(MailboxAddress.Parse(addr));
                }
                emailToSend.Subject = subject;
                emailToSend.Body = new TextPart(MimeKit.Text.TextFormat.Html) { Text = htmlMessage };

                //send email
                using var emailClient = CreateSmtpClient();
                emailClient.Connect(SmtpHost, SmtpPort, SmtpSecurity);

                emailClient.Authenticate(SmtpUser, SmtpPass); //13/2/26
                //emailClient.Authenticate("no-reply@vitrox.edu.my", "cthbqmxdvsphlrra"); //7/8/25
                //emailClient.Authenticate("no-reply@vitrox.edu.my", "zgiivzaemeoxxmoj"); //14/1/25
                //emailClient.Authenticate("no-reply@vitrox.edu.my", "sjinsxblztdbchlv");
                //emailClient.Authenticate("no-reply@vitrox.edu.my", "fezynnvwbgohhmsb");
                //emailClient.Authenticate("no-reply@vitrox.edu.my", "cctbccfyawbdkkah");
                //emailClient.Authenticate("no-reply@vitrox.edu.my", "Vitrox@c@demy88");
                emailClient.Send(emailToSend);
                emailClient.Disconnect(true);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



        #region Ticketing
        public string CMSTicketLink_Admin = "https://vacms.azurewebsites.net/tktticketadminlist";
        /// <summary>
        /// Uses reminder level.
        /// Returns bool managerAlert_isSent for logging purpose.
        /// </summary>
        public async Task<bool> SendTicketReminderEmailAsync(TktTicketDTO ticket, int reminderLevel)
        {
            if (!ticket.AssignedToUserId.HasValue)
            {
                throw new InvalidOperationException($"Ticket {ticket.TktRefNum} does not have an assigned user.");
            }

            string assignedToEmail = await _userRepository.GetEmail(ticket.AssignedToUserId.Value);
            string createdDateFormatted = ticket.CreatedDate.HasValue ? ticket.CreatedDate.Value.ToString("dd MMM yy, hh:mm tt") : "N/A";

            if (string.IsNullOrEmpty(assignedToEmail))
            {
                throw new InvalidOperationException($"User with ID {ticket.AssignedToUserId.Value} does not have an email address.");
            }

            // Email subject
            string subject = $"[CMS Reminder]: Ticket #{ticket.TktRefNum} is overdue";

            // Reminder text and styling 
            string reminderText;
            string color;
            string fontSize;

            switch (reminderLevel)
            {
                case 1:
                    reminderText = "First";
                    color = "green";
                    fontSize = "16px"; 
                    break;
                case 2:
                    reminderText = "Second";
                    color = "blue";
                    fontSize = "18px"; 
                    break;
                case 3:
                    reminderText = "Final";
                    color = "red";
                    fontSize = "18px"; 
                    break;
                default:
                    reminderText = "";
                    color = "black";
                    fontSize = "16px";
                    break;
            }

            // Admin Email content
            string htmlMessage = $@"
            <html>
                <body>
                    <h3>Ticket Reminder - Level {reminderLevel}</h3>
                    <p style=""color:{color}; font-size:{fontSize};"">
                        This is the <b>{reminderText}</b> that a ticket assigned to you, <b>#{ticket.TktRefNum}</b>, is still unprocessed.
                    </p>
                    <p>Ticket Details:</p>
                    <ul>
                        <li>Subject: {ticket.Title}</li>
                        <li>Created Date: {createdDateFormatted}</li>
                        <li>Status: {ticket.Status}</li>
                    </ul>
                    <p>Please address this ticket as soon as possible at <a href='{CMSTicketLink_Admin}'>CMS portal</a>.</p>
            
                    <br><br><i>This is an auto-generated email. Please do not reply to this email.</i>
                </body>
            </html>";

            // Send email to admin
            await SendEmailAsync_multiThread(assignedToEmail, subject, htmlMessage);


            // Flag for logging
            bool managerAlert_isSent = false;

            // Level 3: Send Manager Alert
            if (reminderLevel == 3 && ticket.TktCategory != null && ticket.TktCategory.AspNetUserId_Manager.HasValue)
            {
                string assignedToName = await _userRepository.GetDerivedName(ticket.AssignedToUserId.Value);
                Guid managerId = ticket.TktCategory.AspNetUserId_Manager.Value;
                string managerEmail = await _userRepository.GetEmail(managerId); 

                // Manager Email Content
                if (!string.IsNullOrEmpty(managerEmail))
                {
                    string managerSubject = $"[CMS Alert]: Ticket #{ticket.TktRefNum} requires manager attention";
                    string managerHtmlMessage = $@"
                    <html>
                        <body>
                            <h3>Ticket Escalation - Ticket #{ticket.TktRefNum}</h3>
                            <p style=""color:red; font-size:18px;"">
                                The following ticket has been overdue for over 4 days and requires your attention:
                            </p>
                            <ul>
                                <li>Subject: {ticket.Title}</li>
                                <li>Created Date: {createdDateFormatted}</li>
                                <li>Status: {ticket.Status}</li>
                                <li>Assigned To: {assignedToName} | {assignedToEmail}</li>
                            </ul>
                            <p>Please address this ticket promptly at <a href='{CMSTicketLink_Admin}'>CMS portal</a>.</p>
                    
                            <br><br><i>This is an auto-generated email. Please do not reply to this email.</i>
                        </body>
                    </html>";

                    // Send email to manager
                    await SendEmailAsync_multiThread(managerEmail, managerSubject, managerHtmlMessage);

                    // Indicate that a manager alert was sent
                    managerAlert_isSent = true;
                }
            }

            // Return whether a manager alert was sent
            return managerAlert_isSent;
        }


        #endregion Ticketing


        #region Student Result
       
        /// <summary>
        /// Returns bool managerAlert_isSent for logging purpose.
        /// </summary>
        //public async Task<bool> SendStudentResultAsync(EnrollmentClassDTO enrollmentClass)
        
        public async Task SendPdfEmailAsync(StudentDTO student, byte[] pdfBytes, SemesterDTO semcurrent)
        {
            // 1. Generate PDF in memory
            //var pdfBytes = GeneratePdfBytes(student);

            // 2. Create email 

            //Test
            //string assignedToEmail = "nurul-auni.azis@vitrox.edu.my";
            //string ccEmail = "nurul-auni.azis@vitrox.com"; // Add your CC email here

            //real

            string assignedToEmail = student.VitroxEmail;
            Console.WriteLine(assignedToEmail);
            string ccEmail = "shao-wan.lee@vitrox.edu.my"; // Add your CC email here

            var toList = new List<string> { assignedToEmail };
            var ccList = new List<string> { ccEmail };
            var subject = ApplyEmailTestMode("Statement of Result " + semcurrent.Name + " semester", ref toList, ref ccList);

            var emailToSend = new MimeMessage();
            emailToSend.From.Add(new MailboxAddress("ViTrox College", "no-reply@vitrox.edu.my"));

            foreach (var addr in toList)
            {
                emailToSend.To.Add(MailboxAddress.Parse(addr));
            }
            foreach (var addr in ccList)
            {
                emailToSend.Cc.Add(MailboxAddress.Parse(addr));
            }

            //email.From.Add(MailboxAddress.Parse("your-email@domain.com"));
            //email.To.Add(MailboxAddress.Parse(assignedToEmail));
            emailToSend.Subject = subject;

            var builder = new BodyBuilder
            {
                HtmlBody = "<p>Dear Student</p>" +
                "<p>We hope this message finds you well.</p>" +
                "<p>We are pleased to inform you that the results for the " + semcurrent.Name + " semester are now available.</p>" +
                "<p>To access your results, please refer to the attached document, which serves as the official certification copy issued by the Registry-Exam Unit.</p>" +
                "<p>If you have not successfully passed a subject, we encourage you to consult your Head of Programme (HOP) promptly to discuss your study plan and explore the next steps.</p>" +
                "<p>Should you have any questions or require further clarification regarding your results, please do not hesitate to contact us.</p>" +
                "<p><b>Importance Notice: </b> <br> The result appeal application is open until <b> " + semcurrent.ResultAppealDate.ToString("dd MMM yyyy") + "</b>.</p>" +
                "<p>Thank you, and we wish you continued success in your academic journey.</p>"
            };

            // 3. Add PDF as attachment
            builder.Attachments.Add(student.FormalName + "_" + semcurrent.Name + ".pdf", pdfBytes, new ContentType("application", "pdf"));
            emailToSend.Body = builder.ToMessageBody();

            // 4. Send email
            using var smtp = CreateSmtpClient();
            await smtp.ConnectAsync(SmtpHost, SmtpPort, SmtpSecurity);
            //await smtp.AuthenticateAsync("your-email@domain.com", "your-app-password");
            //await smtp.AuthenticateAsync("no-reply@vitrox.edu.my", "zgiivzaemeoxxmoj"); //14/1/25
            //await smtp.AuthenticateAsync("no-reply@vitrox.edu.my", "cthbqmxdvsphlrra"); //7/8/25
            await smtp.AuthenticateAsync(SmtpUser, SmtpPass);

            await smtp.SendAsync(emailToSend);
            await smtp.DisconnectAsync(true);
        }

        public async Task<EmailSendResult> SendAttendanceLetterPdfAsync(IEnumerable<string> recipients, string subject, string htmlBody, byte[] pdfBytes, string attachmentFileName, IEnumerable<string>? ccRecipients = null)
        {
            var result = new EmailSendResult();
            var targetList = recipients.Where(r => !string.IsNullOrWhiteSpace(r)).Distinct().ToList();
            
            if (!targetList.Any())
            {
                result.Success = false;
                result.ErrorMessage = "No recipients provided.";
                return result;
            }

            // First, validate all emails before attempting to send
            foreach (var addr in targetList)
            {
                var trimmedAddr = addr.Trim();
                if (MailboxAddress.TryParse(trimmedAddr, out _) && IsValidEmailFormat(trimmedAddr))
                {
                    result.ValidEmails.Add(trimmedAddr);
                }
                else
                {
                    result.InvalidEmails.Add(trimmedAddr);
                }
            }

            // Also validate CC emails
            if (ccRecipients != null)
            {
                foreach (var cc in ccRecipients.Where(c => !string.IsNullOrWhiteSpace(c)).Distinct())
                {
                    var trimmedCc = cc.Trim();
                    if (!MailboxAddress.TryParse(trimmedCc, out _) || !IsValidEmailFormat(trimmedCc))
                    {
                        result.InvalidEmails.Add(trimmedCc);
                    }
                }
            }

            // If there are ANY invalid emails, do not send
            if (result.InvalidEmails.Any())
            {
                result.Success = false;
                result.ErrorMessage = "Cannot send email due to invalid email addresses.";
                return result;
            }

            // If no valid recipients, return error
            if (!result.ValidEmails.Any())
            {
                result.Success = false;
                result.ErrorMessage = "No valid email addresses found.";
                return result;
            }

            // Build the email. result.ValidEmails/InvalidEmails above stay as the real, original
            // recipients so the caller's validation report is accurate - only the actual send
            // target is redirected when test mode is on.
            var toListForSend = new List<string>(result.ValidEmails);
            var ccListForSend = ccRecipients?.Where(c => !string.IsNullOrWhiteSpace(c)).Distinct()
                .Select(c => c.Trim())
                .Where(c => MailboxAddress.TryParse(c, out _) && IsValidEmailFormat(c))
                .ToList() ?? new List<string>();
            subject = ApplyEmailTestMode(subject, ref toListForSend, ref ccListForSend);

            var emailToSend = new MimeMessage();
            emailToSend.From.Add(new MailboxAddress("ViTrox College", "no-reply@vitrox.edu.my"));

            foreach (var addr in toListForSend)
            {
                emailToSend.To.Add(MailboxAddress.Parse(addr));
            }

            foreach (var addr in ccListForSend)
            {
                emailToSend.Cc.Add(MailboxAddress.Parse(addr));
            }

            emailToSend.Subject = subject;
            var builder = new BodyBuilder { HtmlBody = htmlBody };
            if (pdfBytes != null && pdfBytes.Length > 0)
            {
                builder.Attachments.Add(attachmentFileName, pdfBytes, new ContentType("application", "pdf"));
            }
            emailToSend.Body = builder.ToMessageBody();
            
            try
            {
                using var smtp = CreateSmtpClient();
                await smtp.ConnectAsync(SmtpHost, SmtpPort, SmtpSecurity);
                await smtp.AuthenticateAsync(SmtpUser, SmtpPass); //latest
                await smtp.SendAsync(emailToSend);
                await smtp.DisconnectAsync(true);
                
                result.Success = true;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.ErrorMessage = $"Failed to send email: {ex.Message}";
            }
            
            return result;
        }

        /// <summary>
        /// Basic email format validation to catch invalid emails like "-" that pass MimeKit TryParse
        /// </summary>
        private bool IsValidEmailFormat(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;
            
            // Basic check: must contain @ and have text before and after it
            var atIndex = email.IndexOf('@');
            if (atIndex <= 0 || atIndex >= email.Length - 1)
                return false;
            
            // Must have a dot after @ for domain
            var domain = email.Substring(atIndex + 1);
            if (!domain.Contains('.') || domain.StartsWith('.') || domain.EndsWith('.'))
                return false;
            
            // Check for obviously invalid patterns
            if (email == "-" || email == "." || email.Contains(" "))
                return false;
            
            return true;
        }
        #endregion Student Result

        #region Probation Letter

        /// <summary>
        /// Generates the probation letter PDF bytes without sending email.
        /// Used by the Blazor page for registry to download the letter.
        /// </summary>
        public async Task<byte[]> GenerateProbationLetterPdfAsync(StudentDTO student, EnrollmentDTO enrollment, ProgrammeDTO programme, SemesterDTO semester, double gpa, double cgpa)
        {
            string hopName = "Head of Programme";
            if (programme?.HOPId.HasValue == true)
            {
                try
                {
                    var name = await _userRepository.GetDerivedName(programme.HOPId.Value);
                    if (!string.IsNullOrWhiteSpace(name))
                        hopName = name;
                }
                catch { }
            }

            return GenerateProbationLetterPdf(student, enrollment, programme, semester, gpa, cgpa, hopName);
        }

        public async Task<EmailSendResult> SendProbationLetterAsync(StudentDTO student, EnrollmentDTO enrollment, ProgrammeDTO programme, SemesterDTO semester, double gpa, double cgpa, IEnumerable<string>? ccEmails = null)
        {
            var result = new EmailSendResult();

            if (student == null)
            {
                result.Success = false;
                result.ErrorMessage = "Student information is missing.";
                return result;
            }

            var studentEmail = student.VitroxEmail;

            // Validate student email (TO recipient)
            if (!string.IsNullOrWhiteSpace(studentEmail) && IsValidEmailFormat(studentEmail))
            {
                result.ValidEmails.Add(studentEmail.Trim());
            }
            else if (!string.IsNullOrWhiteSpace(studentEmail))
            {
                result.InvalidEmails.Add(studentEmail);
            }

            if (!result.ValidEmails.Any())
            {
                result.Success = false;
                result.ErrorMessage = "No valid email addresses found for the student.";
                return result;
            }

            // Validate CC emails
            var validCcEmails = new List<string>();
            if (ccEmails != null)
            {
                foreach (var cc in ccEmails)
                {
                    if (!string.IsNullOrWhiteSpace(cc) && IsValidEmailFormat(cc.Trim()) && !result.ValidEmails.Contains(cc.Trim()))
                    {
                        validCcEmails.Add(cc.Trim());
                    }
                }
           }

            // Get HOP name for the PDF
            string hopName = "Chin Ho Goh";
            if (programme?.HOPId.HasValue == true)
            {
                try
                {
                    var name = await _userRepository.GetDerivedName(programme.HOPId.Value);
                    if (!string.IsNullOrWhiteSpace(name))
                        hopName = name;
                }
                catch { }
            }

            // Generate PDF
            byte[] pdfBytes = GenerateProbationLetterPdf(student, enrollment, programme, semester, gpa, cgpa, hopName);

            // Build email content
            var issueDate = DateTime.UtcNow.AddHours(8).Date;
            string issueDateText = issueDate.ToString("dd MMMM yyyy");

            string subject = $"Notification of Academic Probation and Enrollment Restrictions - {semester?.Name ?? "Current Semester"}";

            string htmlBody = $@"
            <html>
            <body style='font-family: Arial, sans-serif;'>
                <p>Dear Mr./Ms. {student.FormalName},</p>
                
                <p>This email serves as an official notification of your academic status for the 
                <strong>{semester?.Name ?? "current"}</strong> semester, where your GPA did not meet the minimum requirement of 2.0.</p>
                
                <p>Under the academic probation terms, your study load for the next semester will be limited to a reduced 
                number of subjects. Your Head of Programme will determine the subjects to be taken based on your overall 
                academic workload.</p>
                
                <p>If you require further information or clarification, please contact your Head of Programme. 
                The College remains committed to supporting your academic progress, and we trust that with consistent effort, 
                you will have the opportunity to improve your academic performance and regain good academic standing.</p>
                
                <br/>
                <p>Yours sincerely,</p>
                <p><strong>{hopName}</strong><br/>
                Head of Programme</p>
                
                <hr/>
                <p style='font-size: 11px; color: gray;'><em>This is an auto-generated email. Please do not reply to this email.</em></p>
            </body>
            </html>";

            try
            {
                // result.ValidEmails/validCcEmails stay as the real recipients for the caller's
                // reporting - only the actual send target is redirected when test mode is on.
                var toListForSend = new List<string>(result.ValidEmails);
                var ccListForSend = new List<string>(validCcEmails);
                subject = ApplyEmailTestMode(subject, ref toListForSend, ref ccListForSend);

                var emailToSend = new MimeMessage();
                emailToSend.From.Add(new MailboxAddress("ViTrox College", "no-reply@vitrox.edu.my"));

                foreach (var addr in toListForSend)
                {
                    emailToSend.To.Add(MailboxAddress.Parse(addr));
                }

                foreach (var cc in ccListForSend)
                {
                    if (MailboxAddress.TryParse(cc, out var ccMailbox))
                    {
                        emailToSend.Cc.Add(ccMailbox);
                    }
                }

                emailToSend.Subject = subject;

                var builder = new BodyBuilder { HtmlBody = htmlBody };
                var attachmentFileName = $"Academic_Probation_Notice_{student.FormalName?.Replace(" ", "_")}_{semester?.Name?.Replace(" ", "_")}.pdf";
                builder.Attachments.Add(attachmentFileName, pdfBytes, new ContentType("application", "pdf"));
                emailToSend.Body = builder.ToMessageBody();

                using var smtp = CreateSmtpClient();
                await smtp.ConnectAsync(SmtpHost, SmtpPort, SmtpSecurity);
                await smtp.AuthenticateAsync(SmtpUser, SmtpPass); //latest
                await smtp.SendAsync(emailToSend);
                await smtp.DisconnectAsync(true);

                result.Success = true;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.ErrorMessage = $"Failed to send email: {ex.Message}";
            }

            return result;
        }

        /// <summary>
        /// Generates the Probation Letter PDF matching the official ViTrox College letterhead format.
        /// Follows the same format as the Attendance Warning Letter.
        /// </summary>
        private byte[] GenerateProbationLetterPdf(StudentDTO student, EnrollmentDTO enrollment, ProgrammeDTO programme, SemesterDTO semester, double gpa, double cgpa, string hopName)
        {
            using var doc = new PdfDocument();
            var page = doc.Pages.Add();
            var g = page.Graphics;

            float pageWidth = page.GetClientSize().Width;
            float pageHeight = page.GetClientSize().Height;
            float leftMargin = 10f;
            float contentWidth = pageWidth - 50;

            // Header logo and text layout
            float logoX = 20f;
            float logoWidth = 120f;
            float logoHeight = 80f;
            float textStartX = logoX + logoWidth + 20f;
            float headerWidth = pageWidth - textStartX - 20f;

            // Draw logo
            try
            {
                //string logoPath = Path.Combine(Environment.CurrentDirectory, "wwwroot", "images", "NEW_logo.png");
                string logoPath = Path.Combine(Environment.CurrentDirectory, "wwwroot", "images", "1vclg_logo.png");
                if (File.Exists(logoPath))
                {
                    using var logoStream = new FileStream(logoPath, FileMode.Open, FileAccess.Read);
                    PdfImage image = new PdfBitmap(logoStream);
                    g.DrawImage(image, new RectangleF(logoX, 0, logoWidth, logoHeight));
                }
            }
            catch { }

            // Fonts
            var fontTitle = new PdfStandardFont(PdfFontFamily.Helvetica, 18, PdfFontStyle.Bold);
            var fontSmall = new PdfStandardFont(PdfFontFamily.Helvetica, 9);
            var fontReg = new PdfStandardFont(PdfFontFamily.Helvetica, 11);
            var fontBold = new PdfStandardFont(PdfFontFamily.Helvetica, 11, PdfFontStyle.Bold);
            var fontItalic = new PdfStandardFont(PdfFontFamily.Helvetica, 10, PdfFontStyle.Italic);

            var centerAlign = new PdfStringFormat { Alignment = PdfTextAlignment.Center };

            // Header - College name and details (right of logo)
            g.DrawString("VITROX COLLEGE", fontTitle, PdfBrushes.Black, new RectangleF(textStartX, 0, headerWidth, 25), centerAlign);
            g.DrawString("No. Perakuan Pendaftaran: DK350 (P)", fontSmall, PdfBrushes.Black, new RectangleF(textStartX, 25, headerWidth, 12), centerAlign);
            g.DrawString("Operated by ViTrox Academy Sdn. Bhd. [Company No. 202001005007 (1361327-U)]", fontSmall, PdfBrushes.Black, new RectangleF(textStartX, 37, headerWidth, 12), centerAlign);
            g.DrawString("746, Persiaran Cassia Selatan 3, Batu Kawan Industrial Park,", fontSmall, PdfBrushes.Black, new RectangleF(textStartX, 49, headerWidth, 12), centerAlign);
            g.DrawString("14110 Bandar Cassia, Penang, Malaysia", fontSmall, PdfBrushes.Black, new RectangleF(textStartX, 61, headerWidth, 12), centerAlign);
            g.DrawString("Tel: +604 545 9988", fontSmall, PdfBrushes.Black, new RectangleF(textStartX, 73, headerWidth, 12), centerAlign);
            g.DrawString("www.college.vitrox.edu.my", fontSmall, PdfBrushes.Black, new RectangleF(textStartX, 85, headerWidth, 12), centerAlign);

            // Horizontal rule under header
            g.DrawLine(new PdfPen(PdfBrushes.Black, 1), 0, 105, pageWidth, 105);

            float y = 120f;

            // Helper: draw wrapped paragraph using PdfTextElement (handles page breaks)
            float DrawWrappedParagraph(string text, PdfFont font, float startY, bool addSpacingAfter = true)
            {
                if (string.IsNullOrWhiteSpace(text)) return startY;
                var element = new PdfTextElement(text, font, PdfBrushes.Black)
                {
                    StringFormat = new PdfStringFormat { Alignment = PdfTextAlignment.Left }
                };
                var layoutFormat = new PdfLayoutFormat { Break = PdfLayoutBreakType.FitPage, Layout = PdfLayoutType.Paginate };
                var result = element.Draw(page, new RectangleF(leftMargin, startY, contentWidth, pageHeight - startY), layoutFormat);
                float newY = result.Bounds.Bottom;
                if (addSpacingAfter) newY += 16;
                return newY;
            }

            void DrawHeaderLine(string text, PdfFont font, bool withSeparator = false)
            {
                g.DrawString(text, font, PdfBrushes.Black, new PointF(leftMargin, y));
                y += 18;
                if (withSeparator) y += 10;
            }

            // Date
            //var issueDate = DateTime.UtcNow.AddHours(8).Date;
            var issueDate = new DateTime(2026, 6, 1);
            DrawHeaderLine(issueDate.ToString("d MMMM yyyy"), fontReg, true);

            // Student name and number
            DrawHeaderLine(student.FormalName ?? "", fontBold);
            DrawHeaderLine(enrollment?.StudentNumber ?? "", fontReg);

            // Student address
            var address = student.Addresses?.FirstOrDefault();
            if (address != null)
            {
                if (!string.IsNullOrWhiteSpace(address.Line1))
                    DrawHeaderLine(address.Line1, fontReg);
                if (!string.IsNullOrWhiteSpace(address.Line2))
                    DrawHeaderLine(address.Line2, fontReg);
                if (!string.IsNullOrWhiteSpace(address.City))
                    DrawHeaderLine(address.City, fontReg);
                var statePostcode = string.Join("  ", new[] { address.PostCode, address.State }.Where(s => !string.IsNullOrWhiteSpace(s)));
                if (!string.IsNullOrWhiteSpace(statePostcode))
                    DrawHeaderLine(statePostcode, fontReg);
                if (!string.IsNullOrWhiteSpace(address.Country))
                    DrawHeaderLine(address.Country, fontReg);
            }

            y += 10;

            // Subject line
            DrawHeaderLine("Subject: Notification of Academic Probation and Enrollment Restrictions", fontBold, true);

            // Salutation
            y = DrawWrappedParagraph($"Dear Mr./Ms. {student.FormalName},", fontReg, y);

            // Paragraph 1
            y = DrawWrappedParagraph(
                $"This letter serves as an official notification of your academic status for the {semester?.Name ?? "current"} semester, where your GPA did not meet the minimum requirement of 2.0.",
                fontReg, y);

            // Paragraph 2
            y = DrawWrappedParagraph(
                "Under the academic probation terms, your study load for the next semester will be limited to a reduced number of subjects. Your Head of Programme will determine the subjects to be taken based on your overall academic workload.",
                fontReg, y);

            // Paragraph 3
            y = DrawWrappedParagraph(
                "If you require further information or clarification, please contact your Head of Programme. The College remains committed to supporting your academic progress, and we trust that with consistent effort, you will have the opportunity to improve your academic performance and regain good academic standing.",
                fontReg, y);

            y += 10;

            // Signature
            g.DrawString("Yours sincerely,", fontReg, PdfBrushes.Black, new PointF(leftMargin, y));
            y += 35;

            g.DrawString(hopName, fontBold, PdfBrushes.Black, new PointF(leftMargin, y));
            y += 16;
            g.DrawString("Head of Programme", fontReg, PdfBrushes.Black, new PointF(leftMargin, y));
            y += 30;

            // Footer (italic, matching warning letter style)
            var elementFooter = new PdfTextElement("This is a computer-generated document. No signature is required.", fontItalic, PdfBrushes.Black);
            elementFooter.Draw(page, new RectangleF(leftMargin, y, contentWidth, 40));

            using var ms = new MemoryStream();
            doc.Save(ms);
            return ms.ToArray();
        }
        #endregion Probation Letter
    }
}
