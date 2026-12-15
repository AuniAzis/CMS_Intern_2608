// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
#nullable disable

using System;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Logging;
using System.Security.Policy;

namespace CMSWeb_Server.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class ExternalLoginModel : PageModel
    {
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IUserStore<IdentityUser> _userStore;
        private readonly IUserEmailStore<IdentityUser> _emailStore;
        private readonly IEmailSender _emailSender;
        private readonly ILogger<ExternalLoginModel> _logger;
        private readonly CMS_Business.Services.ISKMDKMStudentRoleService _studentRoleService;

        public ExternalLoginModel(
            SignInManager<IdentityUser> signInManager,
            UserManager<IdentityUser> userManager,
            IUserStore<IdentityUser> userStore,
            ILogger<ExternalLoginModel> logger,
            IEmailSender emailSender,
            CMS_Business.Services.ISKMDKMStudentRoleService studentRoleService)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _userStore = userStore;
            _emailStore = GetEmailStore();
            _logger = logger;
            _emailSender = emailSender;
            _studentRoleService = studentRoleService;
        }

        // An SKM / DKM student whose login email is on their enrollment gets their student role (SKMDKMStudentRoleService),
        // only when the account's email is the one the provider (Google) confirmed. Returns whether a role was added. A
        // problem here never stops the sign-in.
        private async Task<bool> AddStudentRoles(IdentityUser user, ExternalLoginInfo info)
        {
            try
            {
                var providerEmail = info.Principal.FindFirstValue(ClaimTypes.Email);
                var verified = !string.IsNullOrWhiteSpace(providerEmail)
                               && string.Equals(user.Email?.Trim(), providerEmail.Trim(), StringComparison.OrdinalIgnoreCase);
                var added = await _studentRoleService.AddMissingRoles(user, verified);
                if (added.Count > 0)
                {
                    _logger.LogInformation("Gave {Roles} from the student's enrollment.", string.Join(", ", added));
                }
                return added.Count > 0;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Could not check the student roles at sign-in.");
                return false;
            }
        }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        [BindProperty]
        public InputModel Input { get; set; }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        public string ProviderDisplayName { get; set; }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        public string ReturnUrl { get; set; }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        [TempData]
        public string ErrorMessage { get; set; }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        public class InputModel
        {
            /// <summary>
            ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
            ///     directly from your code. This API may change or be removed in future releases.
            /// </summary>
            [Required]
            [EmailAddress]
            public string Email { get; set; }
        }
        
        public IActionResult OnGet() => RedirectToPage("./Login");

        public IActionResult OnPost(string provider, string returnUrl = null)
        {
            // Request a redirect to the external login provider.
            var redirectUrl = Url.Page("./ExternalLogin", pageHandler: "Callback", values: new { returnUrl });
            var properties = _signInManager.ConfigureExternalAuthenticationProperties(provider, redirectUrl);
            return new ChallengeResult(provider, properties);
        }

        public async Task<IActionResult> OnGetCallbackAsync(string returnUrl = null, string remoteError = null)
        {
            returnUrl = returnUrl ?? Url.Content("~/");
            if (remoteError != null)
            {
                ErrorMessage = $"Error from external provider: {remoteError}";
                return RedirectToPage("./Login", new { ReturnUrl = returnUrl });
            }
            var info = await _signInManager.GetExternalLoginInfoAsync();
            if (info == null)
            {
                ErrorMessage = "Error loading external login information.";
                return RedirectToPage("./Login", new { ReturnUrl = returnUrl });
            }

            // Sign in the user with this external login provider if the user already has a login.
            var result = await _signInManager.ExternalLoginSignInAsync(info.LoginProvider, info.ProviderKey, isPersistent: false, bypassTwoFactor: true);
            if (result.Succeeded)
            {
                _logger.LogInformation("{Name} logged in with {LoginProvider} provider.", info.Principal.Identity.Name, info.LoginProvider);

                // An existing account: a student entered (or given a login email) after the account was made gets their
                // role now. Signing in again puts the new role in the cookie.
                var existingUser = await _userManager.FindByLoginAsync(info.LoginProvider, info.ProviderKey);
                if (existingUser != null && await AddStudentRoles(existingUser, info))
                {
                    await _signInManager.RefreshSignInAsync(existingUser);
                }
                return LocalRedirect(returnUrl);
            }
            if (result.IsLockedOut)
            {
                var lockedOutEmail = info.Principal.FindFirstValue(ClaimTypes.Email);
                return RedirectToPage("./Lockout", new { email = lockedOutEmail });
            }
            else
            {
                // If the user does not have an account, then ask the user to create an account.
                ReturnUrl = returnUrl;
                ProviderDisplayName = info.ProviderDisplayName;
                if (info.Principal.HasClaim(c => c.Type == ClaimTypes.Email))
                {
                    Input = new InputModel
                    {
                        Email = info.Principal.FindFirstValue(ClaimTypes.Email)
                    };
                }
                return Page();
            }
        }

        public async Task<IActionResult> OnPostConfirmationAsync(string returnUrl = null)
        {
            returnUrl = returnUrl ?? Url.Content("~/");
            // Get the information about the user from the external login provider
            var info = await _signInManager.GetExternalLoginInfoAsync();
            if (info == null)
            {
                ErrorMessage = "Error loading external login information during confirmation.";
                return RedirectToPage("./Login", new { ReturnUrl = returnUrl });
            }

            // An "skm_..." / "dkm_..." account must be the address Google confirmed (since 2026-12-15). Typing a student's
            // address over your own Google account would otherwise take their address, so the student could never sign up.
            var googleEmail = info.Principal.FindFirstValue(ClaimTypes.Email);
            if (Input?.Email != null
                && (CMS_DataAccess.SKMConstants.StudentRoleForEmail(Input.Email) ?? CMS_DataAccess.DKMConstants.StudentRoleForEmail(Input.Email)) != null
                && !string.Equals(Input.Email.Trim(), googleEmail?.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                ModelState.AddModelError(string.Empty,
                    "An skm_ / dkm_ address can only be used by signing in with that Google account. Sign in with Google as that address, or keep the email Google gave.");
            }

            if (ModelState.IsValid)
            {
                var user = CreateUser();

                await _userStore.SetUserNameAsync(user, Input.Email, CancellationToken.None);
                await _emailStore.SetEmailAsync(user, Input.Email, CancellationToken.None);

                var result = await _userManager.CreateAsync(user);
                if (result.Succeeded)
                {
                    result = await _userManager.AddLoginAsync(user, info);
                    if (result.Succeeded)
                    {
                        _logger.LogInformation("User created an account using {Name} provider.", info.LoginProvider);

                        // As on Register: an "skm_..." / "dkm_..." account gets SKMStudent / DKMStudent and nothing else, so the
                        // student can open their registration form and SKMAccessGuard keeps them inside the SKM/DKM module.
                        // Only for the address the provider confirmed, not one typed over it. Other accounts still wait for
                        // a role from the admin.
                        var providerEmail = info.Principal.FindFirstValue(ClaimTypes.Email);
                        var skmStudentRole = string.Equals(Input.Email, providerEmail, StringComparison.OrdinalIgnoreCase)
                            ? CMS_DataAccess.SKMConstants.StudentRoleForEmail(Input.Email) ?? CMS_DataAccess.DKMConstants.StudentRoleForEmail(Input.Email)
                            : null;
                        if (skmStudentRole != null)
                        {
                            await _userManager.AddToRoleAsync(user, skmStudentRole);
                        }
                        // And by their enrollment, for a login email without the prefix (signed in just below).
                        await AddStudentRoles(user, info);

                        var userId = await _userManager.GetUserIdAsync(user);
                        var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                        code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
                        var callbackUrl = Url.Page(
                            "/Account/ConfirmEmail",
                            pageHandler: null,
                            values: new { area = "Identity", userId = userId, code = code },
                            protocol: Request.Scheme);

                        await _emailSender.SendEmailAsync(Input.Email, "Your VA CMS account is successfully created.",
                            $"Please sign in to your account again by <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>clicking here</a>.");
                        await _emailSender.SendEmailAsync("nurul-auni.azis@vitrox.edu.my", "New user account created",
                            $"Please assign related role for new user in CMS <br/> "+Input.Email);

                        // If account confirmation is required, we need to show the link if we don't have a real email sender
                        if (_userManager.Options.SignIn.RequireConfirmedAccount)
                        {
                            return RedirectToPage("./RegisterConfirmation", new { Email = Input.Email });
                        }

                        await _signInManager.SignInAsync(user, isPersistent: false, info.LoginProvider);
                        return LocalRedirect(returnUrl);
                    }
                }
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            ProviderDisplayName = info.ProviderDisplayName;
            ReturnUrl = returnUrl;
            return Page();
        }

        private IdentityUser CreateUser()
        {
            try
            {
                return Activator.CreateInstance<IdentityUser>();
            }
            catch
            {
                throw new InvalidOperationException($"Can't create an instance of '{nameof(IdentityUser)}'. " +
                    $"Ensure that '{nameof(IdentityUser)}' is not an abstract class and has a parameterless constructor, or alternatively " +
                    $"override the external login page in /Areas/Identity/Pages/Account/ExternalLogin.cshtml");
            }
        }

        private IUserEmailStore<IdentityUser> GetEmailStore()
        {
            if (!_userManager.SupportsUserEmail)
            {
                throw new NotSupportedException("The default UI requires a user store with email support.");
            }
            return (IUserEmailStore<IdentityUser>)_userStore;
        }
    }
}
