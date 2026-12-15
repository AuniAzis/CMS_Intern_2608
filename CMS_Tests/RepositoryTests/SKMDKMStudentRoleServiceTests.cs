using CMS_Business.Services;
using Microsoft.AspNetCore.Identity;

namespace CMS_UnitTests.RepositoryTests
{
    // Signing in gives an SKM / DKM student their module's student role from their enrollment (the login email on it),
    // only for a verified email, a current enrollment and an account that holds nothing but student roles.
    public class SKMDKMStudentRoleServiceTests
    {
        private const string Email = "ali@vitrox.edu.my";   // a login email without the skm_ / dkm_ prefix

        [Theory]
        [InlineData("Active")]
        [InlineData("Pending")]     // registering
        [InlineData("Rejected")]    // sent back for correction: still needs the registration form
        [InlineData("ACTIVE")]      // older rows, compared as the database does
        public void RolesToAdd_GivesTheModuleRole_ForACurrentEnrollment(string status)
        {
            SKMDKMStudentRoleService.RolesToAdd(new string[0], status, null).Should().Equal(SKMConstants.Role_SKMStudent);
            SKMDKMStudentRoleService.RolesToAdd(new string[0], null, status).Should().Equal(DKMConstants.Role_DKMStudent);
        }

        [Theory]
        [InlineData("Graduated")]
        [InlineData("Withdraw")]
        [InlineData("Terminate")]
        public void RolesToAdd_GivesNothing_ForAFinishedEnrollment(string status)
        {
            SKMDKMStudentRoleService.RolesToAdd(new string[0], status, status).Should().BeEmpty();
        }

        [Fact]
        public void RolesToAdd_OnlyAddsWhatIsMissing_AndNeverTouchesAStaffAccount()
        {
            using (new AssertionScope())
            {
                // An SKM student with a DKM enrollment now: keeps SKMStudent and gets DKMStudent.
                SKMDKMStudentRoleService.RolesToAdd(new[] { SKMConstants.Role_SKMStudent }, "Graduated", "Active")
                    .Should().Equal(DKMConstants.Role_DKMStudent);
                SKMDKMStudentRoleService.RolesToAdd(new[] { SKMConstants.Role_SKMStudent }, "Active", null).Should().BeEmpty();

                // Any other role: the admin decides, so a staff account is never made a student.
                SKMDKMStudentRoleService.RolesToAdd(new[] { "ADI_Instructor" }, "Active", null).Should().BeEmpty();
                SKMDKMStudentRoleService.RolesToAdd(new[] { "Customer" }, "Active", null).Should().BeEmpty();
                SKMDKMStudentRoleService.RolesToAdd(new[] { SKMConstants.Role_SKMStudent, "SystemAdmin" }, null, "Active").Should().BeEmpty();

                SKMDKMStudentRoleService.RolesToAdd(new string[0], null, null).Should().BeEmpty();
            }
        }

        [Fact]
        public async Task AddMissingRoles_AddsTheRole_ForAVerifiedEmailOnAnActiveEnrollment()
        {
            var (service, userManager, _) = Build(skmStatus: "Active");
            var user = new IdentityUser { Email = Email };

            var added = await service.AddMissingRoles(user, emailVerified: true);

            added.Should().Equal(SKMConstants.Role_SKMStudent);
            userManager.Verify(m => m.AddToRoleAsync(user, SKMConstants.Role_SKMStudent), Times.Once);
        }

        [Fact]
        public async Task AddMissingRoles_DoesNothing_ForAnUnverifiedEmail()
        {
            // Anyone can register a password account with a student's email: it must confirm the email first.
            var (service, userManager, skmRepository) = Build(skmStatus: "Active");

            var added = await service.AddMissingRoles(new IdentityUser { Email = Email }, emailVerified: false);

            added.Should().BeEmpty();
            userManager.Verify(m => m.AddToRoleAsync(It.IsAny<IdentityUser>(), It.IsAny<string>()), Times.Never);
            skmRepository.Verify(r => r.GetByEduEmail(It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task AddMissingRoles_DoesNothing_WhenNoEnrollmentHasTheEmail()
        {
            var (service, userManager, _) = Build(skmStatus: null);

            var added = await service.AddMissingRoles(new IdentityUser { Email = Email }, emailVerified: true);

            added.Should().BeEmpty();
            userManager.Verify(m => m.AddToRoleAsync(It.IsAny<IdentityUser>(), It.IsAny<string>()), Times.Never);
        }

        // A service whose SKM enrollment (when skmStatus is set) has the test email, with no DKM enrollment and no roles yet.
        private static (SKMDKMStudentRoleService, Mock<UserManager<IdentityUser>>, Mock<ISKMStudentRepository>) Build(string? skmStatus)
        {
            var userManager = new Mock<UserManager<IdentityUser>>(Mock.Of<IUserStore<IdentityUser>>(), null, null, null, null, null, null, null, null);
            userManager.Setup(m => m.GetRolesAsync(It.IsAny<IdentityUser>())).ReturnsAsync(new List<string>());
            userManager.Setup(m => m.AddToRoleAsync(It.IsAny<IdentityUser>(), It.IsAny<string>())).ReturnsAsync(IdentityResult.Success);

            var skm = new Mock<ISKMStudentRepository>();
            skm.Setup(r => r.GetByEduEmail(Email))
               .ReturnsAsync(skmStatus == null ? new SKMStudentDTO() : new SKMStudentDTO { Id = 7, Status = skmStatus, EduEmail = Email });
            var dkm = new Mock<IDKMStudentRepository>();
            dkm.Setup(r => r.GetByEduEmail(It.IsAny<string>())).ReturnsAsync(new DKMStudentDTO());

            return (new SKMDKMStudentRoleService(userManager.Object, skm.Object, dkm.Object), userManager, skm);
        }
    }
}
