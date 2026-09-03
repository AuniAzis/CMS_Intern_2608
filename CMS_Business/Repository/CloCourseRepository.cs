using AutoMapper;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_DataAccess.Dapper.DataDataAccess;
using CMS_DataAccess.Data;
using CMS_Models;
using Microsoft.EntityFrameworkCore;
using Stripe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository
{
    public class CloCourseRepository : ICloCourseRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly ISqlDataAccess _db;
        private readonly IMapper _mapper;

        public CloCourseRepository(IDbContextFactory<ApplicationDbContext> context, ISqlDataAccess db, IMapper mapper)
        {
            _context = context;
            _db = db;
            _mapper = mapper;
        }

        public async Task<CloCourseDTO> Create(CloCourseDTO objDTO)
        {
            var obj = _mapper.Map<CloCourseDTO, CloCourse>(objDTO);

            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var addedObj = _db.CloCourses.Add(obj);
                await _db.SaveChangesAsync();
                return _mapper.Map<CloCourse, CloCourseDTO>(addedObj.Entity);
            }
        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.CloCourses.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    _db.CloCourses.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }
        }

        public async Task<CloCourseDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {

                var obj = await _db.CloCourses.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    return _mapper.Map<CloCourse, CloCourseDTO>(obj);
                }
                return new CloCourseDTO();
            }
        }

        public async Task<IEnumerable<CloCourseDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.CloCourses.ToListAsync();
                return _mapper.Map<IEnumerable<CloCourse>, IEnumerable<CloCourseDTO>>(data);
            }
        }

        public async Task<IEnumerable<CloCourseDTO>> GetAllByCourseId(int courseid)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.CloCourses.Where(x => x.CourseId == courseid).ToListAsync();
                return _mapper.Map<IEnumerable<CloCourse>, IEnumerable<CloCourseDTO>>(data);
            }
        }

        public Task<IEnumerable<CloCorseLookup>> GetLookupByCourseId(int courseid) =>
            _db.LoadDataSQL<CloCorseLookup>("select dbo.CloCourses.Id as CloCourseId, dbo.CloTypes.Code as CloCode from dbo.CloCourses join dbo.CloTypes on dbo.CloCourses.CloTypeId = dbo.CloTypes.Id where CourseId = " + courseid);       
            
        
        public async Task<CloCourseDTO> Update(CloCourseDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.CloCourses.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objFromDb.CloTypeId = objDTO.CloTypeId;
                    objFromDb.PloProgrammeId = objDTO.PloProgrammeId;
                    objFromDb.CourseId = objDTO.CourseId;
                    objFromDb.Weightage = objDTO.Weightage;
                    objFromDb.Description = objDTO.Description;
                    objFromDb.CreatedByUserId = objDTO.CreatedByUserId;
                    objFromDb.CreatedDate = objDTO.CreatedDate;
                    objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;
                    objFromDb.UpdatedDate = objDTO.UpdatedDate;

                    _db.CloCourses.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<CloCourse, CloCourseDTO>(objFromDb);
                }
                return objDTO;
            }
        }
    }
}
