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
    public class TrainingCourseRepository : ITrainingCourseRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;

        public TrainingCourseRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<TrainingCourseDTO> Create(TrainingCourseDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            var obj = _mapper.Map<TrainingCourseDTO, TrainingCourse>(objDTO);
            obj.SyncedDate = DateTime.UtcNow.AddHours(8);
            var addedObj = _db.TrainingCourses.Add(obj);
            await _db.SaveChangesAsync();
            return _mapper.Map<TrainingCourse, TrainingCourseDTO>(addedObj.Entity);
        }

        public async Task<TrainingCourseDTO> Update(TrainingCourseDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            var objFromDb = await _db.TrainingCourses.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
            if (objFromDb != null)
            {
                objFromDb.ProgrammeName = objDTO.ProgrammeName;
                objFromDb.CategoryName = objDTO.CategoryName;
                objFromDb.TrainingType = objDTO.TrainingType;
                objFromDb.Provider = objDTO.Provider;
                objFromDb.Trainers = objDTO.Trainers;
                objFromDb.Status = objDTO.Status;
                objFromDb.ProgressStatus = objDTO.ProgressStatus;
                objFromDb.StartDate = objDTO.StartDate;
                objFromDb.EndDate = objDTO.EndDate;
                objFromDb.RegDue = objDTO.RegDue;
                objFromDb.Duration = objDTO.Duration;
                objFromDb.Venue = objDTO.Venue;
                objFromDb.Location = objDTO.Location;
                objFromDb.MaxPax = objDTO.MaxPax;
                objFromDb.StudentMaxPax = objDTO.StudentMaxPax;
                objFromDb.Cost = objDTO.Cost;
                objFromDb.CostType = objDTO.CostType;
                objFromDb.SessionStart = objDTO.SessionStart;
                objFromDb.SessionEnd = objDTO.SessionEnd;
                objFromDb.SyncedDate = DateTime.UtcNow.AddHours(8);
                objFromDb.SyncedByUserId = objDTO.SyncedByUserId;
                _db.TrainingCourses.Update(objFromDb);
                await _db.SaveChangesAsync();
                return _mapper.Map<TrainingCourse, TrainingCourseDTO>(objFromDb);
            }
            return objDTO;
        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            var obj = await _db.TrainingCourses.FirstOrDefaultAsync(u => u.Id == id);
            if (obj != null)
            {
                _db.TrainingCourses.Remove(obj);
                return await _db.SaveChangesAsync();
            }
            return 0;
        }

        public async Task<TrainingCourseDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            var obj = await _db.TrainingCourses.FirstOrDefaultAsync(u => u.Id == id);
            if (obj != null)
            {
                return _mapper.Map<TrainingCourse, TrainingCourseDTO>(obj);
            }
            return new TrainingCourseDTO();
        }

        public async Task<TrainingCourseDTO> GetByExternalId(int externalId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            var obj = await _db.TrainingCourses.FirstOrDefaultAsync(u => u.ExternalId == externalId);
            if (obj != null)
            {
                return _mapper.Map<TrainingCourse, TrainingCourseDTO>(obj);
            }
            return null;
        }

        public async Task<IEnumerable<TrainingCourseDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            var data = await _db.TrainingCourses.OrderByDescending(u => u.StartDate).ToListAsync();
            return _mapper.Map<IEnumerable<TrainingCourse>, IEnumerable<TrainingCourseDTO>>(data);
        }
    }
}
