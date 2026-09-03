using AutoMapper;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_DataAccess.Dapper.DataDataAccess;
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
    public class PloCourseRepository : IPloCourseRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly ISqlDataAccess _db;
        private readonly IMapper _mapper;

        public PloCourseRepository(IDbContextFactory<ApplicationDbContext> context, ISqlDataAccess db, IMapper mapper)
        {
            _context = context;
            _db = db;
            _mapper = mapper;
        }
        public async Task<PloCourseDTO> Create(PloCourseDTO objDTO)
        {
            var obj = _mapper.Map<PloCourseDTO, PloCourse>(objDTO);

            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var addedObj = _db.PloCourses.Add(obj);
                await _db.SaveChangesAsync();
                return _mapper.Map<PloCourse, PloCourseDTO>(addedObj.Entity);
            }
        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.PloCourses.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    _db.PloCourses.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }
        }

        public async Task<PloCourseDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {

                var obj = await _db.PloCourses.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    return _mapper.Map<PloCourse, PloCourseDTO>(obj);
                }
                return new PloCourseDTO();
            }
        }

        public async Task<IEnumerable<PloCourseDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.PloCourses.ToListAsync();
                return _mapper.Map<IEnumerable<PloCourse>, IEnumerable<PloCourseDTO>>(data);
            }
        }

        public async Task<IEnumerable<PloCourseDTO>> GetAllByCourseId(int courseid)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.PloCourses.Where(x => x.CourseId == courseid).ToListAsync();
                return _mapper.Map<IEnumerable<PloCourse>, IEnumerable<PloCourseDTO>>(data);
            }           
        }

        public async Task<PloCourseDTO> Update(PloCourseDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.PloCourses.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objFromDb.PLOTypeId = objDTO.PloTypeId;
                    objFromDb.CourseId = objDTO.CourseId;
                    objFromDb.Weightage = objDTO.Weightage;
                    objFromDb.IsActive = objDTO.IsActive;
                    objFromDb.CreatedByUserId = objDTO.CreatedByUserId;
                    objFromDb.CreatedDate = objDTO.CreatedDate;
                    objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;
                    objFromDb.UpdatedDate = objDTO.UpdatedDate;

                    _db.PloCourses.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<PloCourse, PloCourseDTO>(objFromDb);
                }
                return objDTO;
            }
        }
    }
}
