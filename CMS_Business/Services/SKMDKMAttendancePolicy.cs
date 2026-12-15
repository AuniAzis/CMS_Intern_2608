using CMS_DataAccess;
using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CMS_Business.Services
{
    // The one place that turns a programme's settings (Programme.LeaveQuota, SKMDKMProgrammeLetterThresholds) and
    // the modules' defaults into the numbers the leave balance and the attendance letters use. What each module counts
    // as absence stays in its repositories (SKM: every absence, approved leave included; DKM: only absences without
    // approved leave); only the leave quota and the days of absence at which each letter is due are per programme.
    // A setting left blank follows the module's default in SKMConstants / DKMConstants, so changing a default there still
    // reaches every programme that hasn't set its own.
    public static class SKMDKMAttendancePolicy
    {
        public const double MaxDays = 60;
        public const double DayStep = 0.5;                       // leave and absence are counted in half days (one session)

        public static double DefaultLeaveQuota(string? module) =>
            module == SKMDKMConstants.Module_DKM ? DKMConstants.DefaultLeaveQuota : SKMConstants.DefaultLeaveQuota;

        // The module's letters in the order they are sent: SKM R1, W1, W2, FW; DKM W1, W2, FW. K-Youth has none.
        public static IReadOnlyList<string> LetterTypes(string? module) => module switch
        {
            SKMDKMConstants.Module_SKM => SKMConstants.WarningLetters_All,
            SKMDKMConstants.Module_DKM => DKMConstants.WarningLetters_All,
            _ => new List<string>()
        };

        public static double DefaultThreshold(string? module, string letterType) =>
            module == SKMDKMConstants.Module_DKM ? DKMConstants.WarningLetterThresholdDays(letterType) : SKMConstants.WarningLetterThresholdDays(letterType);

        public static string LetterTitle(string? module, string letterType) =>
            module == SKMDKMConstants.Module_DKM ? DKMConstants.WarningLetterTitle(letterType) : SKMConstants.WarningLetterTitle(letterType);

        // A student's leave quota: their own, or else their programme's, or else the module's default.
        public static double LeaveQuota(double? studentQuota, double? programmeQuota, string? module) =>
            studentQuota ?? ProgrammeLeaveQuota(programmeQuota, module);

        public static double ProgrammeLeaveQuota(double? programmeQuota, string? module) =>
            programmeQuota ?? DefaultLeaveQuota(module);

        // What a student's own quota is stored as: null while it is the programme's, so the student follows the
        // programme when its quota changes; the number only when the registry gives the student a different quota.
        public static double? StoredStudentQuota(double quota, double programmeQuota) =>
            quota == programmeQuota ? null : quota;

        // The days of absence at which each of the module's letters is due for one programme: its own where set, or else
        // the module's default.
        public static IReadOnlyDictionary<string, double> Thresholds(string? module, IEnumerable<SKMDKMProgrammeLetterThreshold> programmeRows)
        {
            var own = programmeRows.ToDictionary(r => r.LetterType, r => r.Days);
            return LetterTypes(module).ToDictionary(t => t, t => own.TryGetValue(t, out var days) ? days : DefaultThreshold(module, t));
        }

        // The module's defaults, for a student without a programme or when no settings are loaded.
        public static IReadOnlyDictionary<string, double> DefaultThresholds(string? module) =>
            Thresholds(module, Enumerable.Empty<SKMDKMProgrammeLetterThreshold>());

        // A policy to show on the Programme page: every letter of the module, with the programme's values and the defaults.
        public static SKMDKMProgrammePolicyDTO ToPolicy(Programme programme, IEnumerable<SKMDKMProgrammeLetterThreshold> programmeRows)
        {
            var own = programmeRows.ToDictionary(r => r.LetterType, r => r.Days);
            return new SKMDKMProgrammePolicyDTO
            {
                ProgrammeId = programme.Id,
                Module = programme.ProgrammeType ?? string.Empty,
                ProgrammeName = programme.Name,
                LeaveQuota = programme.LeaveQuota,
                DefaultLeaveQuota = DefaultLeaveQuota(programme.ProgrammeType),
                Letters = LetterTypes(programme.ProgrammeType).Select(t => new SKMDKMLetterThresholdDTO
                {
                    LetterType = t,
                    Title = LetterTitle(programme.ProgrammeType, t),
                    Days = own.TryGetValue(t, out var days) ? days : null,
                    DefaultDays = DefaultThreshold(programme.ProgrammeType, t)
                }).ToList()
            };
        }

        // What is wrong with a policy, in the registry's words: whole or half days from 0 (quota) or above 0 (letters) up
        // to 60, only the module's letters, and each letter due later than the one before it (blanks count as their
        // default).
        public static List<string> Problems(string? module, double? leaveQuota, IEnumerable<SKMDKMLetterThresholdDTO> letters)
        {
            var problems = new List<string>();
            if (!SKMDKMConstants.Modules_All.Contains(module ?? ""))
            {
                problems.Add("Only SKM and DKM programmes have leave and attendance letters.");
                return problems;
            }
            if (leaveQuota != null && (leaveQuota < 0 || leaveQuota > MaxDays || !IsHalfDays(leaveQuota.Value)))
            {
                problems.Add($"The leave quota must be whole or half days from 0 to {MaxDays}.");
            }

            var types = LetterTypes(module);
            var given = letters.Where(l => l.Days != null).ToList();
            foreach (var unknown in given.Where(l => !types.Contains(l.LetterType)))
            {
                problems.Add($"{unknown.LetterType} is not one of the {module} attendance letters.");
            }
            foreach (var letter in given.Where(l => types.Contains(l.LetterType)))
            {
                if (letter.Days <= 0 || letter.Days > MaxDays || !IsHalfDays(letter.Days!.Value))
                {
                    problems.Add($"The {LetterTitle(module, letter.LetterType)} must be due at whole or half days of absence, above 0 and up to {MaxDays}.");
                }
            }

            var effective = types.Select(t => (Type: t, Days: given.FirstOrDefault(l => l.LetterType == t)?.Days ?? DefaultThreshold(module, t))).ToList();
            for (var i = 1; i < effective.Count; i++)
            {
                if (effective[i].Days <= effective[i - 1].Days)
                {
                    problems.Add($"The {LetterTitle(module, effective[i].Type)} ({effective[i].Days} days) must be due later than the " +
                                 $"{LetterTitle(module, effective[i - 1].Type)} ({effective[i - 1].Days} days).");
                }
            }
            return problems;
        }

        private static bool IsHalfDays(double days) => Math.Abs(days / DayStep - Math.Round(days / DayStep)) < 1e-9;
    }
}
