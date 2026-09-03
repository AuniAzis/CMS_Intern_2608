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
    public class ELEClubPointTransactionRepository : IELEClubPointTransactionRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;
        private readonly IEnrollmentRepository _enrollmentRepository;
        private readonly IELEClubPointEligibleProgrammeRepository _eligibleProgrammeRepository;

        public ELEClubPointTransactionRepository(
            IDbContextFactory<ApplicationDbContext> context,
            IMapper mapper,
            IEnrollmentRepository enrollmentRepository,
            IELEClubPointEligibleProgrammeRepository eligibleProgrammeRepository)
        {
            _context = context;
            _mapper = mapper;
            _enrollmentRepository = enrollmentRepository;
            _eligibleProgrammeRepository = eligibleProgrammeRepository;
        }

        public async Task<bool> IsStudentEligible(int studentId)
        {
            var enrollment = await _enrollmentRepository.GetLatestActiveEnrollmentByStudentID(studentId);
            if (enrollment == null || !enrollment.ProgrammeId.HasValue)
            {
                return false;
            }
            return await _eligibleProgrammeRepository.IsProgrammeEligible(enrollment.ProgrammeId.Value);
        }

        public async Task<ELEClubPointTransactionDTO> AwardPoints(int studentId, int clubId, int clubEventId, decimal points, string awardMode, Guid awardedByUserId, string remarks)
        {
            bool isEligible = await IsStudentEligible(studentId);
            if (!isEligible)
            {
                return null;
            }

            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = new ELEClubPointTransaction
                {
                    StudentId = studentId,
                    ClubId = clubId,
                    ClubEventId = clubEventId,
                    Points = points,
                    AwardMode = awardMode,
                    Source = "EventAttendance",
                    Remarks = remarks,
                    AwardedByUserId = awardedByUserId
                };
                var addedObj = _db.ELEClubPointTransactions.Add(obj);
                await _db.SaveChangesAsync();
                return await MapWithDisplay(_db, addedObj.Entity);
            }
        }

        public async Task<ELEClubPointTransactionDTO> AwardLeadershipPoints(int studentId, int? clubId, int? clubEventId, int rubricCellId, decimal points, Guid awardedByUserId, string remarks)
        {
            bool isEligible = await IsStudentEligible(studentId);
            if (!isEligible)
            {
                return null;
            }

            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = new ELEClubPointTransaction
                {
                    StudentId = studentId,
                    ClubId = clubId,
                    ClubEventId = clubEventId,
                    Points = points,
                    AwardMode = "Manual",
                    Source = "LeadershipAward",
                    RubricCellId = rubricCellId,
                    Remarks = remarks,
                    AwardedByUserId = awardedByUserId
                };
                var addedObj = _db.ELEClubPointTransactions.Add(obj);
                await _db.SaveChangesAsync();
                return await MapWithDisplay(_db, addedObj.Entity);
            }
        }

        public async Task<IEnumerable<ELEClubPointTransactionDTO>> GetByStudentId(int studentId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.ELEClubPointTransactions
                    .Where(t => t.StudentId == studentId)
                    .OrderByDescending(t => t.CreatedDate)
                    .ToListAsync();
                return await MapWithDisplay(_db, data);
            }
        }

        public async Task<decimal> GetTotalPointsByStudentId(int studentId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                return await _db.ELEClubPointTransactions
                    .Where(t => t.StudentId == studentId)
                    .SumAsync(t => (decimal?)t.Points) ?? 0;
            }
        }

        public async Task<IEnumerable<ELEClubPointTransactionDTO>> GetByClubEventId(int clubEventId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.ELEClubPointTransactions
                    .Where(t => t.ClubEventId == clubEventId)
                    .OrderByDescending(t => t.CreatedDate)
                    .ToListAsync();
                return await MapWithDisplay(_db, data);
            }
        }

        private async Task<ELEClubPointTransactionDTO> MapWithDisplay(ApplicationDbContext db, ELEClubPointTransaction obj)
        {
            var dto = _mapper.Map<ELEClubPointTransaction, ELEClubPointTransactionDTO>(obj);
            var student = await db.Students.FirstOrDefaultAsync(s => s.Id == obj.StudentId);
            dto.StudentName = student?.FormalName;
            dto.ClubName = obj.ClubId.HasValue
                ? (await db.ELEClubs.FirstOrDefaultAsync(c => c.Id == obj.ClubId.Value))?.Name
                : "Student Representative Council";
            dto.ClubEventTitle = obj.ClubEventId.HasValue
                ? (await db.ELEClubEvents.FirstOrDefaultAsync(e => e.Id == obj.ClubEventId.Value))?.Title
                : null;
            return dto;
        }

        private async Task<IEnumerable<ELEClubPointTransactionDTO>> MapWithDisplay(ApplicationDbContext db, List<ELEClubPointTransaction> objs)
        {
            var studentIds = objs.Select(t => t.StudentId).Distinct().ToList();
            var clubIds = objs.Where(t => t.ClubId.HasValue).Select(t => t.ClubId.Value).Distinct().ToList();
            var eventIds = objs.Where(t => t.ClubEventId.HasValue).Select(t => t.ClubEventId.Value).Distinct().ToList();
            var students = await db.Students.Where(s => studentIds.Contains(s.Id)).ToListAsync();
            var clubs = await db.ELEClubs.Where(c => clubIds.Contains(c.Id)).ToListAsync();
            var events = await db.ELEClubEvents.Where(e => eventIds.Contains(e.Id)).ToListAsync();

            var result = new List<ELEClubPointTransactionDTO>();
            foreach (var obj in objs)
            {
                var dto = _mapper.Map<ELEClubPointTransaction, ELEClubPointTransactionDTO>(obj);
                dto.StudentName = students.FirstOrDefault(s => s.Id == obj.StudentId)?.FormalName;
                dto.ClubName = obj.ClubId.HasValue
                    ? clubs.FirstOrDefault(c => c.Id == obj.ClubId.Value)?.Name
                    : "Student Representative Council";
                dto.ClubEventTitle = obj.ClubEventId.HasValue
                    ? events.FirstOrDefault(e => e.Id == obj.ClubEventId.Value)?.Title
                    : null;
                result.Add(dto);
            }
            return result;
        }
    }
}
