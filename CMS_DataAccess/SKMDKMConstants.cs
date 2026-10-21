using System;
using System.Collections.Generic;

namespace CMS_DataAccess
{
    /// <summary>
    /// What the SKM and DKM modules share: the one programme list (SKMDKMProgramme), where each programme says which
    /// module its students and classes belong to, and the programmes' custom fields. Every other role name and stored
    /// string stays in SKMConstants / DKMConstants.
    /// </summary>
    public static class SKMDKMConstants
    {
        // SKMDKMProgrammes.Module: whose students and classes take the programme.
        public const string Module_SKM = "SKM";
        public const string Module_DKM = "DKM";
        public static readonly IReadOnlyList<string> Modules_All = new List<string> { Module_SKM, Module_DKM };

        // SKMDKMProgrammeCustomFields.FieldType: the same three types as a CMS programme's custom enrollment fields.
        public const string CustomFieldType_Text = "Text";
        public const string CustomFieldType_Date = "Date";
        public const string CustomFieldType_Number = "Number";
        public static readonly IReadOnlyList<string> CustomFieldTypes_All = new List<string> { CustomFieldType_Text, CustomFieldType_Date, CustomFieldType_Number };

        // Longest programme name; the name is unique, so it is indexed.
        public const int ProgrammeNameMaxLength = 200;
    }
}
