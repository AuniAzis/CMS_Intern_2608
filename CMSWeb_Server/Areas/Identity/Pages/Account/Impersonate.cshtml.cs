using System.Security.Claims;
using CMS_Business.Repository.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CMSWeb_Server.Areas.Identity.Pages.Account
{
    // Real cookie-based "login as user" for SystemAdmin. This has to be a Razor Page (not a
    // Blazor component) because Blazor Server's SignalR circuit has already started the
    // response by the time a .razor page runs, so it can't rewrite the auth cookie.
    [Authorize]
    public class ImpersonateModel : PageModel
    {
        public const string OriginalAdminIdClaimType = "OriginalAdminUserId";
        public const string OriginalAdminEmailClaimType = "OriginalAdminEmail";
        public const string OriginalAdminNameClaimType = "OriginalAdminName";
        public const string ImpersonationLogIdClaimType = "ImpersonationLogId";

        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IUserRepository _userRepository;
        private readonly IImpersonationLogRepository _impersonationLogRepository;

        public ImpersonateModel(
            SignInManager<IdentityUser> signInManager,
            UserManager<IdentityUser> userManager,
            IUserRepository userRepository,
            IImpersonationLogRepository impersonationLogRepository)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _userRepository = userRepository;
            _impersonationLogRepository = impersonationLogRepository;
        }

        public async Task<IActionResult> OnGetStartAsync(Guid targetUserId)
        {
            if (!User.IsInRole("SystemAdmin"))
            {
                return Forbid();
            }

            // Must return to admin before impersonating someone else.
            if (User.HasClaim(c => c.Type == OriginalAdminIdClaimType))
            {
                return LocalRedirect("~/");
            }

            var adminUser = await _userManager.GetUserAsync(User);
            if (adminUser == null)
            {
                return Forbid();
            }

            if (string.Equals(adminUser.Id, targetUserId.ToString(), StringComparison.OrdinalIgnoreCase))
            {
                return LocalRedirect("~/");
            }

            var targetUser = await _userManager.FindByIdAsync(targetUserId.ToString());
            if (targetUser == null)
            {
                return LocalRedirect("~/");
            }

            var adminName = await _userRepository.GetDerivedName(new Guid(adminUser.Id));
            var targetName = await _userRepository.GetDerivedName(targetUserId);

            var logId = await _impersonationLogRepository.LogStart(
                new Guid(adminUser.Id), adminUser.Email ?? string.Empty, adminName,
                targetUserId, targetUser.Email ?? string.Empty, targetName);

            var claims = new[]
            {
                new Claim(OriginalAdminIdClaimType, adminUser.Id),
                new Claim(OriginalAdminEmailClaimType, adminUser.Email ?? string.Empty),
                new Claim(OriginalAdminNameClaimType, adminName ?? string.Empty),
                new Claim(ImpersonationLogIdClaimType, logId.ToString())
            };

            await _signInManager.SignInWithClaimsAsync(targetUser, isPersistent: false, claims);

            return LocalRedirect("~/");
        }

        public async Task<IActionResult> OnGetStopAsync()
        {
            var originalAdminIdClaim = User.FindFirst(OriginalAdminIdClaimType);
            if (originalAdminIdClaim == null)
            {
                return LocalRedirect("~/");
            }

            var logIdClaim = User.FindFirst(ImpersonationLogIdClaimType);
            if (logIdClaim != null && int.TryParse(logIdClaim.Value, out var logId))
            {
                await _impersonationLogRepository.LogEnd(logId);
            }

            var adminUser = await _userManager.FindByIdAsync(originalAdminIdClaim.Value);
            if (adminUser == null)
            {
                await _signInManager.SignOutAsync();
                return LocalRedirect("~/");
            }

            await _signInManager.SignInAsync(adminUser, isPersistent: false);

            return LocalRedirect("~/");
        }
    }
}
