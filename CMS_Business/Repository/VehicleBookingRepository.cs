using AutoMapper;
using CMS_DataAccess.Data;
using CMS_DataAccess;
using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using CMS_Business.Repository.IRepository;

namespace CMS_Business.Repository
{
    public class VehicleBookingRepository : IVehicleBookingRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public VehicleBookingRepository(ApplicationDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }
        public async Task<VehicleBookingDTO> Create(VehicleBookingDTO objDTO)
        {
            var obj = _mapper.Map<VehicleBookingDTO, VehicleBooking>(objDTO);
            var addeddObj = _db.VehicleBookings.Add(obj);
            await _db.SaveChangesAsync();
            return _mapper.Map<VehicleBooking, VehicleBookingDTO>(addeddObj.Entity);
        }

        public async Task<int> Delete(int id)
        {
            var obj = await _db.VehicleBookings.FirstOrDefaultAsync(u => u.Id == id);
            if (obj != null)
            {
                _db.VehicleBookings.Remove(obj);
                return await _db.SaveChangesAsync();
            }
            return 0;
        }

        public async Task<VehicleBookingDTO> Get(int id)
        {
            var obj = await _db.VehicleBookings.FirstOrDefaultAsync(u => u.Id == id);
            if (obj != null)
            {
                return _mapper.Map<VehicleBooking, VehicleBookingDTO>(obj);
            }
            return new VehicleBookingDTO();
        }

        public async Task<IEnumerable<VehicleBookingDTO>> GetAll()
        {
            var data = await _db.VehicleBookings.ToListAsync();
            return _mapper.Map<IEnumerable<VehicleBooking>, IEnumerable<VehicleBookingDTO>>(data);
        }

        public async Task<VehicleBookingDTO> Update(VehicleBookingDTO objDTO)
        {
            var objFromDb = await _db.VehicleBookings.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
            if (objFromDb != null)
            {
                objFromDb.DateStart = objDTO.DateStart;
                objFromDb.DateReturn = objDTO.DateReturn;
                objFromDb.Purpose = objDTO.Purpose;
                objFromDb.UserId = objDTO.UserId;
                objFromDb.BorrowerVitrox = objDTO.BorrowerVitrox;
                objFromDb.Status = objDTO.Status;
                objFromDb.ApprovedDate = objDTO.ApprovedDate;
                objFromDb.Remark = objDTO.Remark;
                objFromDb.CreatedByUserId = objDTO.CreatedByUserId;
                objFromDb.CreatedDate = objDTO.CreatedDate;
                objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;
                objFromDb.UpdatedDate = objDTO.UpdatedDate;

                _db.VehicleBookings.Update(objFromDb);
                await _db.SaveChangesAsync();
                return _mapper.Map<VehicleBooking, VehicleBookingDTO>(objFromDb);
            }
            return objDTO;
        }
    }
}
