using System;
using System.Collections.Generic;

namespace CMS_DataAccess
{
    /// <summary>
    /// DKM module constants. Every role name and stored string value used by the DKM module is
    /// declared once here (same Prefix_Name style as CMS_Common.SD). The values match the GAS
    /// "SKM DKM PORTAL" so records carried over from it keep their meaning. Lives in CMS_DataAccess
    /// so entities, DTOs, repositories and pages can all reference it. Copied from the SKM module's SKMConstants; the two modules share no tables, roles or constants.
    /// </summary>
    public static class DKMConstants
    {
        // Roles. A user whose every role is an SKM or DKM student role only sees those modules (SKMAccessHelper). Staff hold
        // TVETRegistry, TVETCoordinator or ADI_Instructor (TVETConstants; DKMRegistry and DKMInstructor until 2026-10-28).
        public const string Role_DKMStudent = "DKMStudent";
        public static readonly IReadOnlyList<string> Roles_All = new List<string> { Role_DKMStudent };

        // Self-registration (Areas/Identity/Pages/Account/Register): an email starting with "dkm_" gets DKMStudent.
        // Null for any other email.
        public static string? StudentRoleForEmail(string? email)
        {
            if (email == null) return null;
            return email.StartsWith("dkm_", StringComparison.OrdinalIgnoreCase) ? Role_DKMStudent : null;
        }

        // Programmes are rows of the shared SKMDKMProgrammes table (Module = DKM), set up in the SKM / DKM Programme tab.
        // This is the name of the first one (added by SKMDKM_SeedProgrammes.sql as "[DKM] CIA-Diploma in Industrial
        // Automation", renamed by SKMDKM_ProgrammesAndBatches.sql); nothing decides anything by it.
        public const string Programme_DKM = "DKM";

        // DKMStudents.Status
        public const string StudentStatus_Pending = "Pending";
        public const string StudentStatus_Active = "Active";
        public const string StudentStatus_Rejected = "Rejected";
        public const string StudentStatus_Graduated = "Graduated";
        public const string StudentStatus_Withdraw = "Withdraw";
        public const string StudentStatus_Terminate = "Terminate";
        public static readonly IReadOnlyList<string> StudentStatuses_All = new List<string>
        {
            StudentStatus_Pending, StudentStatus_Active, StudentStatus_Rejected,
            StudentStatus_Graduated, StudentStatus_Withdraw, StudentStatus_Terminate
        };

        // DKMStudents.EduEmail, the student's login, is an account on this domain.
        public const string EduEmailDomain = "@vitrox.edu.my";

        // DKMStudents.StudentBadge (badge / access card number) is at least this long, as in TVET's student import.
        public const int StudentBadgeMinLength = 10;

        // Registration form choices (DKMStudents columns filled in by the student)
        public const string Gender_Male = "Male";
        public const string Gender_Female = "Female";
        public static readonly IReadOnlyList<string> Genders_All = new List<string> { Gender_Male, Gender_Female };
        public static readonly IReadOnlyList<string> MaritalStatuses_All = new List<string> { "Single", "Married", "Divorced", "Widowed" };
        public static readonly IReadOnlyList<string> EmergencyTitles_All = new List<string> { "Mr", "Mrs", "Ms" };
        public static readonly IReadOnlyList<string> EmergencyRelationships_All = new List<string> { "Father", "Mother", "Guardian", "Others" };

        // DKMStudents.HouseholdIncome (per month)
        public const string HouseholdIncome_B40 = "B40";
        public const string HouseholdIncome_M40 = "M40";
        public const string HouseholdIncome_T20 = "T20";
        public static readonly IReadOnlyList<string> HouseholdIncomes_All = new List<string> { HouseholdIncome_B40, HouseholdIncome_M40, HouseholdIncome_T20 };
        public static string HouseholdIncomeLabel(string? value) => value switch
        {
            HouseholdIncome_B40 => "B40 (below RM5,250)",
            HouseholdIncome_M40 => "M40 (between RM5,250 to RM11,819)",
            HouseholdIncome_T20 => "T20 (above RM11,819)",
            _ => value ?? ""
        };

        // DKMStudents.Sponsorship ("Payable Party" on the form). The stored strings are the ones the student form
        // already used before the registration form existed, so old records keep their meaning.
        public const string Sponsorship_Company = "Fully Sponsored by Company";
        public const string Sponsorship_SelfPay = "Self-Funded";
        public const string Sponsorship_Partial = "Partial Sponsorship";
        public static readonly IReadOnlyList<string> Sponsorships_All = new List<string> { Sponsorship_Company, Sponsorship_SelfPay, Sponsorship_Partial };
        public static string SponsorshipLabel(string? value) => value switch
        {
            Sponsorship_Company => "Company Sponsored",
            Sponsorship_SelfPay => "Self Pay",
            Sponsorship_Partial => "Partially Sponsored by Company",
            _ => value ?? ""
        };

        // Most rows a student can add to Section 2 (qualifications) and Section 6 (siblings) of the form.
        public const int RegistrationMaxQualifications = 6;
        public const int RegistrationMaxSiblings = 10;

        // DKMLeaveApplications.LeaveType
        public const string LeaveType_Regular = "Regular Leave";
        public const string LeaveType_Medical = "Medical Leave (MC)";
        public static readonly IReadOnlyList<string> LeaveTypes_All = new List<string> { LeaveType_Regular, LeaveType_Medical };

        // DKMLeaveApplications.Session
        public const string LeaveSession_FullDay = "Full Day";
        public const string LeaveSession_AM = "AM";
        public const string LeaveSession_PM = "PM";
        public static readonly IReadOnlyList<string> LeaveSessions_All = new List<string> { LeaveSession_FullDay, LeaveSession_AM, LeaveSession_PM };

        // DKMLeaveApplications.Status
        public const string LeaveStatus_Pending = "Pending";
        public const string LeaveStatus_Approved = "Approved";
        public const string LeaveStatus_Rejected = "Rejected";
        public static readonly IReadOnlyList<string> LeaveStatuses_All = new List<string> { LeaveStatus_Pending, LeaveStatus_Approved, LeaveStatus_Rejected };

        // Leave quota given to a student on approval (GAS DEFAULT_LEAVE_QUOTA)
        public const double DefaultLeaveQuota = 9;

        // Leave is applied per class session, from 3 days before the class until 7 days (one week) after it, both inclusive (one month until 2026-11-04).
        public const int LeaveApply_DaysBeforeClass = 3;
        public const int LeaveApply_DaysAfterClass = 7;

        // DKMAttendanceSessions.Session
        public const string AttendanceSession_Morning = "Morning";
        public const string AttendanceSession_Afternoon = "Afternoon";
        public static readonly IReadOnlyList<string> AttendanceSessions_All = new List<string> { AttendanceSession_Morning, AttendanceSession_Afternoon };

        // DKMAttendances.Status (NULL = not marked yet)
        public const string AttendanceStatus_Present = "Present";
        public const string AttendanceStatus_Late = "Late";
        public const string AttendanceStatus_Absent = "Absent";
        public static readonly IReadOnlyList<string> AttendanceStatuses_All = new List<string> { AttendanceStatus_Present, AttendanceStatus_Late, AttendanceStatus_Absent };

        // DKMWarningLetters.LetterType - attendance letters, each sent once per student and in this order.
        // The SKM Level 4 / DKM policy for unexcused absences: a First Warning after the first two, a Second Warning after
        // a further two, and a Final Warning after another two. Unlike SKM there is no First Reminder (R1).
        public const string WarningLetter_W1 = "W1";   // First Warning
        public const string WarningLetter_W2 = "W2";   // Second Warning
        public const string WarningLetter_FW = "FW";   // Final Warning: failing to improve after it may lead to expulsion
        public static readonly IReadOnlyList<string> WarningLetters_All = new List<string> { WarningLetter_W1, WarningLetter_W2, WarningLetter_FW };

        // Each class session marked Absent without approved leave counts as half a day of absence (the same unit as leave).
        public const double AbsenceDaysPerSession = 0.5;

        // Lateness uses up leave too: every 3 sessions marked Late take half a day from the leave quota. Each Morning and
        // Afternoon session counts on its own, so one day can add two. 2 lates take nothing, 3 to 5 take 0.5 day, 6 take 1.
        // It counts towards the leave balance only; the DKM letters still count only absences without approved leave.
        public const int LateSessionsPerDeduction = 3;
        public const double LateDeductionDays = 0.5;

        /// <summary>Days of leave this many Late sessions use up: 0.5 day for every full 3.</summary>
        public static double LateDays(int lateSessions) => lateSessions / LateSessionsPerDeduction * LateDeductionDays;

        // Printed on the Final Warning and in its email (the policy's last sentence).
        public const string FinalWarningConsequence = "Failure to show improvement after this Final Warning may result in expulsion from the academy.";

        /// <summary>Days of absence (without approved leave) at which a letter becomes due: 2, then 2 more, then 2 more.</summary>
        public static double WarningLetterThresholdDays(string letterType)
        {
            return letterType switch
            {
                WarningLetter_W1 => 2,
                WarningLetter_W2 => 4,
                WarningLetter_FW => 6,
                _ => double.MaxValue
            };
        }

        public static string WarningLetterTitle(string letterType)
        {
            return letterType switch
            {
                WarningLetter_W1 => "First Warning",
                WarningLetter_W2 => "Second Warning",
                WarningLetter_FW => "Final Warning",
                _ => letterType
            };
        }

        /// <summary>Admin &gt; Document Templates key of the optional Google Doc template for a letter.</summary>
        public static string WarningLetterTemplateKey(string letterType)
        {
            return letterType switch
            {
                WarningLetter_W1 => "DKMFirstWarning",
                WarningLetter_W2 => "DKMSecondWarning",
                WarningLetter_FW => "DKMFinalWarning",
                _ => letterType
            };
        }

        /// <summary>Days deducted from the leave quota: a half-day session (AM/PM) counts 0.5, Full Day counts 1.</summary>
        public static double LeaveDaysFor(string session)
        {
            return session == LeaveSession_FullDay ? 1 : 0.5;
        }

        /// <summary>True when an approved leave session covers an attendance session (Full Day covers both).</summary>
        public static bool LeaveCoversAttendanceSession(string leaveSession, string attendanceSession)
        {
            if (leaveSession == LeaveSession_FullDay) return true;
            if (leaveSession == LeaveSession_AM) return attendanceSession == AttendanceSession_Morning;
            if (leaveSession == LeaveSession_PM) return attendanceSession == AttendanceSession_Afternoon;
            return false;
        }

        /// <summary>The leave session (AM/PM) a class session counts as: Morning = AM, Afternoon = PM.</summary>
        public static string LeaveSessionFor(string attendanceSession)
        {
            return attendanceSession == AttendanceSession_Afternoon ? LeaveSession_PM : LeaveSession_AM;
        }

        /// <summary>First day a student may apply for leave for a class on this date.</summary>
        public static DateTime LeaveWindowOpens(DateTime sessionDate)
        {
            return sessionDate.Date.AddDays(-LeaveApply_DaysBeforeClass);
        }

        /// <summary>Last day a student may apply for leave for a class on this date.</summary>
        public static DateTime LeaveWindowCloses(DateTime sessionDate)
        {
            return sessionDate.Date.AddDays(LeaveApply_DaysAfterClass);
        }

        /// <summary>Display time of a class session. Mirrors the GAS portal, which opened check-in around
        /// 8 AM / 2 PM and closed it at 12 PM / 5 PM.</summary>
        public static string AttendanceSessionTimeFor(string attendanceSession)
        {
            if (attendanceSession == AttendanceSession_Morning) return "8:00 AM - 12:00 PM";
            if (attendanceSession == AttendanceSession_Afternoon) return "2:00 PM - 5:00 PM";
            return string.Empty;
        }
    }
}
