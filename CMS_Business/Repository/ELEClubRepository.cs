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
    public class ELEClubRepository : IELEClubRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;

        public ELEClubRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ELEClubDTO> Create(ELEClubDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = _mapper.Map<ELEClubDTO, ELEClub>(objDTO);
                obj.Status = "Pending";
                obj.IsActive = false;
                var addedObj = _db.ELEClubs.Add(obj);
                await _db.SaveChangesAsync();
                return await MapWithDisplay(_db, addedObj.Entity);
            }
        }

        public async Task<ELEClubDTO> Update(ELEClubDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.ELEClubs.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objFromDb.Name = objDTO.Name;
                    objFromDb.Description = objDTO.Description;
                    objFromDb.IsActive = objDTO.IsActive;
                    objFromDb.UpdatedDate = objDTO.UpdatedDate;
                    objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;

                    _db.ELEClubs.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return await MapWithDisplay(_db, objFromDb);
                }
                return objDTO;
            }
        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.ELEClubs.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    _db.ELEClubs.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }
        }

        public async Task<ELEClubDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.ELEClubs.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    return await MapWithDisplay(_db, obj);
                }
                return new ELEClubDTO();
            }
        }

        public async Task<IEnumerable<ELEClubDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.ELEClubs.OrderByDescending(c => c.CreatedDate).ToListAsync();
                return await MapWithDisplay(_db, data);
            }
        }

        public async Task<IEnumerable<ELEClubDTO>> GetAllByStatus(string status)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.ELEClubs
                    .Where(c => c.Status == status)
                    .OrderByDescending(c => c.CreatedDate)
                    .ToListAsync();
                return await MapWithDisplay(_db, data);
            }
        }

        public async Task<IEnumerable<ELEClubDTO>> GetAllApprovedActive()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.ELEClubs
                    .Where(c => c.Status == "Approved" && c.IsActive)
                    .OrderBy(c => c.Name)
                    .ToListAsync();
                return await MapWithDisplay(_db, data);
            }
        }

        public async Task<IEnumerable<ELEClubDTO>> GetAllByProposedStudentId(int studentId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.ELEClubs
                    .Where(c => c.ProposedByStudentId == studentId)
                    .OrderByDescending(c => c.CreatedDate)
                    .ToListAsync();
                return await MapWithDisplay(_db, data);
            }
        }

        public async Task<IEnumerable<ELEClubLookup>> GetLookupApprovedActive()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.ELEClubs
                    .Where(c => c.Status == "Approved" && c.IsActive)
                    .OrderBy(c => c.Name)
                    .ToListAsync();
                return _mapper.Map<IEnumerable<ELEClub>, IEnumerable<ELEClubLookup>>(data);
            }
        }

        public async Task<ELEClubDTO> Approve(int clubId, Guid approverUserId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.ELEClubs.FirstOrDefaultAsync(u => u.Id == clubId);
                if (obj == null)
                {
                    return new ELEClubDTO();
                }

                obj.Status = "Approved";
                obj.IsActive = true;
                obj.ApprovedByUserId = approverUserId;
                obj.ApprovedDate = DateTime.UtcNow.AddHours(8);
                obj.RejectionRemarks = null;

                bool leaderExists = await _db.ELEClubMembers.AnyAsync(m => m.ClubId == clubId && m.StudentId == obj.ProposedByStudentId);
                if (!leaderExists)
                {
                    _db.ELEClubMembers.Add(new ELEClubMember
                    {
                        ClubId = clubId,
                        StudentId = obj.ProposedByStudentId,
                        Role = "Leader",
                        Status = "Active",
                        RequestedDate = DateTime.UtcNow.AddHours(8),
                        DecidedDate = DateTime.UtcNow.AddHours(8),
                        CreatedByUserId = approverUserId
                    });
                }

                await _db.SaveChangesAsync();
                return await MapWithDisplay(_db, obj);
            }
        }

        public async Task<ELEClubDTO> Reject(int clubId, Guid approverUserId, string remarks)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.ELEClubs.FirstOrDefaultAsync(u => u.Id == clubId);
                if (obj == null)
                {
                    return new ELEClubDTO();
                }

                obj.Status = "Rejected";
                obj.IsActive = false;
                obj.ApprovedByUserId = approverUserId;
                obj.ApprovedDate = DateTime.UtcNow.AddHours(8);
                obj.RejectionRemarks = remarks;

                await _db.SaveChangesAsync();
                return await MapWithDisplay(_db, obj);
            }
        }

        private async Task<ELEClubDTO> MapWithDisplay(ApplicationDbContext db, ELEClub obj)
        {
            var dto = _mapper.Map<ELEClub, ELEClubDTO>(obj);
            var student = await db.Students.FirstOrDefaultAsync(s => s.Id == obj.ProposedByStudentId);
            dto.ProposedByStudentName = student?.FormalName;
            dto.MemberCount = await db.ELEClubMembers.CountAsync(m => m.ClubId == obj.Id && m.Status == "Active");
            return dto;
        }

        private async Task<IEnumerable<ELEClubDTO>> MapWithDisplay(ApplicationDbContext db, List<ELEClub> objs)
        {
            var studentIds = objs.Select(c => c.ProposedByStudentId).Distinct().ToList();
            var students = await db.Students.Where(s => studentIds.Contains(s.Id)).ToListAsync();
            var clubIds = objs.Select(c => c.Id).ToList();
            var memberCounts = await db.ELEClubMembers
                .Where(m => clubIds.Contains(m.ClubId) && m.Status == "Active")
                .GroupBy(m => m.ClubId)
                .Select(g => new { ClubId = g.Key, Count = g.Count() })
                .ToListAsync();

            var result = new List<ELEClubDTO>();
            foreach (var obj in objs)
            {
                var dto = _mapper.Map<ELEClub, ELEClubDTO>(obj);
                dto.ProposedByStudentName = students.FirstOrDefault(s => s.Id == obj.ProposedByStudentId)?.FormalName;
                dto.MemberCount = memberCounts.FirstOrDefault(m => m.ClubId == obj.Id)?.Count ?? 0;
                result.Add(dto);
            }
            return result;
        }
    }
}
