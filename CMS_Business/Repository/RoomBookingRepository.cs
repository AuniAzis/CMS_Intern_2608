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
    public class RoomBookingRepository : IRoomBookingRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public RoomBookingRepository(ApplicationDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }
        public async Task<RoomBookingDTO> Create(RoomBookingDTO objDTO)
        {
            var obj = _mapper.Map<RoomBookingDTO, RoomBooking>(objDTO);
            var addeddObj = _db.Add(obj);
            await _db.SaveChangesAsync();
            return _mapper.Map<RoomBooking, RoomBookingDTO>(addeddObj.Entity);
        }

        public async Task<int> Delete(int id)
        {
            var obj = await _db.RoomBookings.FirstOrDefaultAsync(u => u.Id == id);
            if (obj != null)
            {
                _db.RoomBookings.Remove(obj);
                return await _db.SaveChangesAsync();
            }
            return 0;
        }

        public async Task<RoomBookingDTO> Get(int id)
        {
            var obj = await _db.RoomBookings.FirstOrDefaultAsync(u => u.Id == id);
            if (obj != null)
            {
                return _mapper.Map<RoomBooking, RoomBookingDTO>(obj);
            }
            return new RoomBookingDTO();
        }

        public async Task<IEnumerable<RoomBookingDTO>> GetAll()
        {
            var data = await _db.RoomBookings.OrderByDescending(x=>x.CreatedDate).ToListAsync();
            return _mapper.Map<IEnumerable<RoomBooking>, IEnumerable<RoomBookingDTO>>(data);
        }

        public async Task<IEnumerable<RoomBookingDTO>> GetAllByStudentId(Guid studentid)
        {
            var data = await _db.RoomBookings
                .Where(x => x.CreatedByUserId == studentid).ToListAsync();
            return _mapper.Map<IEnumerable<RoomBooking>, IEnumerable<RoomBookingDTO>>(data);

        }

        public async Task<IEnumerable<RoomBookingDTO>> GetAllByNotifyRole(string notifyRole)
        {
            var roomIds = await _db.Rooms
                .Where(r => r.NotifyRole == notifyRole)
                .Select(r => r.Id)
                .ToListAsync();

            var data = await _db.RoomBookings
                .Where(x => roomIds.Contains(x.RoomId))
                .OrderByDescending(x => x.CreatedDate)
                .ToListAsync();

            return _mapper.Map<IEnumerable<RoomBooking>, IEnumerable<RoomBookingDTO>>(data);
        }

        public async Task<RoomBookingDTO> Update(RoomBookingDTO objDTO)
        {
            var objFromDb = await _db.RoomBookings.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
            if (objFromDb != null)
            {
                objFromDb.RoomId = objDTO.RoomId;
                objFromDb.DateUse = objDTO.DateUse;
                objFromDb.TimeStart = objDTO.TimeStart;
                objFromDb.TimeEnd = objDTO.TimeEnd;
                objFromDb.EventName = objDTO.EventName;
                objFromDb.Status = objDTO.Status;
                objFromDb.CreatedByUserId = objDTO.CreatedByUserId;
                objFromDb.CreatedDate = objDTO.CreatedDate;
                objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;
                objFromDb.UpdatedDate = objDTO.UpdatedDate;
                objFromDb.Remark = objDTO.Remark;

                _db.RoomBookings.Update(objFromDb);
                await _db.SaveChangesAsync();
                return _mapper.Map<RoomBooking, RoomBookingDTO>(objFromDb);
            }
            return objDTO;
        }
    }
}
