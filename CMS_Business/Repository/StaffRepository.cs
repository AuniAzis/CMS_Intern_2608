using AutoMapper;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_DataAccess.Data;
using CMS_Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository
{
    public class StaffRepository : IStaffRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public StaffRepository(ApplicationDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<StaffDTO> Create(StaffDTO objDTO)
        {
            var obj = _mapper.Map<StaffDTO, Staff>(objDTO);
            var addedObj = _db.Staffs.Add(obj);
            await _db.SaveChangesAsync();

            return _mapper.Map<Staff, StaffDTO>(addedObj.Entity);
        }

        public async Task<int> Delete(int id)
        {
            var obj = await _db.Staffs.FirstOrDefaultAsync(u => u.Id == id);
            if (obj != null)
            {
                _db.Staffs.Remove(obj);
                return await _db.SaveChangesAsync();
            }
            return 0;
        }

        public async Task<StaffDTO> Get(int id)
        {
            var obj = await _db.Staffs.FirstOrDefaultAsync(u => u.Id == id);
            if (obj != null)
            {
                return _mapper.Map<Staff, StaffDTO>(obj);
            }
            return new StaffDTO();
        }

        public async Task<IEnumerable<StaffDTO>> GetAll()
        {
            var data = await _db.Staffs.ToListAsync();
            return _mapper.Map<IEnumerable<Staff>, IEnumerable<StaffDTO>>(data);
        }

        public async Task<IEnumerable<StaffLookup>> GetLookup()
        {
            var data = await _db.Staffs.Where(x=>x.IsReportingManager == true).OrderBy(o => o.Name).ToListAsync();
            return _mapper.Map<IEnumerable<Staff>, IEnumerable<StaffLookup>>(data);
        }

        public async Task<Guid> GetManagerEmail(Guid userID)
        {
            try
            {
                var staff = await _db.Staffs.Where(u => u.UserId == userID).FirstOrDefaultAsync();

                if (staff != null && staff.ManagerId != null)
                {
                    var manager = await _db.Staffs.FirstOrDefaultAsync(s => s.Id == staff.ManagerId.Value);

                    if (manager != null)
                    {
                        // Add logging to track values for debugging
                        Console.WriteLine($"Staff: {staff.Id}, ManagerId: {staff.ManagerId.Value}, Manager: {manager.Id}, Manager.UserId: {manager.UserId}");

                        return manager.UserId;
                    }
                }
            }
            catch (Exception ex)
            {
                // Add logging for any exceptions that might occur during database operations.
                // For example: logger.LogError(ex, "Error in GetManagerUserId for UserID: {userID}", userID);
            }

            return Guid.Empty; // If there's an issue or if the manager doesn't exist, return Guid.Empty.
        }

        public async Task<StaffDTO> GetManagerEmail2(Guid userID)
        {
            var obj = await _db.Staffs.FirstOrDefaultAsync(u => u.UserId == userID);
            if (obj.ManagerId != null)
            {
                var manager = await _db.Staffs.FirstOrDefaultAsync(s => s.Id == obj.ManagerId.Value);
                if (manager != null)
                {
                    return _mapper.Map<Staff, StaffDTO>(manager);
                }
                
            }
            return new StaffDTO();
        }

        public async Task<StaffDTO> GetStaffByCurrentUserId(Guid currentUserId)
        {
            var obj = await _db.Staffs.FirstOrDefaultAsync(u => u.UserId == currentUserId);
            if (obj != null)
            {
                return _mapper.Map<Staff, StaffDTO>(obj);
            }
            return new StaffDTO();
        }

        public async Task<StaffDTO> Update(StaffDTO objDTO)
        {
            var objFromDb = await _db.Staffs.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
            if (objFromDb != null)
            {
                objFromDb.Name = objDTO.Name;
                objFromDb.Email = objDTO.Email;
                objFromDb.UserId = objDTO.UserId;
                objFromDb.ManagerId = objDTO.ManagerId;
                objFromDb.IsReportingManager = objDTO.IsReportingManager;
                objFromDb.HaveReportingManager = objDTO.HaveReportingManager;
                objFromDb.IsResigned = objDTO.IsResigned;
                objFromDb.CreatedByUserId = objDTO.CreatedByUserId;
                objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;
                objFromDb.CreatedDate = objDTO.CreatedDate;
                objFromDb.UpdatedDate = objDTO.UpdatedDate;
                objFromDb.Designation = objDTO.Designation;

                _db.Staffs.Update(objFromDb);
                await _db.SaveChangesAsync();
                return _mapper.Map<Staff, StaffDTO>(objFromDb);
            }
            return objDTO;
        }

        public async Task<string?> GetStaffNameById(Guid userId)
        {
            var user = await _db.Staffs.FirstOrDefaultAsync(u => u.UserId == userId);
            return user.Name;
        }
    }
}
