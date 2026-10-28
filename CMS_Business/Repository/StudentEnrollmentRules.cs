using CMS_DataAccess;
using CMS_DataAccess.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository
{
    // Rules of the TVET student list (one TVETStudents row per person, one TVETEnrollments row per programme), shared by
    // the TVET, SKM and DKM repositories so that every way of adding or changing a student follows them:
    // - a person is found by IC number, ignoring dashes, spaces and case, and is never added twice;
    // - a person has at most one Active enrollment: making one Active graduates the other.
    public static class StudentEnrollmentRules
    {
        public static string NricKey(string? nric) =>
            (nric ?? string.Empty).Replace("-", string.Empty).Replace(" ", string.Empty).Trim().ToUpperInvariant();

        // Names compared ignoring case, spaces, dots, apostrophes and @ ("Ali bin Abu" = "ALI BIN ABU").
        public static string NameKey(string? name) =>
            new string((name ?? string.Empty).Where(c => c != ' ' && c != '.' && c != '\'' && c != '@').ToArray()).ToUpperInvariant();

        // A form or file names someone the IC number already belongs to: refuse when the names differ, because it is far
        // more likely a mistyped IC than the same person. For staff pages only; never tell a student whose IC it is.
        public static void EnsureSamePerson(TVETStudent person, string? name)
        {
            if (NameKey(person.Name) != NameKey(name))
            {
                throw new InvalidOperationException($"The IC number {person.NRIC} already belongs to {person.Name} in the TVET student list. Check the IC number.");
            }
        }

        // The person with this IC number, or null. When differently named people share the IC (a typing mistake for the
        // registry to correct), it refuses instead of guessing.
        public static async Task<TVETStudent?> FindPersonByNric(ApplicationDbContext db, string? nric)
        {
            var key = NricKey(nric);
            if (key.Length == 0)
            {
                return null;
            }
            var matches = await db.TVETStudents
                .Where(s => s.NRIC.Replace("-", "").Replace(" ", "").Trim().ToUpper() == key)
                .ToListAsync();
            if (matches.Count > 1)
            {
                throw new InvalidOperationException($"{matches.Count} people in the TVET student list share the IC number {nric}. Ask the registry to correct it first.");
            }
            return matches.FirstOrDefault();
        }

        // Call before saving `enrollment` as Active: the person's other Active enrollments become Graduated (for example a
        // K-Youth graduate who starts SKM). Returns what changed, for the page to show, or null when nothing did.
        public static async Task<string?> GraduateOtherActive(ApplicationDbContext db, TVETEnrollment enrollment, Guid? userId)
        {
            if (enrollment.Status != TVETConstants.EnrollmentStatus_Active || enrollment.TVETStudentId == 0)
            {
                return null;
            }

            var others = await db.TVETEnrollments
                .Where(e => e.TVETStudentId == enrollment.TVETStudentId && e.Id != enrollment.Id && e.Status == TVETConstants.EnrollmentStatus_Active)
                .ToListAsync();
            if (!others.Any())
            {
                return null;
            }

            var names = new List<string>();
            foreach (var other in others)
            {
                other.Status = TVETConstants.EnrollmentStatus_Graduated;
                other.UpdatedByUserId = userId;
                other.UpdatedDate = DateTime.UtcNow.AddHours(8);
                names.Add(await ProgrammeName(db, other));
            }
            return $"Their other Active enrollment ({string.Join(", ", names)}) is now Graduated.";
        }

        // Where an enrollment sits on the programme ladder (TVETConstants.Programmes_InOrder): its SKM / DKM programme's
        // module, else K-Youth when its TVET programme is K-Youth. Null for any other TVET programme.
        public static string? Level(string? skmdkmModule, string? tvetProgrammeCode)
        {
            if (!string.IsNullOrEmpty(skmdkmModule))
            {
                return skmdkmModule;
            }
            return string.Equals(tvetProgrammeCode?.Trim(), TVETConstants.ProgrammeCode_KYouth, StringComparison.OrdinalIgnoreCase)
                ? TVETConstants.Programme_KYouth
                : null;
        }

        // 1 for K-Youth, 2 for SKM, 3 for DKM; 0 for anything else.
        public static int LevelRank(string? level)
        {
            var index = TVETConstants.Programmes_InOrder.ToList().IndexOf(level ?? string.Empty);
            return index + 1;
        }

        public static bool IsADICode(string? tvetProgrammeCode) =>
            TVETConstants.ProgrammeCodes_ADI.Any(c => string.Equals(c, tvetProgrammeCode?.Trim(), StringComparison.OrdinalIgnoreCase));

        // ADI (SLDN before 2026) is SKM and DKM, not a programme of its own. An enrollment the TVET pages or import put in
        // it takes its cohort's programme when the cohort is an SKM or DKM batch (Intake tab); otherwise it is an SKM
        // enrollment, or a DKM one when the cohort's name says DKM ("DKM B1", "ADI DKM B3"), as in the 2026-10 move.
        // Returns the SKM / DKM programme (by name the module must have exactly one active one), or null when the
        // programme isn't ADI.
        public static async Task<int?> SKMDKMProgrammeForADI(ApplicationDbContext db, int? programmeId, int? companyId)
        {
            if (programmeId == null)
            {
                return null;
            }
            var code = await db.Programmes.Where(p => p.Id == programmeId).Select(p => p.Code).FirstOrDefaultAsync();
            if (!IsADICode(code))
            {
                return null;
            }

            var cohort = companyId == null ? null : await db.TVETCompanies.Where(c => c.Id == companyId).Select(c => new { c.Name, c.SKMDKMProgrammeId }).FirstOrDefaultAsync();
            if (cohort?.SKMDKMProgrammeId != null
                && await db.SKMDKMProgrammes.AnyAsync(p => p.Id == cohort.SKMDKMProgrammeId && SKMDKMConstants.Modules_All.Contains(p.Module)))
            {
                return cohort.SKMDKMProgrammeId;
            }
            var words = (cohort?.Name ?? string.Empty).Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var module = words.Any(w => string.Equals(w, TVETConstants.CohortPrefix_DKM, StringComparison.OrdinalIgnoreCase))
                ? SKMDKMConstants.Module_DKM
                : SKMDKMConstants.Module_SKM;
            var programmes = await db.SKMDKMProgrammes.Where(p => p.Module == module && p.IsActive).Select(p => p.Id).ToListAsync();
            if (programmes.Count != 1)
            {
                throw new InvalidOperationException($"ADI students are {module} students, and {module} has {programmes.Count} active programmes. " +
                                                    "Add this student on the SKM / DKM pages, where the programme can be chosen.");
            }
            return programmes[0];
        }

        // The SKM / DKM programme's name, else the TVET programme's.
        public static async Task<string> ProgrammeName(ApplicationDbContext db, TVETEnrollment enrollment)
        {
            if (enrollment.SKMDKMProgrammeId != null)
            {
                var name = await db.SKMDKMProgrammes.Where(p => p.Id == enrollment.SKMDKMProgrammeId).Select(p => p.Name).FirstOrDefaultAsync();
                if (name != null) return name;
            }
            if (enrollment.ProgrammeId != null)
            {
                var name = await db.Programmes.Where(p => p.Id == enrollment.ProgrammeId).Select(p => p.Name).FirstOrDefaultAsync();
                if (name != null) return name;
            }
            return "another programme";
        }

        // SaveChanges, turning the database's backstops into messages a user can act on.
        public static async Task SaveAsync(ApplicationDbContext db)
        {
            try
            {
                await db.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("IX_TVETEnrollments_TVETStudentId_Active") == true)
            {
                throw new InvalidOperationException("This student was just made Active in another programme by someone else. Reload the page and try again.", ex);
            }
            catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("IX_TVETEnrollments_EduEmail") == true)
            {
                throw new InvalidOperationException("Another student already uses this login email.", ex);
            }
        }
    }
}
