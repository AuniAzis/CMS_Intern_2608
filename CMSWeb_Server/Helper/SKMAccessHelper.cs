using CMS_DataAccess;
using CMS_Models;
using System.Security.Claims;

namespace CMSWeb_Server.Helper
{
    /// <summary>
    /// Keeps SKM/DKM-only users inside the SKM and DKM modules. An SKM-only user is a signed-in user whose
    /// every role is SKMStudent, DKMStudent or ADI_Instructor - e.g. an SKM or DKM student, or an ADI instructor with
    /// no other CMS role, who sees no TVET page. Staff who also hold another CMS role (TVETRegistry, TVETCoordinator,
    /// Faculty, SystemAdmin...) are not restricted. Which module page a user may open is still decided by each page's
    /// [Authorize] roles. Used by Shared/SKMAccessGuard.razor and NavMenu.
    /// </summary>
    public static class SKMAccessHelper
    {
        // Where an SKM-only user lands. SKM routes start with "skm", DKM routes with "dkm".
        public const string SKMHomePath = "skm";
        public const string DKMHomePath = "dkm";

        private static readonly IReadOnlyList<string> ModuleRoles = SKMConstants.Roles_All.Concat(DKMConstants.Roles_All)
            .Append(TVETConstants.Role_ADIInstructor).ToList();

        // A user with only DKM roles lands on /dkm; everyone else on /skm.
        public static string HomePathFor(ClaimsPrincipal? user)
        {
            var roles = RolesOf(user);
            return roles.Count > 0 && roles.All(r => DKMConstants.Roles_All.Contains(r, StringComparer.OrdinalIgnoreCase))
                ? DKMHomePath
                : SKMHomePath;
        }

        public static bool IsSKMOnlyUser(ClaimsPrincipal? user)
        {
            if (user?.Identity?.IsAuthenticated != true)
            {
                return false;
            }

            var roles = RolesOf(user);
            return roles.Count > 0
                && roles.All(r => ModuleRoles.Contains(r, StringComparer.OrdinalIgnoreCase));
        }

        /// <summary>
        /// True for routes inside the SKM or DKM module: the first segment starts with "skm" or "dkm", e.g. "skm",
        /// "skmclass/edit/3", "dkmstudent", "dkmmyleave". Takes NavigationManager.ToBaseRelativePath(uri).
        /// </summary>
        public static bool IsSKMPath(string relativePath)
        {
            var path = (relativePath ?? string.Empty).Split('?', '#')[0].TrimStart('/');
            var firstSegment = path.Split('/')[0];
            return firstSegment.StartsWith(SKMHomePath, StringComparison.OrdinalIgnoreCase)
                || firstSegment.StartsWith(DKMHomePath, StringComparison.OrdinalIgnoreCase);
        }

        private static List<string> RolesOf(ClaimsPrincipal? user)
        {
            if (user == null) return new List<string>();
            var roleClaimType = (user.Identity as ClaimsIdentity)?.RoleClaimType ?? ClaimTypes.Role;
            return user.FindAll(roleClaimType).Select(c => c.Value).ToList();
        }
    }

    /// <summary>
    /// What a member of staff may do on the SKM / DKM pages (Pages/SKMDKM, and the class, attendance and student pages in
    /// Pages/SKM and Pages/DKM). Since 2026-10-28 the staff roles are one hierarchy, highest first, for every programme type
    /// (K-Youth, SKM and DKM):
    /// - TVETRegistry (and SystemAdmin): everything. Programmes, batches, CUs and classes; students, registration forms and
    ///   the import; every leave decision; sending attendance letters. Also sees the TVET pages.
    /// - TVETCoordinator: adds, changes and deletes every batch, CU and class, and sees every class's timetable, attendance,
    ///   Student Module Attendance, students, leave and letters. Like an instructor, decides leave only for the classes they
    ///   teach or whose batch they head. Also sees the TVET pages.
    /// - ADI_Instructor: only the batches and classes assigned to them (they teach the class, or head or are a buddy of its
    ///   batch): adds classes to those batches, keeps their timetable and attendance, and sees their students, leave and
    ///   letters. A head instructor also changes their programme's CUs. Leave is decided by the class's instructors and the
    ///   batch's head instructor, not by its buddies (ISKMClassRepository.GetLeaveClassIds). Sees no TVET page.
    /// TVETInstructor, the TVET module's instructor, is none of these: it opens only the Batch and CU tabs here, for the
    /// batches it heads or is a buddy of. SKM and DKM rows still come from their own modules' repositories, so the rules
    /// that differ (the letters) still apply.
    /// </summary>
    public class SKMDKMStaffAccess
    {
        // How the combined pages label which programme a row belongs to: the module names stored in Programmes.ProgrammeType.
        public const string Module_SKM = SKMDKMConstants.Module_SKM;
        public const string Module_DKM = SKMDKMConstants.Module_DKM;
        public static readonly IReadOnlyList<string> Modules_All = SKMDKMConstants.Modules_All;

        // Staff open the /skm... routes; each staff page also answers its /dkm... route.
        public const string RoutePrefix = SKMAccessHelper.SKMHomePath;

        public bool IsRegistry { get; private init; }      // SystemAdmin or TVETRegistry
        public bool IsCoordinator { get; private init; }   // TVETCoordinator
        public bool IsInstructor { get; private init; }    // ADI_Instructor

        public bool IsStaff => IsRegistry || IsCoordinator || IsInstructor;

        // Every batch, CU and class, with their students, attendance, leave and letters. An instructor sees only their own.
        public bool SeesAll => IsRegistry || IsCoordinator;

        // SKM and DKM only: the modules with their own student pages. A K-Youth programme is in neither.
        public bool Sees(string module) => IsStaff && Modules_All.Contains(module);

        // Students, registration forms, the import, every leave decision and sending attendance letters: the registry.
        public bool Manages(string module) => IsRegistry && Modules_All.Contains(module);

        // The Programme tab: the registry, for all three programme types.
        public bool ManagesProgrammeType(string? programmeType) =>
            IsRegistry && SKMDKMConstants.ProgrammeTypes_All.Contains(programmeType ?? string.Empty);
        public List<string> ManagedProgrammeTypes => SKMDKMConstants.ProgrammeTypes_All.Where(ManagesProgrammeType).ToList();

        // The Batch and CU tabs and the classes: the registry and coordinators add, change and delete them, for every
        // programme type. (An instructor adds classes to their own batches, and a head instructor changes their CUs.)
        public bool ManagesBatches(string? programmeType) =>
            SeesAll && SKMDKMConstants.ProgrammeTypes_All.Contains(programmeType ?? string.Empty);
        public List<string> BatchProgrammeTypes => SKMDKMConstants.ProgrammeTypes_All.Where(ManagesBatches).ToList();

        // The programmes this user sees, in the order the pages list them.
        public List<string> Modules => Modules_All.Where(Sees).ToList();

        // The modules this user is the registry of: they add students and programmes to these.
        public List<string> ManagedModules => Modules_All.Where(Manages).ToList();

        // Names of the active programmes (from SKMDKMProgrammeRepository.GetAll) this user may add students to.
        public List<string> ManagedProgrammes(IEnumerable<SKMDKMProgrammeDTO> programmes) =>
            programmes.Where(p => p.IsActive && Manages(p.Module)).Select(p => p.Name).ToList();

        public static SKMDKMStaffAccess For(ClaimsPrincipal user)
        {
            return new SKMDKMStaffAccess
            {
                IsRegistry = user.IsInRole("SystemAdmin") || user.IsInRole(TVETConstants.Role_TVETRegistry),
                IsCoordinator = user.IsInRole(TVETConstants.Role_TVETCoordinator),
                IsInstructor = user.IsInRole(TVETConstants.Role_ADIInstructor),
            };
        }
    }
}
