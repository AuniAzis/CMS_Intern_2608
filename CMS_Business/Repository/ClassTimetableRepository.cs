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
    public class ClassTimetableRepository : IClassTimetableRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public ClassTimetableRepository(ApplicationDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }
        public async Task<ClassTimetableDTO> Create(ClassTimetableDTO objDTO)
        {
            var obj = _mapper.Map<ClassTimetableDTO, ClassTimetable>(objDTO);
            var addeddObj = _db.ClassTimetables.Add(obj);
            await _db.SaveChangesAsync();
            return _mapper.Map<ClassTimetable, ClassTimetableDTO>(addeddObj.Entity);
        }

        public async Task<int> Delete(int id)
        {
            var obj = await _db.ClassTimetables.FirstOrDefaultAsync(u => u.Id == id);
            if (obj != null)
            {
                _db.ClassTimetables.Remove(obj);
                return await _db.SaveChangesAsync();
            }
            return 0;
        }

        public async Task<ClassTimetableDTO> Get(int id)
        {
            var obj = await _db.ClassTimetables.FirstOrDefaultAsync(u => u.Id == id);
            if (obj != null)
            {
                return _mapper.Map<ClassTimetable, ClassTimetableDTO>(obj);
            }
            return new ClassTimetableDTO();
        }

        public async Task<IEnumerable<ClassTimetableDTO>> GetAll()
        {
            var data = await _db.ClassTimetables.ToListAsync();
            return _mapper.Map<IEnumerable<ClassTimetable>, IEnumerable<ClassTimetableDTO>>(data);
        }

        public async Task<IEnumerable<ClassTimetableDTO>> GetAllByClassId(int ClassId)
        {
            var data = await _db.ClassTimetables.Where(cl => cl.ClassId == ClassId).ToListAsync();
            return _mapper.Map<IEnumerable<ClassTimetable>, IEnumerable<ClassTimetableDTO>>(data);
        }

        public async Task<ClassTimetableDTO> Update(ClassTimetableDTO objDTO)
        {
            var objFromDb = await _db.ClassTimetables.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
            if (objFromDb != null)
            {
                objFromDb.ClassId = objDTO.ClassId;
                objFromDb.Day = objDTO.Day;
                objFromDb.TimeStart = objDTO.TimeStart;
                objFromDb.TimeEnd = objDTO.TimeEnd;
                objFromDb.CreatedByUserId = objDTO.CreatedByUserId;
                objFromDb.CreatedDate = objDTO.CreatedDate;
                objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;
                objFromDb.UpdatedDate = objDTO.UpdatedDate;
                objFromDb.RoomId = objDTO.RoomId;
                objFromDb.ClassType = objDTO.ClassType;

                _db.ClassTimetables.Update(objFromDb);
                await _db.SaveChangesAsync();
                return _mapper.Map<ClassTimetable, ClassTimetableDTO>(objFromDb);
            }
            return objDTO;
        }
    }
}
