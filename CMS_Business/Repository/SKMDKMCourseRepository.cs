using AutoMapper;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_DataAccess.Data;
using CMS_Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace CMS_Business.Repository
{
    // The rules of a course live here: a programme with levels (SKM II & III: 2 to 3, DKM: 4) needs the course's level and
    // unit code (C01...) and makes its code MC-091-<level>:2016-<unit code>; a programme without levels takes the code as
    // typed. No two courses share a code.
    public class SKMDKMCourseRepository : ISKMDKMCourseRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;

        public SKMDKMCourseRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // MC-091-2:2016-C01
        public static string CourseCode(int level, string unitCode) =>
            string.Format(SKMDKMConstants.CourseCodeFormat, level, unitCode.Trim().ToUpperInvariant());

        public async Task<SKMDKMCourseDTO> Create(SKMDKMCourseDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = new SKMDKMCourse { CreatedByUserId = objDTO.CreatedByUserId, CreatedDate = DateTime.UtcNow.AddHours(8) };
                await SetCourseFields(_db, obj, objDTO);
                obj.UpdatedByUserId = objDTO.CreatedByUserId;
                obj.UpdatedDate = obj.CreatedDate;
                _db.SKMDKMCourses.Add(obj);
                await _db.SaveChangesAsync();
                return await Get(obj.Id);
            }
        }

        public async Task<SKMDKMCourseDTO> Update(SKMDKMCourseDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.SKMDKMCourses.FirstOrDefaultAsync(c => c.Id == objDTO.Id);
                if (objFromDb == null)
                {
                    return objDTO;
                }
                await SetCourseFields(_db, objFromDb, objDTO);
                objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;
                objFromDb.UpdatedDate = DateTime.UtcNow.AddHours(8);
                await _db.SaveChangesAsync();
                return await Get(objFromDb.Id);
            }
        }

        // A course no class teaches can be deleted, as in the CMS Course tab. One with classes is retired (Active) instead,
        // since its classes, students and attendance belong to it.
        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.SKMDKMCourses.FirstOrDefaultAsync(c => c.Id == id);
                if (obj == null)
                {
                    return 0;
                }
                if (await _db.SKMClasses.AnyAsync(c => c.SKMDKMCourseId == id) || await _db.DKMClasses.AnyAsync(c => c.SKMDKMCourseId == id))
                {
                    throw new InvalidOperationException($"{obj.Code} has classes, so it can't be deleted. Untick Active to retire it instead.");
                }
                _db.SKMDKMCourses.Remove(obj);
                return await _db.SaveChangesAsync();
            }
        }

        public async Task<SKMDKMCourseDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var courses = await Courses(_db, _db.SKMDKMCourses.Where(c => c.Id == id));
                return courses.FirstOrDefault() ?? new SKMDKMCourseDTO();
            }
        }

        public async Task<IEnumerable<SKMDKMCourseDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var courses = await Courses(_db, _db.SKMDKMCourses);
                return courses
                    .OrderBy(c => c.ProgrammeName).ThenBy(c => c.Level).ThenBy(c => c.UnitCode).ThenBy(c => c.Code)
                    .ToList();
            }
        }

        // Copies and checks every editable field. A field missing here is silently never saved.
        private static async Task SetCourseFields(ApplicationDbContext _db, SKMDKMCourse course, SKMDKMCourseDTO dto)
        {
            var programme = await _db.Programmes.FirstOrDefaultAsync(p => p.Id == dto.ProgrammeId && p.ProgrammeType != null)
                ?? throw new InvalidOperationException("Please choose the programme.");
            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                throw new InvalidOperationException("Please enter the competency unit (CU) name.");
            }

            string code;
            int? level = null;
            string? unitCode = null;
            if (programme.LevelFrom != null && programme.LevelTo != null)
            {
                if (dto.Level == null || dto.Level < programme.LevelFrom || dto.Level > programme.LevelTo)
                {
                    throw new InvalidOperationException(programme.LevelFrom == programme.LevelTo
                        ? $"{programme.Name} competency units are level {programme.LevelFrom}."
                        : $"Please choose the level: {programme.Name} competency units are level {programme.LevelFrom} to {programme.LevelTo}.");
                }
                unitCode = dto.UnitCode?.Trim().ToUpperInvariant();
                if (string.IsNullOrEmpty(unitCode) || !Regex.IsMatch(unitCode, @"^C\d{2}$"))
                {
                    throw new InvalidOperationException("Please enter the unit code as C and two digits, e.g. C01.");
                }
                level = dto.Level;
                code = CourseCode(level.Value, unitCode);
            }
            else
            {
                code = dto.Code?.Trim() ?? string.Empty;
                if (code.Length == 0)
                {
                    throw new InvalidOperationException("Please enter the competency unit (CU) code.");
                }
                unitCode = string.IsNullOrWhiteSpace(dto.UnitCode) ? null : dto.UnitCode.Trim().ToUpperInvariant();
            }
            if (code.Length > SKMDKMConstants.CourseCodeMaxLength)
            {
                throw new InvalidOperationException($"The CU code can be at most {SKMDKMConstants.CourseCodeMaxLength} characters.");
            }
            var taken = await _db.SKMDKMCourses.Where(c => c.Id != course.Id && c.Code == code).Select(c => c.Name).FirstOrDefaultAsync();
            if (taken != null)
            {
                throw new InvalidOperationException($"The CU code {code} is already used by {taken}.");
            }

            course.ProgrammeId = programme.Id;
            course.Level = level;
            course.UnitCode = unitCode;
            course.Code = code;
            course.Name = dto.Name.Trim();
            course.DurationMonths = dto.DurationMonths;
            course.Description = dto.Description;
            course.IsActive = dto.IsActive;
        }

        private static async Task<List<SKMDKMCourseDTO>> Courses(ApplicationDbContext _db, IQueryable<SKMDKMCourse> query)
        {
            var rows = await query.AsNoTracking().ToListAsync();
            var programmes = await _db.Programmes.Where(p => p.ProgrammeType != null).Select(p => new { p.Id, p.Name, Module = p.ProgrammeType }).ToDictionaryAsync(p => p.Id);
            return rows.Select(c =>
            {
                var programme = programmes.TryGetValue(c.ProgrammeId, out var p) ? p : null;
                return new SKMDKMCourseDTO
                {
                    Id = c.Id,
                    ProgrammeId = c.ProgrammeId,
                    Level = c.Level,
                    UnitCode = c.UnitCode,
                    Code = c.Code,
                    Name = c.Name,
                    DurationMonths = c.DurationMonths,
                    Description = c.Description,
                    IsActive = c.IsActive,
                    CreatedDate = c.CreatedDate,
                    CreatedByUserId = c.CreatedByUserId,
                    UpdatedDate = c.UpdatedDate,
                    UpdatedByUserId = c.UpdatedByUserId,
                    ProgrammeName = programme?.Name,
                    ProgrammeType = programme?.Module,
                };
            }).ToList();
        }
    }
}
