using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMS_Models;
using Microsoft.EntityFrameworkCore;

namespace CMS_Business.Repository.IRepository
{
    public interface ICrmLeadsReportRepository
    {
        public Task<IEnumerable<ReportModel>> GetAll();

        // --- Leads ---
        public Task<IEnumerable<CountByDateModel>> GetAllCrmLeadsCount();
        public Task<IEnumerable<CountByDateModel>> GetCrmLeadsCountFromYear(int year);
        public Task<IEnumerable<CountByDateModel>> GetCrmLeadsCountFromYearEvent(int year);
        public Task<IEnumerable<CountByCategoryID>> GetCrmLeadsCountByCategory(int year, int month);
        public Task<IEnumerable<CountByStatus>> GetCrmLeadsCountByStatus(int year, int month);
        public Task<IEnumerable<CountByHotList>> GetCrmLeadsCountByStatusYear(int year);
        public Task<IEnumerable<CountDataCategory>> GetCategoryCrmLeadsCount(int year);
        public Task<IEnumerable<CountDataEventLeadCategory>> GetCrmLeadsCountByEventLeadCategory(int year, string eventcategory);

    }
}
