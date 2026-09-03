using CMS_DataAccess;
using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IPublicHolidayRepository
    {
        public Task<PublicHolidayDTO> Create(PublicHolidayDTO objDTO);
        public Task<PublicHolidayDTO> Update(PublicHolidayDTO objDTO);
        public Task<int> Delete(int id);
        public Task<PublicHolidayDTO> Get(int id);
        public Task<IEnumerable<PublicHolidayDTO>> GetAll();
        public Task<IEnumerable<PublicHolidayDTO>> GetPublicHolidays(DateTime startDate, DateTime endDate);
        public Task<DateTime> CalculateWorkingDaysAgo(DateTime currentDate, int days);
        public Task<int> CalculateWorkingDaysOpen(DateTime createdDate, DateTime currentDate);
    }
}
