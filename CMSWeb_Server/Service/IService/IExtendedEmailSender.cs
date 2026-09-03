namespace CMSWeb_Server.Service.IService
{
    using CMS_Models;
    using Microsoft.AspNetCore.Identity.UI.Services;
    using System.Threading.Tasks;
    using System.Collections.Generic;

    public class EmailSendResult
    {
        public bool Success { get; set; }
        public List<string> InvalidEmails { get; set; } = new();
        public List<string> ValidEmails { get; set; } = new();
        public string? ErrorMessage { get; set; }
    }

    public interface IExtendedEmailSender : IEmailSender
    {
        Task SendEmailAsync(string email, string subject, string htmlMessage, string ccEmail);
        Task<bool> SendTicketReminderEmailAsync(TktTicketDTO ticket, int reminderLevel);
        Task SendPdfEmailAsync(StudentDTO student, byte[] pdfByte, SemesterDTO semcurrent);
        Task SendBulkEmailsAsync(List<string> emails, string subject, string htmlMessage);
        Task<EmailSendResult> SendAttendanceLetterPdfAsync(IEnumerable<string> recipients, string subject, string htmlBody, byte[] pdfBytes, string attachmentFileName, IEnumerable<string>? ccRecipients = null);
        Task<EmailSendResult> SendProbationLetterAsync(StudentDTO student, EnrollmentDTO enrollment, ProgrammeDTO programme, SemesterDTO semester, double gpa, double cgpa, IEnumerable<string>? ccEmails = null);
        Task<byte[]> GenerateProbationLetterPdfAsync(StudentDTO student, EnrollmentDTO enrollment, ProgrammeDTO programme, SemesterDTO semester, double gpa, double cgpa);
    }
}
