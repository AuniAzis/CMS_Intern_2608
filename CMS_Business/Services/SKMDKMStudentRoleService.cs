using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CMS_Business.Services
{
    // Gives an SKM / DKM student their module's student role (SKMStudent / DKMStudent) when they sign in, from their
    // enrollment. An account qualifies when the login email (EduEmail) of an SKM or DKM enrollment is the account's email.
    // Registration and the first Google sign-in still give the role by the skm_ / dkm_ prefix. This also covers a login
    // email without the prefix, and an account made before the registry entered the student (since 2026-11-14).
    //
    // Safety rules (RolesToAdd):
    //   - Only for an email the student has proved is theirs: Google gave it, or the account's email is confirmed. Anyone
    //     can register a password account with any email, and the student pages find the student by that email.
    //   - Only for an enrollment that still needs the student pages: Pending or Rejected (registering, or sent back for
    //     correction) and Active. A Graduated, Withdraw or Terminate enrollment never gets a new role.
    //   - Only for an account whose roles are all student roles (or none), so a staff account is never made a student.
    //   - Roles are only added, never removed.
    public interface ISKMDKMStudentRoleService
    {
        // Adds the missing student roles and returns them (empty when none was added). When something was added, the
        // caller signs the user in again (SignInManager.RefreshSignInAsync) so the new role takes effect straight away.
        Task<IReadOnlyList<string>> AddMissingRoles(IdentityUser user, bool emailVerified);
    }

    public class SKMDKMStudentRoleService : ISKMDKMStudentRoleService
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ISKMStudentRepository _SKMStudentRepository;
        private readonly IDKMStudentRepository _DKMStudentRepository;

        public SKMDKMStudentRoleService(UserManager<IdentityUser> userManager,
                                        ISKMStudentRepository skmStudentRepository, IDKMStudentRepository dkmStudentRepository)
        {
            _userManager = userManager;
            _SKMStudentRepository = skmStudentRepository;
            _DKMStudentRepository = dkmStudentRepository;
        }

        // The enrollment statuses whose student gets the role (the SKM and DKM status strings are the same).
        public static readonly IReadOnlyList<string> StatusesThatGetTheRole = new List<string>
        {
            SKMConstants.StudentStatus_Pending, SKMConstants.StudentStatus_Active, SKMConstants.StudentStatus_Rejected
        };

        public async Task<IReadOnlyList<string>> AddMissingRoles(IdentityUser user, bool emailVerified)
        {
            if (!emailVerified || string.IsNullOrWhiteSpace(user.Email))
            {
                return Array.Empty<string>();
            }

            var skm = await _SKMStudentRepository.GetByEduEmail(user.Email);
            var dkm = await _DKMStudentRepository.GetByEduEmail(user.Email);
            var toAdd = RolesToAdd(await _userManager.GetRolesAsync(user),
                                   skm.Id != 0 ? skm.Status : null,
                                   dkm.Id != 0 ? dkm.Status : null);

            var added = new List<string>();
            foreach (var role in toAdd)
            {
                var result = await _userManager.AddToRoleAsync(user, role);
                if (result.Succeeded)
                {
                    added.Add(role);
                }
            }
            return added;
        }

        // Which student roles an account should get, given its current roles and the status of its SKM and DKM enrollment
        // (null when it has none).
        public static IReadOnlyList<string> RolesToAdd(IEnumerable<string> currentRoles, string? skmStatus, string? dkmStatus)
        {
            var current = currentRoles.ToList();
            var studentRoles = new[] { SKMConstants.Role_SKMStudent, DKMConstants.Role_DKMStudent };
            if (current.Any(r => !studentRoles.Contains(r)))
            {
                return Array.Empty<string>();   // a staff (or any other) account: the admin decides its roles
            }

            var toAdd = new List<string>();
            if (GetsTheRole(skmStatus) && !current.Contains(SKMConstants.Role_SKMStudent))
            {
                toAdd.Add(SKMConstants.Role_SKMStudent);
            }
            if (GetsTheRole(dkmStatus) && !current.Contains(DKMConstants.Role_DKMStudent))
            {
                toAdd.Add(DKMConstants.Role_DKMStudent);
            }
            return toAdd;
        }

        // Ignoring case, as the database does (older rows may say ACTIVE).
        private static bool GetsTheRole(string? status) =>
            status != null && StatusesThatGetTheRole.Contains(status.Trim(), StringComparer.OrdinalIgnoreCase);
    }
}
