using System.Text.RegularExpressions;

namespace CMSWeb_Server.Helper
{
    public static class FileNameHelper
    {
        // Values like StudentNumber/CourseCode come from free-text DB fields (e.g. auto-generated
        // from Programme.Code + Semester.MonthYear, which can contain spaces) and are used to build
        // Azure Blob names. Unsanitized, they can produce a blob name/URL that HTTP.sys rejects
        // outright with "400 Bad Request - Invalid URL" instead of a normal Azure storage error.
        public static string SanitizeForBlobName(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return value ?? string.Empty;
            return Regex.Replace(value.Trim(), @"[^A-Za-z0-9\-]+", "-");
        }
    }
}
