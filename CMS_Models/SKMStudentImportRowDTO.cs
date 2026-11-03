using System;
using System.Collections.Generic;
using System.Linq;

namespace CMS_Models
{
    /// <summary>
    /// One student row of an SKM bulk import file (Pages/SKMDKM/SKMDKMStudentImport.razor). The template's columns
    /// (TemplateColumns) are the important fields of the SKM / DKM registration form plus the office-use ones; a file is
    /// read by its header names, so older templates still read ("Intake", "Class" and "Company" are the batch, "Emergency Email" the
    /// login email). SKMStudentRepository.CheckImport tidies the values and fills Problems; nothing is saved while any row
    /// has a problem.
    /// </summary>
    public class SKMStudentImportRowDTO
    {
        public int RowNumber { get; set; }                 // the row's number in the Excel sheet (the header is row 1)

        public string? Programme { get; set; }             // Programme*: says SKM or DKM
        public string? BatchName { get; set; }             // Batch*: the batch (Batch tab), e.g. ADI SKM B6/26
        public string? StudentNumber { get; set; }         // Student ID* (blank only for a Pending student in Create New)
        public string? Name { get; set; }                  // Full Name*
        public string? NRIC { get; set; }                  // IC / Passport Number*
        public string? DateOfBirth { get; set; }           // as typed or read; tidied to dd/MM/yyyy (ParseDate)
        public string? Gender { get; set; }
        public string? Nationality { get; set; }
        public string? Race { get; set; }
        public string? Religion { get; set; }
        public string? Mobile { get; set; }                // Phone Number*
        public string? PersonalEmail { get; set; }
        public string? EduEmail { get; set; }              // Login Email*: the student's @vitrox.edu.my login
        public string? Address { get; set; }
        public string? Postcode { get; set; }
        public string? State { get; set; }
        public string? EmergencyName { get; set; }
        public string? EmergencyRelationship { get; set; }
        public string? EmergencyMobile { get; set; }       // Emergency Contact Number
        public string? Sponsorship { get; set; }           // Payable Party (SKMConstants.Sponsorships_All)
        public string? IntakeYear { get; set; }
        public string? IntakeMonth { get; set; }           // January ... December
        public string? StudentBadge { get; set; }
        public string? Status { get; set; }

        // What is wrong with this row, in the registry's words. Empty when the row can be imported.
        public List<string> Problems { get; set; } = new List<string>();
        public bool HasProblems => Problems.Any();
        public string ProblemsText => string.Join(" ", Problems);

        /// <summary>
        /// The import template's columns, in order: the property each fills (empty for the row number), its header, and
        /// the old template's headers it is also read from. A header's "*" and case don't matter.
        /// </summary>
        public static readonly IReadOnlyList<(string Field, string Header, string[] OldHeaders)> TemplateColumns = new List<(string, string, string[])>
        {
            ("", "No.", new[] { "#" }),
            (nameof(Programme), "Programme*", Array.Empty<string>()),
            (nameof(BatchName), "Batch*", new[] { "Intake", "Class", "Company" }),
            (nameof(StudentNumber), "Student ID*", Array.Empty<string>()),
            (nameof(Name), "Full Name*", Array.Empty<string>()),
            (nameof(NRIC), "IC / Passport Number*", new[] { "IC Number" }),
            (nameof(DateOfBirth), "Date of Birth (dd/mm/yyyy)", new[] { "Date of Birth" }),
            (nameof(Gender), "Gender", Array.Empty<string>()),
            (nameof(Nationality), "Nationality", Array.Empty<string>()),
            (nameof(Race), "Race", Array.Empty<string>()),
            (nameof(Religion), "Religion", Array.Empty<string>()),
            (nameof(Mobile), "Phone Number*", Array.Empty<string>()),
            (nameof(PersonalEmail), "Personal Email", Array.Empty<string>()),
            (nameof(EduEmail), "Login Email* (@vitrox.edu.my)", new[] { "Emergency Email", "Login Email" }),
            (nameof(Address), "Address", Array.Empty<string>()),
            (nameof(Postcode), "Postcode", Array.Empty<string>()),
            (nameof(State), "State", Array.Empty<string>()),
            (nameof(EmergencyName), "Emergency Contact Name", new[] { "Emergency Name" }),
            (nameof(EmergencyRelationship), "Emergency Relationship", Array.Empty<string>()),
            (nameof(EmergencyMobile), "Emergency Contact Number", Array.Empty<string>()),
            (nameof(Sponsorship), "Payable Party", Array.Empty<string>()),
            (nameof(IntakeYear), "Intake Year", Array.Empty<string>()),
            (nameof(IntakeMonth), "Intake Month", Array.Empty<string>()),
            (nameof(StudentBadge), "Student Badge", Array.Empty<string>()),
            (nameof(Status), "Status", Array.Empty<string>()),
        };

        /// <summary>
        /// The columns "Update Existing" can change, by property name, with their template header, in template order.
        /// Student ID is how a row finds its student, so it is never changed.
        /// </summary>
        public static readonly IReadOnlyList<(string Field, string Header)> UpdatableColumns =
            TemplateColumns.Where(c => c.Field != "" && c.Field != nameof(StudentNumber))
                .Select(c => (c.Field, c.Header.Replace("*", "").Replace(" (dd/mm/yyyy)", "").Replace(" (@vitrox.edu.my)", "")))
                .ToList();

        // The months an Intake Month can be, as the registration form spells them.
        public static readonly IReadOnlyList<string> Months = new List<string>
        {
            "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"
        };

        // A date typed as dd/mm/yyyy (also d/m/yyyy, dd-mm-yyyy or yyyy-mm-dd); null when it isn't one.
        public static DateTime? ParseDate(string? text)
        {
            var formats = new[] { "d/M/yyyy", "dd/MM/yyyy", "d-M-yyyy", "dd-MM-yyyy", "yyyy-MM-dd", "d.M.yyyy" };
            return DateTime.TryParseExact(text?.Trim(), formats, System.Globalization.CultureInfo.InvariantCulture,
                                          System.Globalization.DateTimeStyles.None, out var date)
                ? date.Date
                : null;
        }
    }
}
