using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_DataAccess.Data;
using CMS_Models;

namespace CMS_Business.Repository
{
    public class TrainingApplicationRepository : ITrainingApplicationRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;

        public TrainingApplicationRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<TrainingApplicationDTO> Create(TrainingApplicationDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = _mapper.Map<TrainingApplicationDTO, TrainingApplication>(objDTO);
                obj.CreatedDate = DateTime.UtcNow.AddHours(8);
                var addedObj = _db.TrainingApplications.Add(obj);
                await _db.SaveChangesAsync();
                return _mapper.Map<TrainingApplication, TrainingApplicationDTO>(addedObj.Entity);
            }
        }

        public async Task<TrainingApplicationDTO> Update(TrainingApplicationDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.TrainingApplications.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objFromDb.Status = objDTO.Status;
                    objFromDb.UpdatedDate = DateTime.UtcNow.AddHours(8);
                    objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;
                    _db.TrainingApplications.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<TrainingApplication, TrainingApplicationDTO>(objFromDb);
                }
                return objDTO;
            }
        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.TrainingApplications.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    _db.TrainingApplications.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }
        }

        public async Task<TrainingApplicationDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.TrainingApplications.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    return _mapper.Map<TrainingApplication, TrainingApplicationDTO>(obj);
                }
                return new TrainingApplicationDTO();
            }
        }

        public async Task<IEnumerable<TrainingApplicationDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await (from ta in _db.TrainingApplications
                                  join s in _db.Students on ta.StudentId equals s.Id into sj
                                  from s in sj.DefaultIfEmpty()
                                  orderby ta.CreatedDate descending
                                  select new TrainingApplicationDTO
                                  {
                                      Id = ta.Id,
                                      StudentId = ta.StudentId,
                                      TrainingId = ta.TrainingId,
                                      ProgrammeName = ta.ProgrammeName,
                                      TrainingType = ta.TrainingType,
                                      Provider = ta.Provider,
                                      TrainingStartDate = ta.TrainingStartDate,
                                      TrainingEndDate = ta.TrainingEndDate,
                                      Venue = ta.Venue,
                                      Status = ta.Status,
                                      CreatedDate = ta.CreatedDate,
                                      CreatedByUserId = ta.CreatedByUserId,
                                      UpdatedDate = ta.UpdatedDate,
                                      UpdatedByUserId = ta.UpdatedByUserId,
                                      StudentName = s != null ? s.FormalName : null,
                                      StudentNumber = null
                                  }).ToListAsync();

                // Get student numbers from enrollments
                var studentIds = data.Select(d => d.StudentId).Distinct().ToList();
                var enrollments = await _db.Enrollments
                    .Where(e => studentIds.Contains(e.StudentId) && e.StudentNumber != null)
                    .GroupBy(e => e.StudentId)
                    .Select(g => new { StudentId = g.Key, StudentNumber = g.OrderByDescending(e => e.Id).First().StudentNumber })
                    .ToListAsync();

                var enrollmentMap = enrollments.ToDictionary(e => e.StudentId, e => e.StudentNumber);
                foreach (var item in data)
                {
                    if (enrollmentMap.ContainsKey(item.StudentId))
                    {
                        item.StudentNumber = enrollmentMap[item.StudentId];
                    }
                }

                return data;
            }
        }

        public async Task<IEnumerable<TrainingApplicationDTO>> GetByStudentId(int studentId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.TrainingApplications
                    .Where(u => u.StudentId == studentId)
                    .OrderByDescending(u => u.CreatedDate)
                    .ToListAsync();
                return _mapper.Map<IEnumerable<TrainingApplication>, IEnumerable<TrainingApplicationDTO>>(data);
            }
        }

        public async Task<TrainingApplicationDTO> GetByStudentAndTrainingId(int studentId, int trainingId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.TrainingApplications
                    .FirstOrDefaultAsync(u => u.StudentId == studentId && u.TrainingId == trainingId && u.Status != "Cancelled");
                if (obj != null)
                {
                    return _mapper.Map<TrainingApplication, TrainingApplicationDTO>(obj);
                }
                return null;
            }
        }

        public async Task<int> GetActiveCountByTrainingId(int trainingId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                return await _db.TrainingApplications
                    .CountAsync(u => u.TrainingId == trainingId &&
                        (u.Status == "Registered" || u.Status == "Applied" || u.Status == "Approved"));
            }
        }
    }
}
