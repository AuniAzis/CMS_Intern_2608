// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
#nullable disable

using System.Linq;
using System.Threading.Tasks;
using CMS_Business.Repository.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CMSWeb_Server.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class LockoutModel : PageModel
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IStudentFinanceSuspensionRepository _studentFinanceSuspensionRepository;

        public LockoutModel(
            IStudentRepository studentRepository,
            IStudentFinanceSuspensionRepository studentFinanceSuspensionRepository)
        {
            _studentRepository = studentRepository;
            _studentFinanceSuspensionRepository = studentFinanceSuspensionRepository;
        }

        /// <summary>
        ///     Specific reason the account was locked out, when it can be determined (e.g. unpaid tuition fee
        ///     suspension). Null falls back to the generic "contact administrator" message.
        /// </summary>
        public string Reason { get; set; }

        public async Task OnGetAsync(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                return;
            }

            var student = await _studentRepository.GetByStudentVitroxEmail(email);
            if (student == null)
            {
                return;
            }

            var suspensions = await _studentFinanceSuspensionRepository.GetByStudentId(student.Id);
            var latest = suspensions.FirstOrDefault();
            if (latest != null && latest.Action == "Suspended")
            {
                Reason = $"Your account has been suspended due to unpaid tuition fees for the {latest.SemesterName ?? "current"} semester.";
                if (!string.IsNullOrWhiteSpace(latest.Remarks))
                {
                    Reason += $" ({latest.Remarks})";
                }
            }
        }
    }
}
