using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Globalization;
using System.Text.RegularExpressions;

using CMS_Business.Repository.IRepository;
using CMS_DataAccess.Data;
using CMS_Models;
using CMS_DataAccess.Dapper.DataDataAccess;
using Microsoft.AspNetCore.Identity; // for ISqlDataAccess

namespace CMS_Business.Repository
{
    /// <summary>
    /// This repository accesses AspNetUser information directly through ApplicationDbContext.
    /// </summary>
    public class UserRepository : IUserRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory; // Factory for creating ApplicationDbContext instances
        private readonly IMapper _mapper;
        private readonly ISqlDataAccess _db;
        private readonly UserManager<IdentityUser> _userManager;


        public UserRepository(
            IDbContextFactory<ApplicationDbContext> contextFactory,
            IMapper mapper,
            ISqlDataAccess db)
        {
            _contextFactory = contextFactory;
            _mapper = mapper;
            _db = db;
        }

        public async Task<string> GetDerivedName(Guid userId)
        {
            using var context = _contextFactory.CreateDbContext();
            var user = await context.Users.FindAsync(userId.ToString());
            if (user == null)
            {
                return "";
            }
            else
            {
                return ConvertEmailToFullName(user.Email);
            }
        }

        public List<UserLookup> GetAllUsers()
        {
            using var context = _contextFactory.CreateDbContext();
            var users = context.Users.ToList();

            var userList = users.Select(u => new UserLookup
            {
                UserId = new Guid(u.Id),
                OwnedByUserId = new Guid(u.Id),
                AssignedToUserId = new Guid(u.Id),
                CreatedByUserId = new Guid(u.Id),
                LecturerId = new Guid(u.Id),
                SecondMarkerId = new Guid(u.Id),
                SecondLecturerId = new Guid(u.Id),
                CoachId = new Guid(u.Id),
                HOPId = new Guid(u.Id),
                HOSId = new Guid(u.Id),
                AspNetUserId_PIC = new Guid(u.Id),
                AspNetUserId_Manager = new Guid(u.Id),
                Email = u.Email,
                DerivedName = ConvertEmailToFullName(u.Email)
            }).OrderBy(u => u.DerivedName).ToList();

            return userList;
        }

        public List<UserRoleLookup> GetAllRoles()
        {
            using var context = _contextFactory.CreateDbContext();
            var roles = context.Roles.ToList();

            var roleList = roles.Select(r => new UserRoleLookup
            {
                RoleId = new Guid(r.Id),
                AspNetRoleId = new Guid(r.Id),
                Name = r.Name
            }).OrderBy(r => r.Name).ToList();

            return roleList;
        }

        public async Task<IEnumerable<UserRoleDTO>> GetAllUserRoleDTO()
        {
            using var context = _contextFactory.CreateDbContext();
            var userRoles = from user in context.Users
                            join userRole in context.UserRoles on user.Id equals userRole.UserId
                            join role in context.Roles on userRole.RoleId equals role.Id
                            select new UserRoleDTO
                            {
                                Id = Guid.NewGuid().ToString(),
                                UserId = new Guid(user.Id),
                                RoleId = new Guid(role.Id),
                                UserEmail = user.Email,
                                RoleName = role.Name
                            };

            return await userRoles.ToListAsync();
        }

        public async Task Create(Guid userId, Guid roleId)
        {
            using var context = _contextFactory.CreateDbContext();

            // Check if the user-role assignment already exists
            var exists = await context.UserRoles.AnyAsync(ur => ur.UserId == userId.ToString() && ur.RoleId == roleId.ToString());
            if (!exists)
            {
                var userRole = new Microsoft.AspNetCore.Identity.IdentityUserRole<string>
                {
                    UserId = userId.ToString(),
                    RoleId = roleId.ToString()
                };
                context.UserRoles.Add(userRole);
                await context.SaveChangesAsync();
            }
        }

        // Dapper version
        public async Task CreateWithDapper(UserRoleDTO dto)
        {
            await _db.SaveData("dbo.[AddRoleToUserWithIds]",
                new { dto.UserId, dto.RoleId });
        }

        public async Task Delete(Guid userId, string roleName)
        {
            using var context = _contextFactory.CreateDbContext();

            var role = await context.Roles.FirstOrDefaultAsync(r => r.Name == roleName);
            if (role != null)
            {
                var userRole = await context.UserRoles.FirstOrDefaultAsync(ur => ur.UserId == userId.ToString() && ur.RoleId == role.Id);
                if (userRole != null)
                {
                    context.UserRoles.Remove(userRole);
                    await context.SaveChangesAsync();
                }
            }
        }

        private string ConvertEmailToFullName(string email)
        {
            if (!string.IsNullOrEmpty(email))
            {
                // Regex pattern to match and capture names with hyphens and dots
                var match = Regex.Match(email, @"^(?:tr_|st_)?([\w.-]+)@vitrox\.(edu\.my|com)$");
                if (match.Success)
                {
                    var fullName = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(match.Groups[1].Value.Replace(".", " ").Replace("-", " "));
                    return fullName;
                }
            }

            return "Authenticated User";
        }

        public async Task<string> GetEmail(Guid userId)
        {
            using var context = _contextFactory.CreateDbContext();
            var user = await context.Users.FindAsync(userId.ToString());
            if (user == null)
            {
                return "";
            }
            else
            {
                return user.Email;
            }
        }

        public async Task<string> GetInitialEmail(Guid userId)
        {
            using var context = _contextFactory.CreateDbContext();
            var user = await context.Users.FindAsync(userId.ToString());
            if (user == null)
            {
                return "";
            }
            else
            {
                string email = user.Email;
                string[] parts = email.Split('@');
                if (parts.Length >= 1)
                {
                    string namePart = parts[0];
                    return namePart;
                }
                else
                {
                    return "";
                }
            }
        }

        public async Task<Guid> GetGuidByEmail(string userEmail)
        {
            using var context = _contextFactory.CreateDbContext();
            var user = await context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);
            if (user == null)
            {
                return Guid.Empty;
            }
            else
            {
                if (Guid.TryParse(user.Id, out Guid userId))
                {
                    return userId;
                }
                else
                {
                    // Handle the case when the user.Id cannot be parsed as a Guid.
                    return Guid.Empty;
                }
            }
        }

        public List<Microsoft.AspNetCore.Identity.IdentityUser> GetAllActiveUser()
        {
            using var context = _contextFactory.CreateDbContext();
            var activeUsers = context.Users.Where(user => !user.LockoutEnabled).ToList();

            return activeUsers;
        }

        public async Task<List<UserLookup>> GetAllLecturerAsync()
        {
            using var context = _contextFactory.CreateDbContext();

            var lecturerRole = await context.Roles.FirstOrDefaultAsync(r => r.Name == "Faculty");
            if (lecturerRole == null)
            {
                return new List<UserLookup>();
            }

            var userRoles = context.UserRoles.Where(ur => ur.RoleId == lecturerRole.Id).ToList();
            var userIds = userRoles.Select(ur => ur.UserId).ToList();

            var users = context.Users.Where(u => userIds.Contains(u.Id)).ToList();

            var userLookupList = users.Select(user => new UserLookup
            {
                UserId = new Guid(user.Id),
                LecturerId = new Guid(user.Id),
                SecondLecturerId = new Guid(user.Id),
                InstructorId = new Guid(user.Id),
                SecondMarkerId = new Guid(user.Id),
                CoachId = new Guid(user.Id),
                HOPId = new Guid(user.Id),
                Email = user.Email,
                DerivedName = ConvertEmailToFullName(user.Email)
            }).OrderBy(x => x.DerivedName).ToList();

            return userLookupList;
        }
        
        public async Task<List<UserLookup>> GetAllInstructor()
        {
            using var context = _contextFactory.CreateDbContext();

            var lecturerRole = await context.Roles.FirstOrDefaultAsync(r => r.Name == "TVETInstructor");
            if (lecturerRole == null)
            {
                return new List<UserLookup>();
            }

            var userRoles = context.UserRoles.Where(ur => ur.RoleId == lecturerRole.Id).ToList();
            var userIds = userRoles.Select(ur => ur.UserId).ToList();

            var users = context.Users.Where(u => userIds.Contains(u.Id)).ToList();

            var userLookupList = users.Select(user => new UserLookup
            {
                UserId = new Guid(user.Id),
                LecturerId = new Guid(user.Id),
                SecondLecturerId = new Guid(user.Id),
                InstructorId = new Guid(user.Id),
                SecondMarkerId = new Guid(user.Id),
                CoachId = new Guid(user.Id),
                HOPId = new Guid(user.Id),
                Email = user.Email,
                DerivedName = ConvertEmailToFullName(user.Email)
            }).OrderBy(x => x.DerivedName).ToList();

            return userLookupList;
        }

        // Users holding the SKMInstructor role, for the SKM class instructor dropdown.
        public async Task<List<UserLookup>> GetAllSKMInstructorAsync()
        {
            using var context = _contextFactory.CreateDbContext();

            var instructorRole = await context.Roles.FirstOrDefaultAsync(r => r.Name == CMS_DataAccess.SKMConstants.Role_SKMInstructor);
            if (instructorRole == null)
            {
                return new List<UserLookup>();
            }

            var userIds = await context.UserRoles.Where(ur => ur.RoleId == instructorRole.Id).Select(ur => ur.UserId).ToListAsync();
            var users = await context.Users.Where(u => userIds.Contains(u.Id)).ToListAsync();

            return users.Select(user => new UserLookup
            {
                UserId = new Guid(user.Id),
                InstructorId = new Guid(user.Id),
                Email = user.Email,
                DerivedName = ConvertEmailToFullName(user.Email)
            }).OrderBy(x => x.DerivedName).ToList();
        }

        // Users holding the DKMInstructor role, for the DKM class instructor dropdown.
        public async Task<List<UserLookup>> GetAllDKMInstructorAsync()
        {
            using var context = _contextFactory.CreateDbContext();

            var instructorRole = await context.Roles.FirstOrDefaultAsync(r => r.Name == CMS_DataAccess.DKMConstants.Role_DKMInstructor);
            if (instructorRole == null)
            {
                return new List<UserLookup>();
            }

            var userIds = await context.UserRoles.Where(ur => ur.RoleId == instructorRole.Id).Select(ur => ur.UserId).ToListAsync();
            var users = await context.Users.Where(u => userIds.Contains(u.Id)).ToListAsync();

            return users.Select(user => new UserLookup
            {
                UserId = new Guid(user.Id),
                InstructorId = new Guid(user.Id),
                Email = user.Email,
                DerivedName = ConvertEmailToFullName(user.Email)
            }).OrderBy(x => x.DerivedName).ToList();
        }

        // Who can be a batch's head instructor or buddy (SKM / DKM Intake tab): users holding SKMInstructor, DKMInstructor or
        // TVETInstructor, each listed once. A head instructor manages their programme's courses in the Course tab.
        public async Task<List<UserLookup>> GetAllTVETBatchStaffAsync()
        {
            using var context = _contextFactory.CreateDbContext();

            var roleNames = new[] { CMS_DataAccess.SKMConstants.Role_SKMInstructor, CMS_DataAccess.DKMConstants.Role_DKMInstructor, "TVETInstructor" };
            var roleIds = await context.Roles.Where(r => roleNames.Contains(r.Name)).Select(r => r.Id).ToListAsync();
            var userIds = await context.UserRoles.Where(ur => roleIds.Contains(ur.RoleId)).Select(ur => ur.UserId).Distinct().ToListAsync();
            var users = await context.Users.Where(u => userIds.Contains(u.Id)).ToListAsync();

            return users.Select(user => new UserLookup
            {
                UserId = new Guid(user.Id),
                InstructorId = new Guid(user.Id),
                Email = user.Email,
                DerivedName = ConvertEmailToFullName(user.Email)
            }).OrderBy(x => x.DerivedName).ToList();
        }

        public async Task<List<UserLookup>> GetAllTVETLecturerAsync()
        {
            using var context = _contextFactory.CreateDbContext();

            var lecturerRole = await context.Roles.FirstOrDefaultAsync(r => r.Name == "Faculty");
            if (lecturerRole == null)
            {
                return new List<UserLookup>();
            }

            var userRoles = context.UserRoles.Where(ur => ur.RoleId == lecturerRole.Id).ToList();
            var userIds = userRoles.Select(ur => ur.UserId).ToList();

            var users = context.Users.Where(u => userIds.Contains(u.Id)).ToList();

            var userLookupList = users.Select(user => new UserLookup
            {
                UserId = new Guid(user.Id),
                LecturerId = new Guid(user.Id),
                SecondLecturerId = new Guid(user.Id),
                InstructorId = new Guid(user.Id),
                SecondMarkerId = new Guid(user.Id),
                CoachId = new Guid(user.Id),
                HOPId = new Guid(user.Id),
                Email = user.Email,
                DerivedName = ConvertEmailToFullName(user.Email)
            }).OrderBy(x => x.DerivedName).ToList();

            return userLookupList;
        }

        public async Task<List<UserLookup>> GetAllHOSAsync()
        {
            using var context = _contextFactory.CreateDbContext();

            var hosRole = await context.Roles.FirstOrDefaultAsync(r => r.Name == "HOS");
            if (hosRole == null)
            {
                return new List<UserLookup>();
            }

            var userRoles = context.UserRoles.Where(ur => ur.RoleId == hosRole.Id).ToList();
            var userIds = userRoles.Select(ur => ur.UserId).ToList();

            var users = context.Users.Where(u => userIds.Contains(u.Id)).ToList();

            var userLookupList = users.Select(user => new UserLookup
            {
                UserId = new Guid(user.Id),
                HOSId = new Guid(user.Id),
                Email = user.Email,
                DerivedName = ConvertEmailToFullName(user.Email)
            }).OrderBy(x => x.DerivedName).ToList();

            return userLookupList;
        }

        public async Task<List<UserLookup>> GetAllVisitingFacultyAsync()
        {
            using var context = _contextFactory.CreateDbContext();

            var role = await context.Roles.FirstOrDefaultAsync(r => r.Name == "VisitingFaculty");
            if (role == null)
            {
                return new List<UserLookup>();
            }

            var userRoles = context.UserRoles.Where(ur => ur.RoleId == role.Id).ToList();
            var userIds = userRoles.Select(ur => ur.UserId).ToList();

            var users = context.Users.Where(u => userIds.Contains(u.Id)).ToList();

            var userLookupList = users.Select(user => new UserLookup
            {
                UserId = new Guid(user.Id),
                Email = user.Email,
                DerivedName = ConvertEmailToFullName(user.Email)
            }).OrderBy(x => x.DerivedName).ToList();

            return userLookupList;
        }

        public async Task<string?> GetUserNameById(Guid userId)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            return ConvertEmailToFullName(user.Email);
        }

        public async Task SetUserLockout(Guid userId, bool lockout)
        {
            using var context = _contextFactory.CreateDbContext();
            var user = await context.Users.FindAsync(userId.ToString());
            if (user != null)
            {
                if (lockout)
                {
                    user.LockoutEnd = DateTimeOffset.MaxValue;
                    user.LockoutEnabled = true;
                }
                else
                {
                    user.LockoutEnd = null;
                    user.LockoutEnabled = false;
                }
                await context.SaveChangesAsync();
            }
        }
    }
}
