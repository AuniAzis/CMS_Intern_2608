using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_DataAccess.Data;
using CMS_Models;

namespace CMS_Business.Repository
{
    public class CrmActivityRepository : ICrmActivityRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public CrmActivityRepository(ApplicationDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<CrmActivityDTO> Create(CrmActivityDTO objDTO)
        {
            var obj = _mapper.Map<CrmActivityDTO, CrmActivity>(objDTO);
            // set default values here
            obj.CreatedDate = DateTime.UtcNow.AddHours(8);
            obj.UpdatedDate = DateTime.UtcNow.AddHours(8);

            var addedObj =  _db.CrmActivities.Add(obj);
            await _db.SaveChangesAsync();

           return _mapper.Map<CrmActivity, CrmActivityDTO>(addedObj.Entity);
        }

        public async Task<int> Delete(int id)
        {
            var obj = await _db.CrmActivities.FirstOrDefaultAsync(u => u.Id==id);
            if (obj!=null)
            {
                _db.CrmActivities.Remove(obj);
                return await _db.SaveChangesAsync();
            }
            return 0;
        }

        public async Task<CrmActivityDTO> Get(int id)
        {
            var obj = await _db.CrmActivities.FirstOrDefaultAsync(u => u.Id==id);
            if (obj!=null)
            {
               return _mapper.Map<CrmActivity, CrmActivityDTO>(obj);
            }
            return new CrmActivityDTO();
        }

        public async Task<IEnumerable<CrmActivityDTO>> GetAll()
        {
            var data = await _db.CrmActivities.ToListAsync();
            return _mapper.Map<IEnumerable<CrmActivity>, IEnumerable<CrmActivityDTO>>(data);
        }

        public async Task<CrmActivityDTO> Update(CrmActivityDTO objDTO)
        {
            var objFromDb = await _db.CrmActivities.FirstOrDefaultAsync(u => u.Id==objDTO.Id);
            if (objFromDb!=null)
            {
                objFromDb.Remarks = objDTO.Remarks;
                objFromDb.ByUserGuid = objDTO.ByUserGuid;
                objFromDb.CrmIssueId = objDTO.CrmIssueId;
                objFromDb.CreatedDate = objDTO.CreatedDate;
                objFromDb.UpdatedDate = objDTO.UpdatedDate;
                objFromDb.CreatedByUserId = objDTO.CreatedByUserId;

                _db.Update(objFromDb);
                await _db.SaveChangesAsync();
                return _mapper.Map<CrmActivity, CrmActivityDTO>(objFromDb);
            }
            return objDTO;

        }
    }
}
