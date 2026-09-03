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
    public class PublicHolidayRepository : IPublicHolidayRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public PublicHolidayRepository(ApplicationDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }
        public async Task<PublicHolidayDTO> Create(PublicHolidayDTO objDTO)
        {
            var obj = _mapper.Map<PublicHolidayDTO, PublicHoliday>(objDTO);
            var addeddObj = _db.PublicHolidays.Add(obj);
            await _db.SaveChangesAsync();
            return _mapper.Map<PublicHoliday, PublicHolidayDTO>(addeddObj.Entity);
        }

        public async Task<int> Delete(int id)
        {
            var obj = await _db.PublicHolidays.FirstOrDefaultAsync(u => u.Id == id);
            if (obj != null)
            {
                _db.PublicHolidays.Remove(obj);
                return await _db.SaveChangesAsync();
            }
            return 0;
        }

        public async Task<PublicHolidayDTO> Get(int id)
        {
            var obj = await _db.PublicHolidays.FirstOrDefaultAsync(u => u.Id == id);
            if (obj != null)
            {
                return _mapper.Map<PublicHoliday, PublicHolidayDTO>(obj);
            }
            return new PublicHolidayDTO();
        }

        public async Task<IEnumerable<PublicHolidayDTO>> GetAll()
        {
            var data = await _db.PublicHolidays.ToListAsync();
            return _mapper.Map<IEnumerable<PublicHoliday>, IEnumerable<PublicHolidayDTO>>(data);
        }

        public async Task<IEnumerable<PublicHolidayDTO>> GetPublicHolidays(DateTime startDate, DateTime endDate)
        {
            var data = await _db.PublicHolidays.Where(ph => ph.StartDate <= endDate && ph.EndDate >= startDate).ToListAsync();
            return _mapper.Map<IEnumerable<PublicHoliday>, IEnumerable<PublicHolidayDTO>>(data);
        }

        public async Task<PublicHolidayDTO> Update(PublicHolidayDTO objDTO)
        {
            var objFromDb = await _db.PublicHolidays.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
            if (objFromDb != null)
            {
                objFromDb.HolidayName = objDTO.HolidayName;
                objFromDb.Day = objDTO.Day;
                objFromDb.StartDate = objDTO.StartDate;
                objFromDb.EndDate = objDTO.EndDate;
                objFromDb.CreatedByUserId = objDTO.CreatedByUserId;
                objFromDb.CreatedDate = objDTO.CreatedDate;
                objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;
                objFromDb.UpdatedDate = objDTO.UpdatedDate;

                _db.PublicHolidays.Update(objFromDb);
                await _db.SaveChangesAsync();
                return _mapper.Map<PublicHoliday, PublicHolidayDTO>(objFromDb);
            }
            return objDTO;
        }

        public async Task<DateTime> CalculateWorkingDaysAgo(DateTime currentDate, int days)
        {
            var publicHolidays = await GetAll();
            var date = currentDate;
            var workingDays = 0;

            while (workingDays < days)
            {
                date = date.AddDays(-1);
                if (IsWorkingDay(date, publicHolidays))
                {
                    workingDays++;
                }
            }

            return date;
        }

        public async Task<int> CalculateWorkingDaysOpen(DateTime createdDate, DateTime currentDate)
        {
            var publicHolidays = await GetAll();
            var date = createdDate;
            var workingDays = 0;

            while (date < currentDate)
            {
                date = date.AddDays(1);
                if (IsWorkingDay(date, publicHolidays))
                {
                    workingDays++;
                }
            }

            return workingDays;
        }

        private bool IsWorkingDay(DateTime date, IEnumerable<PublicHolidayDTO> publicHolidays)
        {
            return date.DayOfWeek != DayOfWeek.Saturday
                   && date.DayOfWeek != DayOfWeek.Sunday
                   && !publicHolidays.Any(h => date.Date >= h.StartDate.Date && date.Date <= h.EndDate.Date);
        }

    }
}
