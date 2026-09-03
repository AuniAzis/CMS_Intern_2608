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
    public class ELEClubEventRegistrationRepository : IELEClubEventRegistrationRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;

        public ELEClubEventRegistrationRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ELEClubEventRegistrationDTO> Register(int clubEventId, int studentId, Guid actingUserId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var existing = await _db.ELEClubEventRegistrations.FirstOrDefaultAsync(r => r.ClubEventId == clubEventId && r.StudentId == studentId);
                if (existing != null)
                {
                    if (existing.Status == "Registered")
                    {
                        return await MapWithDisplay(_db, existing);
                    }
                    existing.Status = "Registered";
                    existing.RegisteredDate = DateTime.UtcNow.AddHours(8);
                    await _db.SaveChangesAsync();
                    return await MapWithDisplay(_db, existing);
                }

                var obj = new ELEClubEventRegistration
                {
                    ClubEventId = clubEventId,
                    StudentId = studentId,
                    Status = "Registered",
                    RegisteredDate = DateTime.UtcNow.AddHours(8),
                    CreatedByUserId = actingUserId
                };
                var addedObj = _db.ELEClubEventRegistrations.Add(obj);
                await _db.SaveChangesAsync();
                return await MapWithDisplay(_db, addedObj.Entity);
            }
        }

        public async Task<ELEClubEventRegistrationDTO> Cancel(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.ELEClubEventRegistrations.FirstOrDefaultAsync(u => u.Id == id);
                if (obj == null)
                {
                    return new ELEClubEventRegistrationDTO();
                }
                obj.Status = "Cancelled";
                await _db.SaveChangesAsync();
                return await MapWithDisplay(_db, obj);
            }
        }

        public async Task<ELEClubEventRegistrationDTO> GetByEventAndStudent(int clubEventId, int studentId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.ELEClubEventRegistrations.FirstOrDefaultAsync(r => r.ClubEventId == clubEventId && r.StudentId == studentId);
                if (obj != null)
                {
                    return await MapWithDisplay(_db, obj);
                }
                return new ELEClubEventRegistrationDTO();
            }
        }

        public async Task<IEnumerable<ELEClubEventRegistrationDTO>> GetByEventId(int clubEventId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.ELEClubEventRegistrations
                    .Where(r => r.ClubEventId == clubEventId && r.Status == "Registered")
                    .OrderBy(r => r.RegisteredDate)
                    .ToListAsync();
                return await MapWithDisplay(_db, data);
            }
        }

        public async Task<IEnumerable<ELEClubEventRegistrationDTO>> GetByStudentId(int studentId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.ELEClubEventRegistrations
                    .Where(r => r.StudentId == studentId)
                    .OrderByDescending(r => r.RegisteredDate)
                    .ToListAsync();
                return await MapWithDisplay(_db, data);
            }
        }

        private async Task<ELEClubEventRegistrationDTO> MapWithDisplay(ApplicationDbContext db, ELEClubEventRegistration obj)
        {
            var dto = _mapper.Map<ELEClubEventRegistration, ELEClubEventRegistrationDTO>(obj);
            var student = await db.Students.FirstOrDefaultAsync(s => s.Id == obj.StudentId);
            var clubEvent = await db.ELEClubEvents.FirstOrDefaultAsync(e => e.Id == obj.ClubEventId);
            dto.StudentName = student?.FormalName;
            dto.StudentNumber = student?.StudentNumber;
            dto.EventTitle = clubEvent?.Title;
            return dto;
        }

        private async Task<IEnumerable<ELEClubEventRegistrationDTO>> MapWithDisplay(ApplicationDbContext db, List<ELEClubEventRegistration> objs)
        {
            var studentIds = objs.Select(r => r.StudentId).Distinct().ToList();
            var eventIds = objs.Select(r => r.ClubEventId).Distinct().ToList();
            var students = await db.Students.Where(s => studentIds.Contains(s.Id)).ToListAsync();
            var events = await db.ELEClubEvents.Where(e => eventIds.Contains(e.Id)).ToListAsync();

            var result = new List<ELEClubEventRegistrationDTO>();
            foreach (var obj in objs)
            {
                var dto = _mapper.Map<ELEClubEventRegistration, ELEClubEventRegistrationDTO>(obj);
                var student = students.FirstOrDefault(s => s.Id == obj.StudentId);
                dto.StudentName = student?.FormalName;
                dto.StudentNumber = student?.StudentNumber;
                dto.EventTitle = events.FirstOrDefault(e => e.Id == obj.ClubEventId)?.Title;
                result.Add(dto);
            }
            return result;
        }
    }
}
