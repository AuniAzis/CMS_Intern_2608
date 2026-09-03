using AutoMapper;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_DataAccess.Data;
using CMS_Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CMS_Business.Repository
{
    public class ELEClubMemberRepository : IELEClubMemberRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;

        public ELEClubMemberRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ELEClubMemberDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.ELEClubMembers.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    return await MapWithDisplay(_db, obj);
                }
                return new ELEClubMemberDTO();
            }
        }

        public async Task<ELEClubMemberDTO> GetByClubAndStudent(int clubId, int studentId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.ELEClubMembers.FirstOrDefaultAsync(m => m.ClubId == clubId && m.StudentId == studentId);
                if (obj != null)
                {
                    return await MapWithDisplay(_db, obj);
                }
                return new ELEClubMemberDTO();
            }
        }

        public async Task<IEnumerable<ELEClubMemberDTO>> GetMembersByClubId(int clubId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.ELEClubMembers
                    .Where(m => m.ClubId == clubId && m.Status == "Active")
                    .OrderBy(m => m.Role)
                    .ToListAsync();
                return await MapWithDisplay(_db, data);
            }
        }

        public async Task<IEnumerable<ELEClubMemberDTO>> GetPendingRequestsByClubId(int clubId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.ELEClubMembers
                    .Where(m => m.ClubId == clubId && m.Status == "PendingApproval")
                    .OrderBy(m => m.RequestedDate)
                    .ToListAsync();
                return await MapWithDisplay(_db, data);
            }
        }

        public async Task<IEnumerable<ELEClubMemberDTO>> GetClubsByStudentId(int studentId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.ELEClubMembers
                    .Where(m => m.StudentId == studentId)
                    .OrderByDescending(m => m.RequestedDate)
                    .ToListAsync();
                return await MapWithDisplay(_db, data);
            }
        }

        public async Task<ELEClubMemberDTO> RequestJoin(int clubId, int studentId, Guid actingUserId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var existing = await _db.ELEClubMembers.FirstOrDefaultAsync(m => m.ClubId == clubId && m.StudentId == studentId);
                if (existing != null)
                {
                    if (existing.Status == "Active" || existing.Status == "PendingApproval")
                    {
                        return await MapWithDisplay(_db, existing);
                    }

                    existing.Status = "PendingApproval";
                    existing.Role = "Member";
                    existing.RequestedDate = DateTime.UtcNow.AddHours(8);
                    existing.DecidedByStudentId = null;
                    existing.DecidedDate = null;
                    existing.LeftDate = null;
                    await _db.SaveChangesAsync();
                    return await MapWithDisplay(_db, existing);
                }

                var obj = new ELEClubMember
                {
                    ClubId = clubId,
                    StudentId = studentId,
                    Role = "Member",
                    Status = "PendingApproval",
                    RequestedDate = DateTime.UtcNow.AddHours(8),
                    CreatedByUserId = actingUserId
                };
                var addedObj = _db.ELEClubMembers.Add(obj);
                await _db.SaveChangesAsync();
                return await MapWithDisplay(_db, addedObj.Entity);
            }
        }

        public async Task<ELEClubMemberDTO> ApproveJoin(int id, int decidedByStudentId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.ELEClubMembers.FirstOrDefaultAsync(u => u.Id == id);
                if (obj == null)
                {
                    return new ELEClubMemberDTO();
                }

                obj.Status = "Active";
                obj.DecidedByStudentId = decidedByStudentId;
                obj.DecidedDate = DateTime.UtcNow.AddHours(8);
                await _db.SaveChangesAsync();
                return await MapWithDisplay(_db, obj);
            }
        }

        public async Task<ELEClubMemberDTO> RejectJoin(int id, int decidedByStudentId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.ELEClubMembers.FirstOrDefaultAsync(u => u.Id == id);
                if (obj == null)
                {
                    return new ELEClubMemberDTO();
                }

                obj.Status = "Rejected";
                obj.DecidedByStudentId = decidedByStudentId;
                obj.DecidedDate = DateTime.UtcNow.AddHours(8);
                await _db.SaveChangesAsync();
                return await MapWithDisplay(_db, obj);
            }
        }

        public async Task<ELEClubMemberDTO> Leave(int clubId, int studentId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.ELEClubMembers.FirstOrDefaultAsync(m => m.ClubId == clubId && m.StudentId == studentId && m.Status == "Active");
                if (obj == null)
                {
                    return new ELEClubMemberDTO();
                }

                obj.Status = "Left";
                obj.LeftDate = DateTime.UtcNow.AddHours(8);
                await _db.SaveChangesAsync();
                return await MapWithDisplay(_db, obj);
            }
        }

        public async Task<ELEClubMemberDTO> PromoteToOfficer(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.ELEClubMembers.FirstOrDefaultAsync(u => u.Id == id && u.Status == "Active" && u.Role == "Member");
                if (obj == null)
                {
                    return new ELEClubMemberDTO();
                }

                obj.Role = "Officer";
                await _db.SaveChangesAsync();
                return await MapWithDisplay(_db, obj);
            }
        }

        public async Task<ELEClubMemberDTO> DemoteToMember(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.ELEClubMembers.FirstOrDefaultAsync(u => u.Id == id && u.Status == "Active" && u.Role == "Officer");
                if (obj == null)
                {
                    return new ELEClubMemberDTO();
                }

                obj.Role = "Member";
                await _db.SaveChangesAsync();
                return await MapWithDisplay(_db, obj);
            }
        }

        public async Task<bool> IsLeaderOrOfficer(int clubId, int studentId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                return await _db.ELEClubMembers.AnyAsync(m => m.ClubId == clubId && m.StudentId == studentId
                    && m.Status == "Active" && (m.Role == "Leader" || m.Role == "Officer"));
            }
        }

        private async Task<ELEClubMemberDTO> MapWithDisplay(ApplicationDbContext db, ELEClubMember obj)
        {
            var dto = _mapper.Map<ELEClubMember, ELEClubMemberDTO>(obj);
            var club = await db.ELEClubs.FirstOrDefaultAsync(c => c.Id == obj.ClubId);
            var student = await db.Students.FirstOrDefaultAsync(s => s.Id == obj.StudentId);
            dto.ClubName = club?.Name;
            dto.StudentName = student?.FormalName;
            dto.StudentNumber = student?.StudentNumber;
            if (obj.DecidedByStudentId.HasValue)
            {
                var decider = await db.Students.FirstOrDefaultAsync(s => s.Id == obj.DecidedByStudentId.Value);
                dto.DecidedByStudentName = decider?.FormalName;
            }
            return dto;
        }

        private async Task<IEnumerable<ELEClubMemberDTO>> MapWithDisplay(ApplicationDbContext db, List<ELEClubMember> objs)
        {
            var clubIds = objs.Select(m => m.ClubId).Distinct().ToList();
            var studentIds = objs.Select(m => m.StudentId).Distinct().ToList();
            var clubs = await db.ELEClubs.Where(c => clubIds.Contains(c.Id)).ToListAsync();
            var students = await db.Students.Where(s => studentIds.Contains(s.Id)).ToListAsync();

            var result = new List<ELEClubMemberDTO>();
            foreach (var obj in objs)
            {
                var dto = _mapper.Map<ELEClubMember, ELEClubMemberDTO>(obj);
                dto.ClubName = clubs.FirstOrDefault(c => c.Id == obj.ClubId)?.Name;
                var student = students.FirstOrDefault(s => s.Id == obj.StudentId);
                dto.StudentName = student?.FormalName;
                dto.StudentNumber = student?.StudentNumber;
                if (obj.DecidedByStudentId.HasValue)
                {
                    dto.DecidedByStudentName = students.FirstOrDefault(s => s.Id == obj.DecidedByStudentId.Value)?.FormalName;
                }
                result.Add(dto);
            }
            return result;
        }
    }
}
