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
    public class CrmIssueWatcherRepository : ICrmIssueWatcherRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public CrmIssueWatcherRepository(ApplicationDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<CrmIssueWatcherDTO> Create(CrmIssueWatcherDTO objDTO)
        {
            var obj = _mapper.Map<CrmIssueWatcherDTO, CrmIssueWatcher>(objDTO);
            // set default values here.
            obj.CreatedDate = DateTime.UtcNow.AddHours(8);
            obj.UpdatedDate = DateTime.UtcNow.AddHours(8);

            var addedObj =  _db.CrmIssueWatchers.Add(obj);
            await _db.SaveChangesAsync();

           return _mapper.Map<CrmIssueWatcher, CrmIssueWatcherDTO>(addedObj.Entity);
        }

        public async Task<int> Delete(int id)
        {
            var obj = await _db.CrmIssueWatchers.FirstOrDefaultAsync(u => u.Id==id);
            if (obj!=null)
            {
                _db.CrmIssueWatchers.Remove(obj);
                return await _db.SaveChangesAsync();
            }
            return 0;
        }

        public async Task<CrmIssueWatcherDTO> Get(int id)
        {
            var obj = await _db.CrmIssueWatchers.FirstOrDefaultAsync(u => u.Id==id);
            if (obj!=null)
            {
               return _mapper.Map<CrmIssueWatcher, CrmIssueWatcherDTO>(obj);
            }
            return new CrmIssueWatcherDTO();
        }

        public async Task<IEnumerable<CrmIssueWatcherDTO>> GetAll()
        {
            var data = await _db.CrmIssueWatchers.ToListAsync();
            return _mapper.Map<IEnumerable<CrmIssueWatcher>, IEnumerable<CrmIssueWatcherDTO>>(data);
        }

        public async Task<CrmIssueWatcherDTO> Update(CrmIssueWatcherDTO objDTO)
        {
            var objFromDb = await _db.CrmIssueWatchers.FirstOrDefaultAsync(u => u.Id==objDTO.Id);
            if (objFromDb!=null)
            {
                objFromDb.ByUserId = objDTO.ByUserId;
                objFromDb.IsActive = objDTO.IsActive;
                objFromDb.CrmIssueId = objDTO.CrmIssueId;

                objFromDb.CreatedDate = objDTO.CreatedDate;
                objFromDb.UpdatedDate = objDTO.UpdatedDate;


                _db.Update(objFromDb);
                await _db.SaveChangesAsync();
                return _mapper.Map<CrmIssueWatcher, CrmIssueWatcherDTO>(objFromDb);
            }
            return objDTO;

        }
    }
}
