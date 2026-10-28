using CMS_DataAccess;
using CMS_Models;
using System.Security.Claims;

namespace CMSWeb_Server.Helper
{
    /// <summary>
    /// Keeps SKM/DKM-only users inside the SKM and DKM modules. An SKM-only user is a signed-in user whose
    /// every role is an SKM or DKM role (SKMStudent, SKMInstructor, SKMRegistry, DKMStudent, DKMInstructor,
    /// DKMRegistry) - e.g. an SKM or DKM student, or an instructor with no other CMS role. Staff who also hold
    /// a normal CMS role (Faculty, Registry, SystemAdmin...) are not restricted. Which module page a user may
    /// open is still decided by each page's [Authorize] roles. Used by Shared/SKMAccessGuard.razor and NavMenu.
    /// </summary>
    public static class SKMAccessHelper
    {
        // Where an SKM-only user lands. SKM routes start with "skm", DKM routes with "dkm".
        public const string SKMHomePath = "skm";
        public const string DKMHomePath = "dkm";

        private static readonly IReadOnlyList<string> ModuleRoles = SKMConstants.Roles_All.Concat(DKMConstants.Roles_All).ToList();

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
    /// What a member of staff may see on the combined SKM / DKM pages (Pages/SKMDKM), per programme. The SKM and DKM
    /// data stay in their own modules; these pages show both together, each row only when the user has that
    /// programme's role. SystemAdmin manages both.
    /// </summary>
    public class SKMDKMStaffAccess
    {
        // How the combined pages label which programme a row belongs to: the module names stored in SKMDKMProgrammes.Module.
        public const string Module_SKM = SKMDKMConstants.Module_SKM;
        public const string Module_DKM = SKMDKMConstants.Module_DKM;
        public static readonly IReadOnlyList<string> Modules_All = SKMDKMConstants.Modules_All;

        public bool SKMRegistry { get; private init; }     // SystemAdmin or SKMRegistry: every SKM record, and makes changes
        public bool DKMRegistry { get; private init; }
        public bool SKMInstructor { get; private init; }   // only their own SKM classes, read-only
        public bool DKMInstructor { get; private init; }

        public bool TVETRegistry { get; private init; }    // SystemAdmin or TVETRegistry: K-Youth programmes, batches and courses

        public bool SeesSKM => SKMRegistry || SKMInstructor;
        public bool SeesDKM => DKMRegistry || DKMInstructor;
        public bool IsRegistry => SKMRegistry || DKMRegistry;

        // SKM and DKM only: the modules with their own student pages. A K-Youth programme is in neither.
        public bool Sees(string module) => module == Module_DKM ? SeesDKM : module == Module_SKM && SeesSKM;
        public bool Manages(string module) => module == Module_DKM ? DKMRegistry : module == Module_SKM && SKMRegistry;

        // The Programme, Intake and Course tabs: each registry looks after its own programme type (SKMRegistry SKM,
        // DKMRegistry DKM, TVETRegistry K-Youth; SystemAdmin all three).
        public bool ManagesProgrammeType(string? programmeType) =>
            programmeType == SKMDKMConstants.Module_KYouth ? TVETRegistry : Manages(programmeType ?? string.Empty);
        public List<string> ManagedProgrammeTypes => SKMDKMConstants.ProgrammeTypes_All.Where(ManagesProgrammeType).ToList();

        // The programmes this user sees, in the order the pages list them.
        public List<string> Modules => Modules_All.Where(Sees).ToList();

        // The modules this user is the registry of: they add students and programmes to these.
        public List<string> ManagedModules => Modules_All.Where(Manages).ToList();

        // Names of the active programmes (from SKMDKMProgrammeRepository.GetAll) this user may add students to.
        public List<string> ManagedProgrammes(IEnumerable<SKMDKMProgrammeDTO> programmes) =>
            programmes.Where(p => p.IsActive && Manages(p.Module)).Select(p => p.Name).ToList();

        public static SKMDKMStaffAccess For(ClaimsPrincipal user)
        {
            var admin = user.IsInRole("SystemAdmin");
            return new SKMDKMStaffAccess
            {
                SKMRegistry = admin || user.IsInRole(SKMConstants.Role_SKMRegistry),
                DKMRegistry = admin || user.IsInRole(DKMConstants.Role_DKMRegistry),
                SKMInstructor = user.IsInRole(SKMConstants.Role_SKMInstructor),
                DKMInstructor = user.IsInRole(DKMConstants.Role_DKMInstructor),
                TVETRegistry = admin || user.IsInRole("TVETRegistry"),
            };
        }
    }
}
