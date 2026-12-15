using System;
using System.Collections.Generic;

namespace CMS_DataAccess
{
    /// <summary>
    /// What the SKM and DKM modules share: the one programme list (the Programmes rows with a ProgrammeType), where each
    /// programme says which module its students and classes belong to, the programmes' custom fields, the batches (intakes)
    /// and the courses. Every other role name and stored string stays in SKMConstants / DKMConstants.
    /// </summary>
    public static class SKMDKMConstants
    {
        // Programmes.ProgrammeType (SKMDKMProgrammes.Module before 2026-11-11): whose students and classes take the
        // programme. SKM and DKM are the modules with their own student pages and tables (Modules_All); K-Youth programmes
        // are only listed, for their batches and courses. Null for every CMS programme.
        public const string Module_SKM = "SKM";
        public const string Module_DKM = "DKM";
        public const string Module_KYouth = "K-Youth";                      // = TVETConstants.Programme_KYouth
        public static readonly IReadOnlyList<string> Modules_All = new List<string> { Module_SKM, Module_DKM };
        // The Programme Type choices of the Programme tab, lowest level first (TVETConstants.Programmes_InOrder).
        public static readonly IReadOnlyList<string> ProgrammeTypes_All = new List<string> { Module_KYouth, Module_SKM, Module_DKM };

        // What a programme added on the Programme tab gets in the Programmes columns the CMS needs: the TVET school
        // (Schools.Id 2, still named "Sistem Latihan Dual Nasional"; ProgrammeRepository.GetLookupTVETActive and the TVET
        // import read it too) and the grade scheme the other TVET programmes have (GradeSchemes.Id 2, DIP PASS).
        public const int ProgrammeSchoolId = 2;
        public const int ProgrammeGradeSchemeId = 2;

        // ProgrammeCustomFields.FieldType: the same three types as a CMS programme's custom enrollment fields.
        public const string CustomFieldType_Text = "Text";
        public const string CustomFieldType_Date = "Date";
        public const string CustomFieldType_Number = "Number";
        public static readonly IReadOnlyList<string> CustomFieldTypes_All = new List<string> { CustomFieldType_Text, CustomFieldType_Date, CustomFieldType_Number };

        // Longest programme name. A TVET programme's name is unique among all programmes (SKMDKMProgrammeRepository checks it).
        public const int ProgrammeNameMaxLength = 200;

        // Programmes.LevelFrom / LevelTo: the education levels a programme covers (SKM II & III: 2 to 3, DKM: 4).
        public const int LevelMin = 1;
        public const int LevelMax = 8;

        // Batches (intakes) are TVETCompanies rows with a programme: "ADI SKM B6/26", "ADI DKM B3/26", "K-Youth B8/26" (the
        // prefix, the batch number and the year; TVETBatchRepository.BatchName).
        public static string BatchNamePrefix(string? programmeType) => programmeType switch
        {
            Module_SKM => "ADI SKM B",
            Module_DKM => "ADI DKM B",
            _ => "K-Youth B",
        };
        public const int BatchBuddiesMax = 2;                               // each batch has a head instructor and at most two buddies

        // Who gets a copy of every SKM and DKM attendance letter, besides the student's head instructor and buddies (their
        // intake's) and the sender.
        public static readonly IReadOnlyList<string> WarningLetterCcEmails = new List<string>
        {
            "siti-fatimah.sihar@vitrox.edu.my",
            "keng-hao.moo@vitrox.edu.my",
            "kok-sheng.toh@vitrox.edu.my",
            "siti-yasmin.othman@vitrox.edu.my",
        };

        // SKMDKMCourses.Code of a course of a programme with levels: MC-091-<level>:2016-<unit code>, e.g. MC-091-2:2016-C01.
        public const string CourseCodeFormat = "MC-091-{0}:2016-{1}";
        public const int CourseCodeMaxLength = 50;
        public const int CourseUnitCodeMaxLength = 10;
    }
}
