using System;
using System.Collections.Generic;

namespace CMS_DataAccess
{
    /// <summary>
    /// The TVET student list: one TVETStudents row per person, and one TVETEnrollments row per programme they take (TVET
    /// programmes such as K-Youth, and the SKM / DKM programmes). Every stored enrollment status and gender is one of
    /// these strings; SKMConstants / DKMConstants use the same values for their students.
    /// </summary>
    public static class TVETConstants
    {
        // Staff roles of the SKM / DKM pages, highest first: the registry does everything (and sees the TVET pages); a
        // coordinator manages every batch, CU and class (and sees the TVET pages); an ADI instructor works on the SKM / DKM
        // classes assigned to them and sees no TVET page. What each may do on the SKM / DKM pages is decided in one place,
        // SKMDKMStaffAccess (CMSWeb_Server/Helper/SKMAccessHelper.cs). Since 2026-10-28 they replace SKMRegistry /
        // DKMRegistry and SKMInstructor / DKMInstructor (TVET_StaffRoles.sql).
        public const string Role_TVETRegistry = "TVETRegistry";
        public const string Role_TVETCoordinator = "TVETCoordinator";
        public const string Role_ADIInstructor = "ADI_Instructor";

        // The TVET module's own instructor (TVET Related pages; on the SKM / DKM pages only the Batch and CU tabs, for the
        // batches they head or are a buddy of). Not part of the SKM / DKM hierarchy.
        public const string Role_TVETInstructor = "TVETInstructor";

        // TVETEnrollments.Status. A person has at most one Active enrollment; making another one Active graduates it.
        public const string EnrollmentStatus_Pending = "Pending";
        public const string EnrollmentStatus_Active = "Active";
        public const string EnrollmentStatus_Rejected = "Rejected";
        public const string EnrollmentStatus_Graduated = "Graduated";
        public const string EnrollmentStatus_Withdraw = "Withdraw";
        public const string EnrollmentStatus_Terminate = "Terminate";
        public static readonly IReadOnlyList<string> EnrollmentStatuses_All = new List<string>
        {
            EnrollmentStatus_Pending, EnrollmentStatus_Active, EnrollmentStatus_Rejected,
            EnrollmentStatus_Graduated, EnrollmentStatus_Withdraw, EnrollmentStatus_Terminate
        };
        public const int StatusMaxLength = 50;

        // The TVET programme ladder, lowest level first: K-Youth (level 1), then SKM (levels 2 and 3, taken as one
        // programme), then DKM (level 4). A student finishes one level before enrolling in the next, so their earlier
        // enrollments stay as their history. ADI (called SLDN before 2026) is the umbrella name of SKM and DKM, not a
        // programme of its own: an ADI enrollment is an SKM one, or a DKM one in a DKM cohort ("DKM B1"...).
        public const string Programme_KYouth = "K-Youth";
        public const string Programme_SKM = SKMDKMConstants.Module_SKM;
        public const string Programme_DKM = SKMDKMConstants.Module_DKM;
        public static readonly IReadOnlyList<string> Programmes_InOrder = new List<string> { Programme_KYouth, Programme_SKM, Programme_DKM };
        public const string ProgrammeCode_KYouth = "KY";                     // Programmes.Code of K-Youth
        public static readonly IReadOnlyList<string> ProgrammeCodes_ADI = new List<string> { "ADI", "SLDN (Mechatronics)" };   // Programmes.Code of ADI and of SLDN, its old name
        public const string CohortPrefix_DKM = "DKM";                        // a word of a DKM cohort's TVETCompanies.Name ("DKM B1", "ADI DKM B3")

        // TVETStudents.Gender (the TVET list stored M / F before 2026-10-21)
        public const string Gender_Male = "Male";
        public const string Gender_Female = "Female";
        public static readonly IReadOnlyList<string> Genders_All = new List<string> { Gender_Male, Gender_Female };

        // Longest login email and student number; both are indexed.
        public const int EduEmailMaxLength = 256;
        public const int StudentNumberMaxLength = 50;
    }
}
