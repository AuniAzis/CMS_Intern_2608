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
    public class RoomRepository : IRoomRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public RoomRepository(ApplicationDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<RoomDTO> Create(RoomDTO objDTO)
        {
            var obj = _mapper.Map<RoomDTO, Room>(objDTO);
            var addeddObj = _db.Rooms.Add(obj);
            await _db.SaveChangesAsync();
            return _mapper.Map<Room, RoomDTO>(addeddObj.Entity);
        }

        public async Task<int> Delete(int id)
        {
            var obj = await _db.Rooms.FirstOrDefaultAsync(u => u.Id == id);
            if (obj != null)
            {
                _db.Rooms.Remove(obj);
                return await _db.SaveChangesAsync();
            }
            return 0;
        }

        public async Task<RoomDTO> Get(int id)
        {
            var obj = await _db.Rooms.FirstOrDefaultAsync(u => u.Id == id);
            if (obj != null)
            {
                return _mapper.Map<Room, RoomDTO>(obj);
            }
            return new RoomDTO();
        }

        public async Task<IEnumerable<RoomDTO>> GetAll()
        {
            var data = await _db.Rooms.ToListAsync();
            return _mapper.Map<IEnumerable<Room>, IEnumerable<RoomDTO>>(data);
        }
        
        public async Task<IEnumerable<RoomDTO>> GetAllActive()
        {
            var data = await _db.Rooms.Where(x => x.IsActive == true).ToListAsync();
            return _mapper.Map<IEnumerable<Room>, IEnumerable<RoomDTO>>(data);
        }

        public async Task<IEnumerable<RoomLookup>> GetLookup()
        {
            var data = await _db.Rooms.OrderBy(o => o.Name).ToListAsync();
            return _mapper.Map<IEnumerable<Room>, IEnumerable<RoomLookup>>(data);
        }
        
        public async Task<IEnumerable<RoomLookup>> GetLookupActive()
        {
            var data = await _db.Rooms.Where(x => x.IsActive == true).OrderBy(o => o.Name).ToListAsync();
            return _mapper.Map<IEnumerable<Room>, IEnumerable<RoomLookup>>(data);
        }

        public async Task<IEnumerable<RoomLookup>> GetLookupActiveStudentBookable()
        {
            var data = await _db.Rooms.Where(x => x.IsActive == true && x.AllowStudentBook == true).OrderBy(o => o.Name).ToListAsync();
            return _mapper.Map<IEnumerable<Room>, IEnumerable<RoomLookup>>(data);
        }

        public async Task<RoomDTO> Update(RoomDTO objDTO)
        {
            var objFromDb = await _db.Rooms.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
            if (objFromDb != null)
            {
                objFromDb.Name = objDTO.Name;
                objFromDb.Code = objDTO.Code;
                objFromDb.MaxCapacity = objDTO.MaxCapacity;
                objFromDb.ExamCapacity = objDTO.ExamCapacity;
                objFromDb.ExamStartNumber = objDTO.ExamStartNumber;
                objFromDb.NotifyRole = objDTO.NotifyRole;
                objFromDb.AllowStudentBook = objDTO.AllowStudentBook;
                objFromDb.CreatedByUserId = objDTO.CreatedByUserId;
                objFromDb.CreatedDate = objDTO.CreatedDate;
                objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;
                objFromDb.UpdatedDate = objDTO.UpdatedDate;
                objFromDb.IsActive = objDTO.IsActive;

                _db.Rooms.Update(objFromDb);
                await _db.SaveChangesAsync();
                return _mapper.Map<Room, RoomDTO>(objFromDb);
            }
            return objDTO;
        }
    }
}
