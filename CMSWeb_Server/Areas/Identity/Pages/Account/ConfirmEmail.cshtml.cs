// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
#nullable disable

using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Logging;

namespace CMSWeb_Server.Areas.Identity.Pages.Account
{
    public class ConfirmEmailModel : PageModel
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IDataProtectionProvider _dataProtectionProvider;
        private readonly ILogger<ConfirmEmailModel> _logger;

        public ConfirmEmailModel(UserManager<IdentityUser> userManager, IDataProtectionProvider dataProtectionProvider, ILogger<ConfirmEmailModel> logger)
        {
            _userManager = userManager;
            _dataProtectionProvider = dataProtectionProvider;
            _logger = logger;
        }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        [TempData]
        public string StatusMessage { get; set; }
        public async Task<IActionResult> OnGetAsync(string userId, string code)
        {
            if (userId == null || code == null)
            {
                return RedirectToPage("/Index");
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return NotFound($"Unable to load user with ID '{userId}'.");
            }

            code = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code));

            // TEMPORARY DIAGNOSTICS: ConfirmEmailAsync's underlying DataProtectorTokenProvider
            // swallows the real validation failure reason and just returns false. This replicates
            // its internal checks so a failed confirmation logs WHY (key-ring mismatch vs expired
            // vs userId/purpose mismatch vs security-stamp mismatch). Remove once root-caused.
            DiagnoseEmailConfirmationToken(userId, code, user);

            var result = await _userManager.ConfirmEmailAsync(user, code);
            StatusMessage = result.Succeeded ? "Thank you for confirming your email." : "Error confirming your email.";
            return Page();
        }

        private void DiagnoseEmailConfirmationToken(string userId, string token, IdentityUser user)
        {
            try
            {
                // Same protector purpose DataProtectorTokenProvider<IdentityUser> uses internally.
                var protector = _dataProtectionProvider.CreateProtector(
                    typeof(DataProtectorTokenProvider<IdentityUser>).FullName);

                byte[] unprotectedData;
                try
                {
                    unprotectedData = protector.Unprotect(Convert.FromBase64String(token));
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex,
                        "ConfirmEmail diagnostic: token failed to UNPROTECT for user {UserId} - likely a Data " +
                        "Protection key-ring mismatch (app restart or scale-out instance without persisted keys) " +
                        "between token issuance and this request.", userId);
                    return;
                }

                using var ms = new MemoryStream(unprotectedData);
                using var reader = new BinaryReader(ms, Encoding.Unicode);
                var creationTime = new DateTimeOffset(reader.ReadInt64(), TimeSpan.Zero);
                var lifespan = TimeSpan.FromDays(1); // Identity default DataProtectionTokenProviderOptions.TokenLifespan
                var expirationTime = creationTime + lifespan;
                var tokenUserId = reader.ReadString();
                var purpose = reader.ReadString();
                var stamp = reader.ReadString();

                _logger.LogWarning(
                    "ConfirmEmail diagnostic for user {UserId}: unprotected OK. tokenCreated={Created:o} " +
                    "expires={Expires:o} now={Now:o} expired={Expired} userIdMatches={UserIdMatches} " +
                    "purpose={Purpose} purposeMatches={PurposeMatches} stampMatches={StampMatches}",
                    userId, creationTime, expirationTime, DateTimeOffset.UtcNow, expirationTime < DateTimeOffset.UtcNow,
                    tokenUserId == userId, purpose, purpose == "EmailConfirmation", stamp == user.SecurityStamp);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "ConfirmEmail diagnostic: unexpected error inspecting token for user {UserId}.", userId);
            }
        }
    }
}
