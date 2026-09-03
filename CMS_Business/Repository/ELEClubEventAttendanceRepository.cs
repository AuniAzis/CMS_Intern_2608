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
    public class ELEClubEventAttendanceRepository : IELEClubEventAttendanceRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;
        private readonly IELEClubPointTransactionRepository _pointTransactionRepository;

        public ELEClubEventAttendanceRepository(
            IDbContextFactory<ApplicationDbContext> context,
            IMapper mapper,
            IELEClubPointTransactionRepository pointTransactionRepository)
        {
            _context = context;
            _mapper = mapper;
            _pointTransactionRepository = pointTransactionRepository;
        }

        public async Task<ELEClubEventAttendanceDTO> MarkAttendance(int clubEventId, int studentId, string status, Guid markedByUserId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var clubEvent = await _db.ELEClubEvents.FirstOrDefaultAsync(e => e.Id == clubEventId);
                if (clubEvent == null)
                {
                    return new ELEClubEventAttendanceDTO();
                }

                var obj = await _db.ELEClubEventAttendances.FirstOrDefaultAsync(a => a.ClubEventId == clubEventId && a.StudentId == studentId);
                if (obj == null)
                {
                    obj = new ELEClubEventAttendance
                    {
                        ClubEventId = clubEventId,
                        StudentId = studentId,
                        Status = status,
                        CheckedInDate = status == "Attended" ? DateTime.UtcNow.AddHours(8) : null,
                        CreatedByUserId = markedByUserId
                    };
                    _db.ELEClubEventAttendances.Add(obj);
                }
                else
                {
                    obj.Status = status;
                    if (status == "Attended" && obj.CheckedInDate == null)
                    {
                        obj.CheckedInDate = DateTime.UtcNow.AddHours(8);
                    }
                }

                await _db.SaveChangesAsync();

                if (status == "Attended" && !obj.PointsAwarded && clubEvent.PointAwardMode == "AutoOnAttendance")
                {
                    var transaction = await _pointTransactionRepository.AwardPoints(
                        studentId, clubEvent.ClubId, clubEventId, clubEvent.PointsValue, "Auto", markedByUserId, "Auto-awarded on attendance");
                    if (transaction != null)
                    {
                        obj.PointsAwarded = true;
                        obj.PointsAwardedDate = DateTime.UtcNow.AddHours(8);
                        await _db.SaveChangesAsync();
                    }
                }

                return await MapWithDisplay(_db, obj);
            }
        }

        public async Task<IEnumerable<ELEClubEventAttendanceDTO>> GetByEventId(int clubEventId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.ELEClubEventAttendances
                    .Where(a => a.ClubEventId == clubEventId)
                    .ToListAsync();
                return await MapWithDisplay(_db, data);
            }
        }

        private async Task<ELEClubEventAttendanceDTO> MapWithDisplay(ApplicationDbContext db, ELEClubEventAttendance obj)
        {
            var dto = _mapper.Map<ELEClubEventAttendance, ELEClubEventAttendanceDTO>(obj);
            var student = await db.Students.FirstOrDefaultAsync(s => s.Id == obj.StudentId);
            dto.StudentName = student?.FormalName;
            dto.StudentNumber = student?.StudentNumber;
            dto.IsProgrammeEligible = await _pointTransactionRepository.IsStudentEligible(obj.StudentId);
            return dto;
        }

        private async Task<IEnumerable<ELEClubEventAttendanceDTO>> MapWithDisplay(ApplicationDbContext db, List<ELEClubEventAttendance> objs)
        {
            var studentIds = objs.Select(a => a.StudentId).Distinct().ToList();
            var students = await db.Students.Where(s => studentIds.Contains(s.Id)).ToListAsync();

            var result = new List<ELEClubEventAttendanceDTO>();
            foreach (var obj in objs)
            {
                var dto = _mapper.Map<ELEClubEventAttendance, ELEClubEventAttendanceDTO>(obj);
                var student = students.FirstOrDefault(s => s.Id == obj.StudentId);
                dto.StudentName = student?.FormalName;
                dto.StudentNumber = student?.StudentNumber;
                dto.IsProgrammeEligible = await _pointTransactionRepository.IsStudentEligible(obj.StudentId);
                result.Add(dto);
            }
            return result;
        }
    }
}
