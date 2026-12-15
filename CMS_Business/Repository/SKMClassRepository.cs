using AutoMapper;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_DataAccess.Data;
using CMS_Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository
{
    // Since 2026-10-26 a class is one course taught to the students of one intake (SKMClass); new classes are made by
    // SKMDKMClassService, which checks the intake and course. A class's students are in SKMClassStudents.
    public class SKMClassRepository : ISKMClassRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;

        public SKMClassRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<SKMClassDTO> Create(SKMClassDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = _mapper.Map<SKMClassDTO, SKMClass>(objDTO);
                obj.CreatedDate = DateTime.UtcNow.AddHours(8);
                var addedObj = _db.SKMClasses.Add(obj);
                await _db.SaveChangesAsync();

                return _mapper.Map<SKMClass, SKMClassDTO>(addedObj.Entity);
            }
        }

        // The intake and course never change once the class is created: its students and sessions belong to them.
        public async Task<SKMClassDTO> Update(SKMClassDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.SKMClasses.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    // Copy every editable field. A field missing here is silently never saved.
                    objFromDb.Name = objDTO.Name;
                    if (objFromDb.TVETCompanyId == null && objDTO.ProgrammeId != 0)
                    {
                        objFromDb.ProgrammeId = objDTO.ProgrammeId;     // a class with a batch takes the batch's programme
                    }
                    objFromDb.InstructorId = objDTO.InstructorId;
                    objFromDb.SecondInstructorId = objDTO.SecondInstructorId == Guid.Empty || objDTO.SecondInstructorId == objDTO.InstructorId
                        ? null
                        : objDTO.SecondInstructorId;
                    objFromDb.IsActive = objDTO.IsActive;
                    objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;
                    objFromDb.UpdatedDate = DateTime.UtcNow.AddHours(8);

                    _db.SKMClasses.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    var result = _mapper.Map<SKMClass, SKMClassDTO>(objFromDb);
                    await FillDetails(_db, new List<SKMClassDTO> { result });
                    return result;
                }
                return objDTO;
            }
        }

        // Only a class with no sessions, leave or letters yet can be deleted (e.g. one made for the wrong course), with its
        // student list. One with history is retired (IsActive) instead, so attendance and leave stay intact.
        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.SKMClasses.FirstOrDefaultAsync(c => c.Id == id);
                if (obj == null)
                {
                    return 0;
                }
                var uses = new List<string>();
                if (await _db.SKMAttendanceSessions.AnyAsync(s => s.SKMClassId == id)) uses.Add("attendance sessions");
                if (await _db.SKMLeaveApplications.AnyAsync(l => l.SKMClassId == id)) uses.Add("leave applications");
                if (await _db.SKMWarningLetters.AnyAsync(w => w.SKMClassId == id)) uses.Add("attendance letters");
                if (uses.Any())
                {
                    throw new InvalidOperationException($"{obj.Name} has {string.Join(", ", uses)}, so it can't be deleted. Untick Active to retire it instead.");
                }

                _db.SKMClassStudents.RemoveRange(await _db.SKMClassStudents.Where(cs => cs.SKMClassId == id).ToListAsync());
                _db.SKMClasses.Remove(obj);
                return await _db.SaveChangesAsync();
            }
        }

        public async Task<SKMClassDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.SKMClasses.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    var result = _mapper.Map<SKMClass, SKMClassDTO>(obj);
                    await FillDetails(_db, new List<SKMClassDTO> { result });
                    return result;
                }
                return new SKMClassDTO();
            }
        }

        public async Task<IEnumerable<SKMClassDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.SKMClasses.OrderByDescending(c => c.IsActive).ThenBy(c => c.Name).ToListAsync();
                var result = _mapper.Map<IEnumerable<SKMClass>, IEnumerable<SKMClassDTO>>(data).ToList();
                await FillDetails(_db, result);
                return result;
            }
        }

        // Whether the class is assigned to the instructor (SKMStudentQuery.ClassIdsTaughtBy): they teach it, or they head or
        // are a buddy of its batch.
        public async Task<bool> IsAssignedTo(int skmClassId, Guid instructorId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                return await SKMStudentQuery.ClassIdsTaughtBy(_db, instructorId).AnyAsync(id => id == skmClassId);
            }
        }

        // The ids of the classes whose leave the user approves or rejects (SKMStudentQuery.LeaveClassIdsDecidedBy): the ones
        // they teach and the classes of the batches they head, not those of the batches they are only a buddy of.
        public async Task<List<int>> GetLeaveClassIds(Guid userId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                return await SKMStudentQuery.LeaveClassIdsDecidedBy(_db, userId).ToListAsync();
            }
        }

        // The classes assigned to the instructor: the ones they teach (as the instructor or the second instructor) and the
        // classes of the batches they head or are a buddy of.
        public async Task<IEnumerable<SKMClassDTO>> GetAllByInstructor(Guid instructorId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var classIds = SKMStudentQuery.ClassIdsTaughtBy(_db, instructorId);
                var data = await _db.SKMClasses
                    .Where(c => classIds.Contains(c.Id))
                    .OrderByDescending(c => c.IsActive).ThenBy(c => c.Name)
                    .ToListAsync();
                var result = _mapper.Map<IEnumerable<SKMClass>, IEnumerable<SKMClassDTO>>(data).ToList();
                await FillDetails(_db, result);
                return result;
            }
        }

        public async Task<IEnumerable<SKMClassLookup>> GetLookup()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.SKMClasses.Where(c => c.IsActive).OrderBy(c => c.Name).ToListAsync();
                return _mapper.Map<IEnumerable<SKMClass>, IEnumerable<SKMClassLookup>>(data);
            }
        }

        // The classes the student is in (SKMClassStudents), active ones first.
        public async Task<IEnumerable<SKMClassDTO>> GetAllByStudent(int skmStudentId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.SKMClasses
                    .Where(c => _db.SKMClassStudents.Any(cs => cs.SKMClassId == c.Id && cs.SKMStudentId == skmStudentId))
                    .OrderByDescending(c => c.IsActive).ThenBy(c => c.Name)
                    .ToListAsync();
                var result = _mapper.Map<IEnumerable<SKMClass>, IEnumerable<SKMClassDTO>>(data).ToList();
                await FillDetails(_db, result);
                return result;
            }
        }

        // Each class's programme, intake and course names, and its number of Active students, for the class pages.
        private static async Task FillDetails(ApplicationDbContext _db, List<SKMClassDTO> classes)
        {
            var classIds = classes.Select(c => c.Id).ToList();
            var counts = await (from cs in _db.SKMClassStudents
                                join e in SKMStudentQuery.Enrollments(_db) on cs.SKMStudentId equals e.Id
                                where classIds.Contains(cs.SKMClassId) && e.Status == SKMConstants.StudentStatus_Active
                                group cs by cs.SKMClassId into g
                                select new { SKMClassId = g.Key, Count = g.Count() })
                               .ToListAsync();
            var batchIds = classes.Where(c => c.TVETCompanyId != null).Select(c => c.TVETCompanyId!.Value).Distinct().ToList();
            var batches = await _db.TVETCompanies.Where(b => batchIds.Contains(b.Id)).Select(b => new { b.Id, b.Name }).ToListAsync();
            var courseIds = classes.Where(c => c.SKMDKMCourseId != null).Select(c => c.SKMDKMCourseId!.Value).Distinct().ToList();
            var courses = await _db.SKMDKMCourses.Where(c => courseIds.Contains(c.Id)).Select(c => new { c.Id, c.Code, c.Name }).ToListAsync();
            var programmeIds = classes.Select(c => c.ProgrammeId).Distinct().ToList();
            var programmes = await _db.Programmes.Where(p => programmeIds.Contains(p.Id)).ToDictionaryAsync(p => p.Id, p => p.Name);

            foreach (var c in classes)
            {
                c.StudentCount = counts.FirstOrDefault(x => x.SKMClassId == c.Id)?.Count ?? 0;
                c.IntakeName = batches.FirstOrDefault(b => b.Id == c.TVETCompanyId)?.Name;
                var course = courses.FirstOrDefault(x => x.Id == c.SKMDKMCourseId);
                c.CourseCode = course?.Code;
                c.CourseName = course?.Name;
                c.Programme = programmes.GetValueOrDefault(c.ProgrammeId);
            }
        }
    }
}
