using AutoMapper;
using Microsoft.EntityFrameworkCore;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess.Data;
using CMS_Models;
using CMS_DataAccess.Dapper.DataDataAccess;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;

namespace CMS_Business.Repository
{
    public class CrmLeadsReportRepository : ICrmLeadsReportRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context; // private readonly ApplicationDbContext _db;
        private readonly ISqlDataAccess _db;
        private readonly IMapper _mapper;
        private readonly ILogger<CrmLeadsReportRepository> _logger; 

        public CrmLeadsReportRepository(IDbContextFactory<ApplicationDbContext> context, ISqlDataAccess db, IMapper mapper, ILogger<CrmLeadsReportRepository> logger)
        {
            _context = context;
            _db = db;
            _mapper = mapper;
            _logger = logger;

        }

        #region CrmLeads 
        public async Task<IEnumerable<ReportModel>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await (from l in _db.CrmLeads
                                  join i in _db.CrmIssues on l.Id equals i.CrmLeadId into temp
                                  from t in temp.DefaultIfEmpty()
                                  select new ReportModel
                                  {
                                      CrmLeadId = l.Id,
                                      FirstName = l.FirstName,
                                      IssueTitle = t.Title,
                                      UpdatedDate = t.UpdatedDate
                                  }).ToListAsync();

                return data.OrderBy(x => x.FirstName).ThenBy(x => x.IssueTitle);

                //return _mapper.Map<IEnumerable<School>, IEnumerable<SchoolDTO>>(data);
            }

        }

        public Task<IEnumerable<CountByDateModel>> GetAllCrmLeadsCount() =>
            _db.LoadDataSQL<CountByDateModel>(
                "Select *, CONCAT('1-', MMM, '-', YYYY) As TheMonthInDate " +
                "from vCrmLeadsByYear " +
                "ORDER BY YYYY, MM"

        );       
        
        public Task<IEnumerable<CountByDateModel>> GetCrmLeadsCountFromYear(int year) =>
            _db.LoadDataSQL<CountByDateModel>(
                "Select *, CONCAT('1-', MMM, '-', YYYY) As TheMonthInDate " +
                "from vCrmLeadsByYear " +
                "WHERE YYYY =  '" + year + "' " +
                "ORDER BY YYYY, MM"
        );
        
        public Task<IEnumerable<CountByDateModel>> GetCrmLeadsCountFromYearEvent(int year) =>
            _db.LoadDataSQL<CountByDateModel>(
                "Select *, CONCAT('1-', MMM, '-', YYYY) As TheMonthInDate " +
                "from vCrmLeadsByYearEvent " +
                "WHERE YYYY =  '" + year + "' " +
                "ORDER BY YYYY, MM"
        );

        public Task<IEnumerable<CountByCategoryID>> GetCrmLeadsCountByCategory(int year, int month) =>
            _db.LoadDataSQL<CountByCategoryID>(
                "Select *, CONCAT('1-', MMM, '-', YYYY) As TheMonthInDate " +
                "from vCrmLeadsByEventCategory " +
                "WHERE YYYY =  '" + year + "' AND MM =  '" + month + "' " +
                "ORDER BY YYYY, MM"
        );

        public Task<IEnumerable<CountDataEventLeadCategory>> GetCrmLeadsCountByEventLeadCategory(int year, string eventcategory) =>
            _db.LoadDataSQL<CountDataEventLeadCategory>(
                "Select *, CONCAT('1-', MMM, '-', YYYY) As TheMonthInDate " +
                "from vCrmLeadsByEventLeadCategory " +
                "WHERE YYYY =  '" + year + "' AND EventCategoryName =  '" + eventcategory + "' " +
                "ORDER BY YYYY, MM"
        );

        public Task<IEnumerable<CountByStatus>> GetCrmLeadsCountByStatus(int year, int month) =>
            _db.LoadDataSQL<CountByStatus>(
                "Select *, CONCAT('1-', MMM, '-', YYYY) As TheMonthInDate " +
                "from vCrmLeadsByStatus " +
                "WHERE YYYY =  '" + year + "' AND MM =  '" + month + "' " +
                "ORDER BY YYYY, MM"
        );
        
        public Task<IEnumerable<CountByHotList>> GetCrmLeadsCountByStatusYear(int year) =>
            _db.LoadDataSQL<CountByHotList>(
                "Select * " +
                "from vCrmLeadsByStatusEventYear " +
                "WHERE YYYY =  '" + year + "' " 
        );

        public Task<IEnumerable<CountDataCategory>> GetCategoryCrmLeadsCount(int year) =>
            _db.LoadDataSQL<CountDataCategory>(
                "Select *, CONCAT('1-', MMM, '-', YYYY) As TheMonthInDate " +
                "from vCrmLeadsByLeadCategory " +
                "WHERE YYYY =  '" + year + "' " +
                "ORDER BY YYYY, MM"
        );
        #endregion CrmLeads 

    }
}
