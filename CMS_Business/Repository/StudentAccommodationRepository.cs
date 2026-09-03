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
    public class StudentAccommodationRepository : IStudentAccommodationRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public StudentAccommodationRepository(ApplicationDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<StudentAccommodationDTO> Create(StudentAccommodationDTO objDTO)
        {
            var obj = _mapper.Map<StudentAccommodationDTO, StudentAccommodation>(objDTO);
            var addeddObj = _db.StudentAccommodations.Add(obj);
            await _db.SaveChangesAsync();
            return _mapper.Map<StudentAccommodation, StudentAccommodationDTO>(addeddObj.Entity);
        }

        public async Task<int> Delete(int id)
        {
            var obj = await _db.StudentAccommodations.FirstOrDefaultAsync(u => u.Id == id);
            if (obj != null)
            {
                _db.StudentAccommodations.Remove(obj);
                return await _db.SaveChangesAsync();
            }
            return 0;
        }

        public async Task<StudentAccommodationDTO> Get(int id)
        {
            var obj = await _db.StudentAccommodations.FirstOrDefaultAsync(u => u.Id == id);
            if (obj != null)
            {
                return _mapper.Map<StudentAccommodation, StudentAccommodationDTO>(obj);
            }
            return new StudentAccommodationDTO();
        }

        public async Task<StudentAccommodationDTO> GetByStudentId(int studentid)
        {
            var obj = await _db.StudentAccommodations.FirstOrDefaultAsync(u => u.StudentId == studentid);
            if (obj != null)
            {
                return _mapper.Map<StudentAccommodation, StudentAccommodationDTO>(obj);
            }
            return new StudentAccommodationDTO();
        }

        public async Task<IEnumerable<StudentAccommodationDTO>> GetAll()
        {
            var data = await _db.StudentAccommodations.ToListAsync();
            return _mapper.Map<IEnumerable<StudentAccommodation>, IEnumerable<StudentAccommodationDTO>>(data);
        }

        public async Task<StudentAccommodationDTO> Update(StudentAccommodationDTO objDTO)
        {
            var objFromDb = await _db.StudentAccommodations.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
            if (objFromDb != null)
            {
                objFromDb.StudentId = objDTO.StudentId;
                objFromDb.AccommodationId = objDTO.AccommodationId;
                //objFromDb.RoomType = objDTO.RoomType;
                //objFromDb.Price = objDTO.Price;
                objFromDb.CheckInDate = objDTO.CheckInDate;
                objFromDb.CheckOutDate = objDTO.CheckOutDate;
                //objFromDb.Facility = objDTO.Facility;
                objFromDb.CreatedByUserId = objDTO.CreatedByUserId;
                objFromDb.CreatedDate = objDTO.CreatedDate;
                objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;
                objFromDb.UpdatedDate = objDTO.UpdatedDate;
                //objFromDb.Status = objDTO.Status;
                //objFromDb.AppliedDate = objDTO.AppliedDate;
                //objFromDb.ApproveDate = objDTO.ApproveDate;
                objFromDb.VehiclePlate = objDTO.VehiclePlate;
                _db.StudentAccommodations.Update(objFromDb);
                await _db.SaveChangesAsync();
                return _mapper.Map<StudentAccommodation, StudentAccommodationDTO>(objFromDb);
            }
            return objDTO;
        }
    }
}
