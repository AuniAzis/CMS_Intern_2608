using CMS_DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CMS_Business.Services
{
    // The names of the files SKM / DKM students upload. A registration form document is named after the document and the
    // student (IC_ABU_BIN_BAKAR.pdf, Sijil_berhenti_sekolah_ABU_BIN_BAKAR.pdf); a leave application's document after the
    // leave type, its date and the student (RL_31-10-2026_ABU_BIN_BAKAR.pdf, MC_31-10-2026_ABU_BIN_BAKAR.pdf).
    // The blob is stored as <folder>/<guid>/<that name> (BlobName): the container is flat and uploads overwrite, so the guid
    // keeps every blob name unique, while the name people see and the downloaded file's name stay readable (DisplayName).
    public static class StudentFileNames
    {
        // Registration form documents
        public const string Prefix_Photo = "Photo";
        public const string Prefix_IC = "IC";
        public const string Prefix_ResultSheet = "Result_sheet";
        public const string Prefix_SPMResultSheet = "SPM_result_sheet";            // DKM's result sheet
        public const string Prefix_SchoolLeavingCert = "Sijil_berhenti_sekolah";
        public const string Prefix_SKML3Cert = "Sijil_SKM_L3";                     // DKM only
        public const string Prefix_OtherDocument = "Other_document";
        public const string Prefix_HealthDocument = "Health_document";

        // Leave applications: Regular Leave and Medical Leave (MC)
        public const string Prefix_RegularLeave = "RL";
        public const string Prefix_MedicalLeave = "MC";

        public const string LeaveDateFormat = "dd-MM-yyyy";

        // The student's name as it goes into a file name: capitals, words joined by "_", only letters and digits
        // ("Muthu a/l Ramasamy" -> MUTHU_A_L_RAMASAMY).
        public static string NamePart(string? studentName)
        {
            var name = new StringBuilder();
            foreach (var c in (studentName ?? "").Trim().ToUpperInvariant())
            {
                if (char.IsLetterOrDigit(c) && c < 128)
                {
                    name.Append(c);
                }
                else if (name.Length > 0 && name[^1] != '_')
                {
                    name.Append('_');
                }
            }
            var result = name.ToString().TrimEnd('_');
            return result.Length == 0 ? "STUDENT" : result;
        }

        // e.g. RegistrationDocument(Prefix_IC, "Abu bin Bakar", ".PDF") = IC_ABU_BIN_BAKAR.pdf
        public static string RegistrationDocument(string prefix, string? studentName, string? extension) =>
            $"{prefix}_{NamePart(studentName)}{Extension(extension)}";

        // RL_<date>_<name> or MC_<date>_<name>; a leave over several days carries its first and last date
        // (MC_30-10-2026_to_31-10-2026_ABU_BIN_BAKAR.pdf).
        public static string LeaveDocument(string? leaveType, IEnumerable<DateTime> leaveDates, string? studentName, string? extension)
        {
            var prefix = leaveType == SKMConstants.LeaveType_Medical || leaveType == DKMConstants.LeaveType_Medical
                ? Prefix_MedicalLeave
                : Prefix_RegularLeave;
            var dates = leaveDates.Select(d => d.Date).Distinct().OrderBy(d => d).ToList();
            var when = dates.Count == 0 ? "" : dates.Count == 1
                ? dates[0].ToString(LeaveDateFormat)
                : $"{dates[0].ToString(LeaveDateFormat)}_to_{dates[^1].ToString(LeaveDateFormat)}";
            return $"{prefix}_{(when == "" ? "" : when + "_")}{NamePart(studentName)}{Extension(extension)}";
        }

        // An attendance letter as sent: its title, the date and the student (First_Reminder_27-10-2026_ABU_BIN_BAKAR.pdf).
        public static string AttendanceLetter(string? letterTitle, DateTime sentDate, string? studentName)
        {
            var title = string.Join("_", (letterTitle ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Select(word => new string(word.Where(c => char.IsLetterOrDigit(c) && c < 128).ToArray()))
                .Where(word => word.Length > 0));
            return $"{(title.Length == 0 ? "Letter" : title)}_{sentDate.ToString(LeaveDateFormat)}_{NamePart(studentName)}.pdf";
        }

        // Where the file is stored: <folder>/<guid>/<fileName>, e.g. skm_reg/<user id>/<guid>/IC_ABU_BIN_BAKAR.pdf.
        public static string BlobName(string folder, string fileName) => $"{folder}/{Guid.NewGuid():N}/{fileName}";

        // The name to show for a stored file: the readable last part of a blob name made by BlobName. A file uploaded
        // before (one flat name such as skm_reg_<user id>_ic_<guid>.pdf) shows the fallback when there is one.
        public static string DisplayName(string? blobName, string? fallback = null)
        {
            if (string.IsNullOrEmpty(blobName))
            {
                return "";
            }
            var slash = blobName.LastIndexOf('/');
            return slash >= 0 ? blobName[(slash + 1)..] : fallback ?? blobName;
        }

        // The extension of a stored file, for the fallback name of a file uploaded before.
        public static string ExtensionOf(string? blobName) => Extension(System.IO.Path.GetExtension(blobName ?? ""));

        private static string Extension(string? extension) =>
            string.IsNullOrEmpty(extension) ? "" : (extension.StartsWith('.') ? extension : "." + extension).ToLowerInvariant();
    }
}
