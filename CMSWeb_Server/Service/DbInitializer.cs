using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using CMS_Common;
using CMS_DataAccess.Data;
using CMSWeb_Server.Service.IService;

namespace CMSWeb_Server.Service
{
    public class DbInitializer : IDbInitializer
    {

        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ApplicationDbContext _db;
        public DbInitializer( UserManager<IdentityUser> userManager, 
            RoleManager<IdentityRole> roleManager,
            ApplicationDbContext db)
        {
            _db = db;
            _roleManager = roleManager;
            _userManager = userManager;
        }

        public void Initialize()
        {
            try
            {
                if (_db.Database.GetPendingMigrations().Count()>0)
                {
                    _db.Database.Migrate();
                }

                //// Add roles, if not already existed.
                //if (!_roleManager.RoleExistsAsync(SD.Role_Admin).GetAwaiter().GetResult())
                //{
                //    _roleManager.CreateAsync(new IdentityRole(SD.Role_Admin)).GetAwaiter().GetResult();
                //}
                //if (!_roleManager.RoleExistsAsync(SD.Role_Customer).GetAwaiter().GetResult())
                //{
                //    _roleManager.CreateAsync(new IdentityRole(SD.Role_Customer)).GetAwaiter().GetResult();
                //}
                //if (!_roleManager.RoleExistsAsync(SD.Role_Student).GetAwaiter().GetResult())
                //{
                //    _roleManager.CreateAsync(new IdentityRole(SD.Role_Student)).GetAwaiter().GetResult();
                //}
                //if (!_roleManager.RoleExistsAsync(SD.Role_Librarian).GetAwaiter().GetResult())
                //{
                //    _roleManager.CreateAsync(new IdentityRole(SD.Role_Librarian)).GetAwaiter().GetResult();
                //}
                //if (!_roleManager.RoleExistsAsync(SD.Role_Staff).GetAwaiter().GetResult())
                //{
                //    _roleManager.CreateAsync(new IdentityRole(SD.Role_Staff)).GetAwaiter().GetResult();
                //}
                //if (!_roleManager.RoleExistsAsync(SD.Role_Faculty).GetAwaiter().GetResult())
                //{
                //    _roleManager.CreateAsync(new IdentityRole(SD.Role_Faculty)).GetAwaiter().GetResult();
                //}
                //if (!_roleManager.RoleExistsAsync(SD.Role_SystemAdmin).GetAwaiter().GetResult())
                //{
                //    _roleManager.CreateAsync(new IdentityRole(SD.Role_SystemAdmin)).GetAwaiter().GetResult();
                //}
                //if (!_roleManager.RoleExistsAsync(SD.Role_Alumnus).GetAwaiter().GetResult())
                //{
                //    _roleManager.CreateAsync(new IdentityRole(SD.Role_Alumnus)).GetAwaiter().GetResult();
                //}
                //if (!_roleManager.RoleExistsAsync(SD.Role_Parent).GetAwaiter().GetResult())
                //{
                //    _roleManager.CreateAsync(new IdentityRole(SD.Role_Parent)).GetAwaiter().GetResult();
                //}
                //if (!_roleManager.RoleExistsAsync(SD.Role_Coach).GetAwaiter().GetResult())
                //{
                //    _roleManager.CreateAsync(new IdentityRole(SD.Role_Coach)).GetAwaiter().GetResult();
                //}
                //if (!_roleManager.RoleExistsAsync(SD.Role_TeachingAsistant).GetAwaiter().GetResult())
                //{
                //    _roleManager.CreateAsync(new IdentityRole(SD.Role_TeachingAsistant)).GetAwaiter().GetResult();
                //}
                //if (!_roleManager.RoleExistsAsync(SD.Role_Intern).GetAwaiter().GetResult())
                //{
                //    _roleManager.CreateAsync(new IdentityRole(SD.Role_Intern)).GetAwaiter().GetResult();
                //}
                //if (!_roleManager.RoleExistsAsync(SD.Role_VisitingFaculty).GetAwaiter().GetResult())
                //{
                //    _roleManager.CreateAsync(new IdentityRole(SD.Role_VisitingFaculty)).GetAwaiter().GetResult();
                //}
                //if (!_roleManager.RoleExistsAsync(SD.Role_Marketing).GetAwaiter().GetResult())
                //{
                //    _roleManager.CreateAsync(new IdentityRole(SD.Role_Marketing)).GetAwaiter().GetResult();
                //}
                //if (!_roleManager.RoleExistsAsync(SD.Role_Counseling).GetAwaiter().GetResult())
                //{
                //    _roleManager.CreateAsync(new IdentityRole(SD.Role_Counseling)).GetAwaiter().GetResult();
                //}
                //if (!_roleManager.RoleExistsAsync(SD.Role_Apprentice).GetAwaiter().GetResult())
                //{
                //    _roleManager.CreateAsync(new IdentityRole(SD.Role_Apprentice)).GetAwaiter().GetResult();
                //}
                //if (!_roleManager.RoleExistsAsync(SD.Role_Registry).GetAwaiter().GetResult())
                //{
                //    _roleManager.CreateAsync(new IdentityRole(SD.Role_Registry)).GetAwaiter().GetResult();
                //}
                //if (!_roleManager.RoleExistsAsync(SD.Role_Finance).GetAwaiter().GetResult())
                //{
                //    _roleManager.CreateAsync(new IdentityRole(SD.Role_Finance)).GetAwaiter().GetResult();
                //}
                //if (!_roleManager.RoleExistsAsync(SD.Role_Bursary).GetAwaiter().GetResult())
                //{
                //    _roleManager.CreateAsync(new IdentityRole(SD.Role_Bursary)).GetAwaiter().GetResult();
                //}
                //if (!_roleManager.RoleExistsAsync(SD.Role_HOP).GetAwaiter().GetResult())
                //{
                //    _roleManager.CreateAsync(new IdentityRole(SD.Role_HOP)).GetAwaiter().GetResult();
                //}
                //if (!_roleManager.RoleExistsAsync(SD.Role_Facility).GetAwaiter().GetResult())
                //{
                //    _roleManager.CreateAsync(new IdentityRole(SD.Role_Facility)).GetAwaiter().GetResult();
                //}
                //if (!_roleManager.RoleExistsAsync(SD.Role_MIS).GetAwaiter().GetResult())
                //{
                //    _roleManager.CreateAsync(new IdentityRole(SD.Role_MIS)).GetAwaiter().GetResult();
                //}
                //if (!_roleManager.RoleExistsAsync(SD.Role_ExtFac).GetAwaiter().GetResult())
                //{
                //    _roleManager.CreateAsync(new IdentityRole(SD.Role_ExtFac)).GetAwaiter().GetResult();
                //}
                //if (!_roleManager.RoleExistsAsync(SD.Role_CollageAdmin).GetAwaiter().GetResult())
                //{
                //    _roleManager.CreateAsync(new IdentityRole(SD.Role_CollageAdmin)).GetAwaiter().GetResult();
                //}
                //if (!_roleManager.RoleExistsAsync(SD.Role_ExtFinance).GetAwaiter().GetResult())
                //{
                //    _roleManager.CreateAsync(new IdentityRole(SD.Role_ExtFinance)).GetAwaiter().GetResult();
                //}
                //if (!_roleManager.RoleExistsAsync(SD.Role_TVETInstructor).GetAwaiter().GetResult())
                //{
                //    _roleManager.CreateAsync(new IdentityRole(SD.Role_TVETInstructor)).GetAwaiter().GetResult();
                //}
                //if (!_roleManager.RoleExistsAsync(SD.Role_TVETRegistry).GetAwaiter().GetResult())
                //{
                //    _roleManager.CreateAsync(new IdentityRole(SD.Role_TVETRegistry)).GetAwaiter().GetResult();
                //}
                //if (!_roleManager.RoleExistsAsync(SD.Role_HOS).GetAwaiter().GetResult())
                //{
                //    _roleManager.CreateAsync(new IdentityRole(SD.Role_HOS)).GetAwaiter().GetResult();
                //}


                //adduser("chee-kong.low@vitrox.com", "pa**w0rd", SD.Role_Admin);

                //adduser("chin-hui.lim@vitrox.com", "$Vitrox$", SD.Role_Librarian);
                //addrole("chin-hui.lim@vitrox.com", SD.Role_Staff);

                //adduser("xiang-ting.ui@vitrox.com", "$Vitrox$", SD.Role_Staff);
                //adduser("shao-wan.lee@vitrox.com", "$Vitrox$", SD.Role_Staff);
                //adduser("keng-hao.moo@vitrox.com", "$Vitrox$", SD.Role_Staff);
                //adduser("mei-xuan.kam@vitrox.com", "$Vitrox$", SD.Role_Staff);
                //adduser("sen-hao.daryl-wee@vitrox.com", "$Vitrox$", SD.Role_Staff);
                //adduser("seang-chun.timothy-chong@vitrox.com", "$Vitrox$", SD.Role_Staff);
                //adduser("chia-hui.nah@vitrox.com", "$Vitrox$", SD.Role_Staff);
                //adduser("luqman-hakim.zainal-abidin@vitrox.com", "$Vitrox$", SD.Role_Staff);
                //adduser("zhi-wei.ng@vitrox.com", "$Vitrox$", SD.Role_Staff);
                //adduser("chin-ho.goh@vitrox.com", "$Vitrox$", SD.Role_Staff);
                //adduser("sheue-hui.lim@vitrox.com", "$Vitrox$", SD.Role_Staff);
                //adduser("loke-kean.koay@vitrox.com", "$Vitrox$", SD.Role_Staff);
                //adduser("swit-yie.chong@vitrox.com", "$Vitrox$", SD.Role_Staff);
                //adduser("wei-neng.vernoon-ang@vitrox.com", "$Vitrox$", SD.Role_Staff);
                //adduser("aun-naa.sung@vitrox.com", "$Vitrox$", SD.Role_Staff);


            }
            catch (Exception ex)
            {

            }
        }

        private void adduser(string email, string pw, string role)
        {
            IdentityUser user = new()
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };
            var u = _userManager.FindByEmailAsync(user.Email).GetAwaiter().GetResult();
            if (u == null)
            {
                _userManager.CreateAsync(user, pw).GetAwaiter().GetResult(); // password must meet requirement stated in builder.Services.Configure<IdentityOptions> in Program.cs.
                _userManager.AddToRoleAsync(user, role).GetAwaiter().GetResult();
            }

        }

        private void addrole(string email, string role)
        {
            var u = _userManager.FindByEmailAsync(email).GetAwaiter().GetResult();
            if (u != null)
            {
                var roles = _userManager.GetRolesAsync(u).GetAwaiter().GetResult();
                if (roles != null)
                {
                    if(!roles.Contains(role))
                        _userManager.AddToRoleAsync(u, role).GetAwaiter().GetResult();
                }
            }
        }
    }
}
