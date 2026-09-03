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
    public class AccommodationApplicationRepository : IAccommodationApplicationRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;
        private readonly ISqlDataAccess _dbaccess;

        public AccommodationApplicationRepository(ApplicationDbContext db, IMapper mapper, ISqlDataAccess dataAccess)
        {
            _db = db;
            _mapper = mapper;
            _dbaccess = dataAccess;
        }
        public async Task<AccommodationApplicationDTO> Create(AccommodationApplicationDTO objDTO)
        {
            var obj = _mapper.Map<AccommodationApplicationDTO, AccommodationApplication>(objDTO);
            var addeddObj = _db.AccommodationApplications.Add(obj);
            await _db.SaveChangesAsync();
            return _mapper.Map<AccommodationApplication, AccommodationApplicationDTO>(addeddObj.Entity);
        }

        public async Task<int> Delete(int id)
        {
            var obj = await _db.AccommodationApplications.FirstOrDefaultAsync(u => u.Id == id);
            if (obj != null)
            {
                _db.AccommodationApplications.Remove(obj);
                return await _db.SaveChangesAsync();
            }
            return 0;
        }

        public async Task<AccommodationApplicationDTO> Get(int id)
        {
            var obj = await _db.AccommodationApplications.FirstOrDefaultAsync(u => u.Id == id);
            if (obj != null)
            {
                return _mapper.Map<AccommodationApplication, AccommodationApplicationDTO>(obj);
            }
            return new AccommodationApplicationDTO();
        }

        public async Task<IEnumerable<AccommodationApplicationDTO>> GetAll()
        {
            var data = await _db.AccommodationApplications.ToListAsync();
            return _mapper.Map<IEnumerable<AccommodationApplication>, IEnumerable<AccommodationApplicationDTO>>(data);
        }

        public async Task<AccommodationApplicationDTO> Update(AccommodationApplicationDTO objDTO)
        {
            var objFromDb = await _db.AccommodationApplications.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
            if (objFromDb != null)
            {
                objFromDb.AccommodationId = objDTO.AccommodationId;
                objFromDb.StudentId = objDTO.StudentId;
                objFromDb.Status = objDTO.Status;
                objFromDb.CreatedDate = objDTO.CreatedDate;
                objFromDb.ApprovedDate = objDTO.ApprovedDate;
                objFromDb.UpdatedDate = objDTO.UpdatedDate;
                objFromDb.ApprovedBy = objDTO.ApprovedBy;
                objFromDb.UpdatedBy = objDTO.UpdatedBy;
                objFromDb.Reason = objDTO.Reason;
                _db.AccommodationApplications.Update(objFromDb);
                await _db.SaveChangesAsync();
                return _mapper.Map<AccommodationApplication, AccommodationApplicationDTO>(objFromDb);
            }
            return objDTO;
        }
    }
}
