using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_DataAccess.Data;
using CMS_Models;

namespace CMS_Business.Repository
{
    public class SemesterRepository : ISemesterRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context; // private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public SemesterRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<SemesterDTO> Create(SemesterDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = _mapper.Map<SemesterDTO, Semester>(objDTO);
                var addedObj =  _db.Semesters.Add(obj);
                await _db.SaveChangesAsync();

                return _mapper.Map<Semester, SemesterDTO>(addedObj.Entity);
            }

        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.Semesters.FirstOrDefaultAsync(u => u.Id==id);
                if (obj!=null)
                {
                    _db.Semesters.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }

        }

        public async Task<SemesterDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.Semesters.FirstOrDefaultAsync(u => u.Id==id);
                if (obj!=null)
                {
                   return _mapper.Map<Semester, SemesterDTO>(obj);
                }
                return new SemesterDTO();
            }

        }
        
        public async Task<SemesterDTO> GetCurrentSem()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var now = DateTime.UtcNow.AddHours(8);
                
                // Get the semester that has started (StartDate <= now) and hasn't ended yet (SemBreakEndDate >= now)
                // If multiple semesters overlap, return the one that started most recently
                var obj = await _db.Semesters
                    .Where(s => s.StartDate <= now && s.SemBreakEndDate >= now)
                    .OrderByDescending(s => s.StartDate)
                    .FirstOrDefaultAsync();

                if (obj != null)
                {
                   return _mapper.Map<Semester, SemesterDTO>(obj);
                }
                return new SemesterDTO();
            }

        }

        public async Task<IEnumerable<SemesterDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.Semesters.ToListAsync();
                return _mapper.Map<IEnumerable<Semester>, IEnumerable<SemesterDTO>>(data);
            }

        }

        public async Task<IEnumerable<SemesterLookup>> GetLookup()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.Semesters.OrderBy(o => o.Name).ToListAsync();
                return _mapper.Map<IEnumerable<Semester>, IEnumerable<SemesterLookup>>(data);
            }
        }
        
        public async Task<IEnumerable<SemesterLookup>> GetLookupActive()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.Semesters.Where(s => s.IsActive == true).OrderBy(o => o.Name).ToListAsync();
                return _mapper.Map<IEnumerable<Semester>, IEnumerable<SemesterLookup>>(data);
            }
        }
        
        public async Task<IEnumerable<SemesterLookup>> GetLookupCurrent()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var now = DateTime.UtcNow.AddHours(8);
                
                // Get semesters that have started and haven't ended yet, ordered by most recent start
                var data = await _db.Semesters
                    .Where(s => s.StartDate <= now && s.SemBreakEndDate >= now)
                    .OrderByDescending(o => o.StartDate)
                    .ThenBy(o => o.Name)
                    .ToListAsync();
                    
                return _mapper.Map<IEnumerable<Semester>, IEnumerable<SemesterLookup>>(data);
            }
        }
        
        public async Task<IEnumerable<SemesterLookup>> GetLookupCurrentWithEarlyAccess(int earlyDays)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var now = DateTime.UtcNow.AddHours(8);
                
                // Get semesters that are currently active OR starting within the specified early days
                var data = await _db.Semesters
                    .Where(s => 
                        (s.StartDate <= now && s.SemBreakEndDate >= now) ||       // currently active semester
                        (s.StartDate > now && s.StartDate <= now.AddDays(earlyDays)))  // upcoming semester within early days
                    .OrderByDescending(o => o.StartDate)
                    .ThenBy(o => o.Name)
                    .ToListAsync();
                    
                return _mapper.Map<IEnumerable<Semester>, IEnumerable<SemesterLookup>>(data);
            }
        }

        public async Task<IEnumerable<SemesterLookup>> GetLookupCurrentOnward()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var now = DateTime.UtcNow.AddHours(8);

                // Semesters that haven't ended yet: the current one plus all future ones.
                var data = await _db.Semesters
                    .Where(s => s.SemBreakEndDate >= now)
                    .OrderBy(o => o.StartDate)
                    .ThenBy(o => o.Name)
                    .ToListAsync();

                return _mapper.Map<IEnumerable<Semester>, IEnumerable<SemesterLookup>>(data);
            }
        }

        public async Task<IEnumerable<SemesterLookup>> GetLookupEnrolled(int studentId)
        {
            using (ApplicationDbContext _db = _context.CreateDbContext())
            {
                var data = await (from sem in _db.Semesters
                                  join cls in _db.Classes on sem.Id equals cls.SemesterId
                                  join ec in _db.EnrollmentClasses on cls.Id equals ec.ClassId
                                  where ec.StudentId == studentId
                                  select sem) // Selecting only Semester entity
                                .Distinct()
                                .ToListAsync();

                return _mapper.Map<IEnumerable<Semester>, IEnumerable<SemesterLookup>>(data);
            }
        }

        public async Task<IEnumerable<SemesterLookup>> GetLookupEnrolledLatest(int studentId, int enrollmentId)
        {
            using (ApplicationDbContext _db = _context.CreateDbContext())
            {
                var data = await (from sem in _db.Semesters
                                  join cls in _db.Classes on sem.Id equals cls.SemesterId
                                  join ec in _db.EnrollmentClasses on cls.Id equals ec.ClassId
                                  where ec.StudentId == studentId && ec.EnrollmentId == enrollmentId
                                  select sem) // Selecting only Semester entity
                                .Distinct()
                                .ToListAsync();

                return _mapper.Map<IEnumerable<Semester>, IEnumerable<SemesterLookup>>(data);
            }
        }

        public async Task<IEnumerable<SemesterDTO>> GetSemesterWithSeq(int studentId)
        {
            using (ApplicationDbContext _db = _context.CreateDbContext())
            {
                var data = (from s in _db.Semesters
                            join c in _db.Classes on s.Id equals c.SemesterId
                            join ec in _db.EnrollmentClasses on c.Id equals ec.ClassId
                            where ec.StudentId == studentId
                            orderby s.Id
                            select new
                            {
                                s.Id,
                                s.Name
                            })
                            .Distinct() // Ensures distinct semesters
                            .ToList()   // Convert to list for further processing
                            .Select((x, index) => new SemesterDTO
                            {
                                SequenceNumber = index + 1, // Adding sequence number starting from 1
                                Id = x.Id,
                                Name = x.Name
                            })
                            .ToList();

                return data;
            }
        }
        
        public async Task<IEnumerable<SemesterDTO>> GetSemesterWithSeqLatest(int studentId, int enrollmentId)
        {
            using (ApplicationDbContext _db = _context.CreateDbContext())
            {
                var data = (from s in _db.Semesters
                            join c in _db.Classes on s.Id equals c.SemesterId
                            join ec in _db.EnrollmentClasses on c.Id equals ec.ClassId
                            where ec.StudentId == studentId && ec.EnrollmentId == enrollmentId
                            orderby s.Id
                            select new
                            {
                                s.Id,
                                s.Name,
                                s.ResultDate,
                                s.ResultAppealDate,
                                s.ResitResultDate
                            })
                            .Distinct() // Ensures distinct semesters
                            .ToList()   // Convert to list for further processing
                            .Select((x, index) => new SemesterDTO
                            {
                                SequenceNumber = index + 1, // Adding sequence number starting from 1
                                Id = x.Id,
                                Name = x.Name,
                                ResultDate = x.ResultDate,
                                ResultAppealDate = x.ResultAppealDate,
                                ResitResultDate = x.ResitResultDate
                            })
                            .ToList();

                return data;
            }
        }

        public async Task<SemesterDTO> Update(SemesterDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.Semesters.FirstOrDefaultAsync(u => u.Id==objDTO.Id);
                if (objFromDb!=null)
                {
                    objFromDb.Name=objDTO.Name;
                    objFromDb.MonthYear = objDTO.MonthYear;
                    objFromDb.LongShort = objDTO.LongShort;
                    objFromDb.StartDate = objDTO.StartDate;
                    objFromDb.EndDate = objDTO.EndDate;
                    objFromDb.CreatedDate = objDTO.CreatedDate;
                    objFromDb.OrientationDate = objDTO.OrientationDate;
                    objFromDb.SemBreakStartDate = objDTO.SemBreakStartDate;
                    objFromDb.SemBreakEndDate = objDTO.SemBreakEndDate;
                    objFromDb.ExamStartDate = objDTO.ExamStartDate;
                    objFromDb.ExamEndDate = objDTO.ExamEndDate;
                    objFromDb.ResultDate = objDTO.ResultDate;
                    objFromDb.SelfRegistrationStartDate = objDTO.SelfRegistrationStartDate;
                    objFromDb.SelfRegistrationEndDate = objDTO.SelfRegistrationEndDate;
                    objFromDb.StudyWeekStartDate = objDTO.StudyWeekStartDate;
                    objFromDb.StudyWeekEndDate = objDTO.StudyWeekEndDate;
                    objFromDb.CreatedByUserId = objDTO.CreatedByUserId;
                    objFromDb.UpdatedDate = objDTO.UpdatedDate;
                    objFromDb.ResultAppealDate = objDTO.ResultAppealDate;
                    objFromDb.AutoSendResult = objDTO.AutoSendResult;
                    objFromDb.CloseDateDMTE = objDTO.CloseDateDMTE;
                    objFromDb.CloseDateDEEE = objDTO.CloseDateDEEE;
                    objFromDb.CloseDateDBS = objDTO.CloseDateDBS;
                    objFromDb.CloseDateDCS = objDTO.CloseDateDCS;
                    objFromDb.CompleteDate = objDTO.CompleteDate;
                    objFromDb.CompleteDate2Y = objDTO.CompleteDate2Y;
                    objFromDb.ResitResultDate = objDTO.ResitResultDate;
                    objFromDb.IsActive = objDTO.IsActive;
                    objFromDb.IntakeId = objDTO.IntakeId;
                    _db.Semesters.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<Semester, SemesterDTO>(objFromDb);
                }
                return objDTO;
            }


        }
    }
}
