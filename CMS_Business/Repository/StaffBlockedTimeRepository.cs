using AutoMapper;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_DataAccess.Data;
using CMS_Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CMS_Business.Repository
{
    public class StaffBlockedTimeRepository : IStaffBlockedTimeRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public StaffBlockedTimeRepository(ApplicationDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<StaffBlockedTimeDTO> Create(StaffBlockedTimeDTO dto)
        {
            var entity = _mapper.Map<StaffBlockedTimeDTO, StaffBlockedTime>(dto);
            var added = _db.StaffBlockedTimes.Add(entity);
            await _db.SaveChangesAsync();
            return _mapper.Map<StaffBlockedTimeDTO>(added.Entity);
        }

        public async Task<int> Delete(int id)
        {
            var entity = await _db.StaffBlockedTimes.FirstOrDefaultAsync(x => x.Id == id);
            if (entity == null) return 0;
            _db.StaffBlockedTimes.Remove(entity);
            return await _db.SaveChangesAsync();
        }


        public async Task<IEnumerable<StaffBlockedTimeDTO>> GetAllByLeccturerId(Guid LeccturerId)
        {
            var list = await _db.StaffBlockedTimes.Where(x => x.LeccturerId == LeccturerId).ToListAsync();
            return _mapper.Map<IEnumerable<StaffBlockedTimeDTO>>(list);
        }

    }
}
