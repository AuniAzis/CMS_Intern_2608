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
    public class VehicleDetailRepository : IVehicleDetailRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public VehicleDetailRepository(ApplicationDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }
        public async Task<VehicleDetailDTO> Create(VehicleDetailDTO objDTO)
        {
            var obj = _mapper.Map<VehicleDetailDTO, VehicleDetail>(objDTO);
            var addeddObj = _db.VehicleDetails.Add(obj);
            await _db.SaveChangesAsync();
            return _mapper.Map<VehicleDetail, VehicleDetailDTO>(addeddObj.Entity);
        }

        public async Task<int> Delete(int id)
        {
            var obj = await _db.VehicleDetails.FirstOrDefaultAsync(u => u.Id == id);
            if (obj != null)
            {
                _db.VehicleDetails.Remove(obj);
                return await _db.SaveChangesAsync();
            }
            return 0; 
        }

        public async Task<VehicleDetailDTO> Get(int id)
        {
            var obj = await _db.VehicleDetails.FirstOrDefaultAsync(u => u.Id == id);
            if (obj != null)
            {
                return _mapper.Map<VehicleDetail, VehicleDetailDTO>(obj);
            }
            return new VehicleDetailDTO();
        }

        public async Task<IEnumerable<VehicleDetailDTO>> GetAll()
        {
            var data = await _db.VehicleDetails.ToListAsync();
            return _mapper.Map<IEnumerable<VehicleDetail>, IEnumerable<VehicleDetailDTO>>(data);
        }
        public async Task<IEnumerable<VehicleDetailLookup>> GetLookup()
        {
            var data = await _db.VehicleDetails.OrderBy(o => o.VehicleName).ToListAsync();
            var result = data.Select(d => new VehicleDetailLookup
            {
                VehicleDetailId = d.Id,
                VehicleName = d.VehicleName,
                TypeName = $"{d.VehicleName} - {d.NumberPlat} ({d.Capacity})"
            });
            return result.ToList();
        }
        public async Task<VehicleDetailDTO> Update(VehicleDetailDTO objDTO)
        {
            var objFromDb = await _db.VehicleDetails.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
            if (objFromDb != null)
            {
                objFromDb.VehicleType = objDTO.VehicleType;
                objFromDb.VehicleName = objDTO.VehicleName;
                objFromDb.NumberPlat = objDTO.NumberPlat;
                objFromDb.IsAvailable = objDTO.IsAvailable;
                objFromDb.CreatedByUserId = objDTO.CreatedByUserId;
                objFromDb.CreatedDate = objDTO.CreatedDate;
                objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;
                objFromDb.UpdatedDate = objDTO.UpdatedDate;
                objFromDb.Capacity = objDTO.Capacity;
                objFromDb.Remark = objDTO.Remark;

                _db.VehicleDetails.Update(objFromDb);
                await _db.SaveChangesAsync();
                return _mapper.Map<VehicleDetail, VehicleDetailDTO>(objFromDb);
            }
            return objDTO;
        }
    }
}
