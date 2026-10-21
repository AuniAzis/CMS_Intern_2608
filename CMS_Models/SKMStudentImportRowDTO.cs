using System;
using System.Collections.Generic;
using System.Linq;

namespace CMS_Models
{
    /// <summary>
    /// One student row of an SKM bulk import file (Pages/SKM/SKMStudentImport.razor). The columns are the TVET student
    /// import template's, in the same order; that template's "Emergency Email" column holds the student's
    /// @vitrox.edu.my login email, so it is read into EduEmail. SKMStudentRepository.CheckImport tidies the values and
    /// fills Problems; nothing is saved while any row has a problem.
    /// </summary>
    public class SKMStudentImportRowDTO
    {
        public int RowNumber { get; set; }                 // the row's number in the Excel sheet (the header is row 1)

        public string? Name { get; set; }                  // Full Name*
        public string? NRIC { get; set; }                  // IC Number*
        public string? Mobile { get; set; }                // Phone Number*
        public string? PersonalEmail { get; set; }
        public string? Gender { get; set; }
        public string? Race { get; set; }
        public string? Religion { get; set; }
        public string? Address { get; set; }
        public string? EmergencyName { get; set; }
        public string? EmergencyRelationship { get; set; }
        public string? EmergencyMobile { get; set; }       // Emergency Contact Number
        public string? EduEmail { get; set; }              // Emergency Email: the student's @vitrox.edu.my login email
        public string? Company { get; set; }               // Company*
        public string? Programme { get; set; }             // Programme*
        public string? StudentNumber { get; set; }         // Student ID*
        public string? StudentBadge { get; set; }
        public string? Status { get; set; }

        // What is wrong with this row, in the registry's words. Empty when the row can be imported.
        public List<string> Problems { get; set; } = new List<string>();
        public bool HasProblems => Problems.Any();
        public string ProblemsText => string.Join(" ", Problems);

        /// <summary>
        /// The columns "Update Existing" can change, by property name, with their template header, in template order.
        /// Student ID is how a row finds its student, so it is never changed.
        /// </summary>
        public static readonly IReadOnlyList<(string Field, string Header)> UpdatableColumns = new List<(string Field, string Header)>
        {
            (nameof(Name), "Full Name"),
            (nameof(NRIC), "IC Number"),
            (nameof(Mobile), "Phone Number"),
            (nameof(PersonalEmail), "Personal Email"),
            (nameof(Gender), "Gender"),
            (nameof(Race), "Race"),
            (nameof(Religion), "Religion"),
            (nameof(Address), "Address"),
            (nameof(EmergencyName), "Emergency Name"),
            (nameof(EmergencyRelationship), "Emergency Relationship"),
            (nameof(EmergencyMobile), "Emergency Contact Number"),
            (nameof(EduEmail), "Emergency Email (login email)"),
            (nameof(Company), "Company"),
            (nameof(Programme), "Programme"),
            (nameof(StudentBadge), "Student Badge"),
            (nameof(Status), "Status"),
        };
    }
}
