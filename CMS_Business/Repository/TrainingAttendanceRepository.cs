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
    public class TrainingAttendanceRepository : ITrainingAttendanceRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;

        public TrainingAttendanceRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<TrainingAttendanceDTO> Create(TrainingAttendanceDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = _mapper.Map<TrainingAttendanceDTO, TrainingAttendance>(objDTO);
                obj.CreatedDate = DateTime.UtcNow.AddHours(8);
                var addedObj = _db.TrainingAttendances.Add(obj);
                await _db.SaveChangesAsync();
                return _mapper.Map<TrainingAttendance, TrainingAttendanceDTO>(addedObj.Entity);
            }
        }

        public async Task<TrainingAttendanceDTO> Update(TrainingAttendanceDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.TrainingAttendances.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objFromDb.Status = objDTO.Status;
                    objFromDb.Comment = objDTO.Comment;
                    objFromDb.UpdatedDate = DateTime.UtcNow.AddHours(8);
                    objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;
                    _db.TrainingAttendances.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<TrainingAttendance, TrainingAttendanceDTO>(objFromDb);
                }
                return objDTO;
            }
        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.TrainingAttendances.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    _db.TrainingAttendances.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }
        }

        public async Task<TrainingAttendanceDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.TrainingAttendances.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    return _mapper.Map<TrainingAttendance, TrainingAttendanceDTO>(obj);
                }
                return new TrainingAttendanceDTO();
            }
        }

        public async Task<IEnumerable<TrainingAttendanceDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await (from ta in _db.TrainingAttendances
                                  join s in _db.Students on ta.StudentId equals s.Id into sj
                                  from s in sj.DefaultIfEmpty()
                                  orderby ta.CreatedDate descending
                                  select new TrainingAttendanceDTO
                                  {
                                      Id = ta.Id,
                                      TrainingId = ta.TrainingId,
                                      StudentId = ta.StudentId,
                                      Status = ta.Status,
                                      Comment = ta.Comment,
                                      ProgrammeName = ta.ProgrammeName,
                                      TrainingDate = ta.TrainingDate,
                                      CreatedDate = ta.CreatedDate,
                                      CreatedByUserId = ta.CreatedByUserId,
                                      UpdatedDate = ta.UpdatedDate,
                                      UpdatedByUserId = ta.UpdatedByUserId,
                                      StudentName = s != null ? s.FormalName : null,
                                      BadgeId = s != null ? s.BadgeId : null
                                  }).ToListAsync();
                return data;
            }
        }

        public async Task<IEnumerable<TrainingAttendanceDTO>> GetByTrainingId(int trainingId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await (from ta in _db.TrainingAttendances
                                  join s in _db.Students on ta.StudentId equals s.Id into sj
                                  from s in sj.DefaultIfEmpty()
                                  where ta.TrainingId == trainingId
                                  orderby ta.CreatedDate descending
                                  select new TrainingAttendanceDTO
                                  {
                                      Id = ta.Id,
                                      TrainingId = ta.TrainingId,
                                      StudentId = ta.StudentId,
                                      Status = ta.Status,
                                      Comment = ta.Comment,
                                      ProgrammeName = ta.ProgrammeName,
                                      TrainingDate = ta.TrainingDate,
                                      CreatedDate = ta.CreatedDate,
                                      CreatedByUserId = ta.CreatedByUserId,
                                      UpdatedDate = ta.UpdatedDate,
                                      UpdatedByUserId = ta.UpdatedByUserId,
                                      StudentName = s != null ? s.FormalName : null,
                                      BadgeId = s != null ? s.BadgeId : null
                                  }).ToListAsync();

                // Get student numbers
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
                        item.StudentNumber = enrollmentMap[item.StudentId];
                }

                return data;
            }
        }

        public async Task<TrainingAttendanceDTO> GetByStudentAndTrainingId(int studentId, int trainingId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.TrainingAttendances
                    .FirstOrDefaultAsync(u => u.StudentId == studentId && u.TrainingId == trainingId);
                if (obj != null)
                {
                    return _mapper.Map<TrainingAttendance, TrainingAttendanceDTO>(obj);
                }
                return null;
            }
        }
    }
}
