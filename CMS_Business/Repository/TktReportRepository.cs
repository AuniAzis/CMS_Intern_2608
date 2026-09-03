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
    public class TktReportRepository : ITktReportRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly ISqlDataAccess _db;
        private readonly IMapper _mapper;
        private readonly ILogger<TktReportRepository> _logger;

        public TktReportRepository(IDbContextFactory<ApplicationDbContext> context, ISqlDataAccess db, IMapper mapper, ILogger<TktReportRepository> logger)
        {
            _context = context;
            _db = db;
            _mapper = mapper;
            _logger = logger;

        }

        #region Tickets Charts V1
        public Task<IEnumerable<CountByDateModel>> GetTktTicketsCountFromYear(int year) =>
            _db.LoadDataSQL<CountByDateModel>(
                "Select *, CONCAT('1-', MMM, '-', YYYY) As TheMonthInDate " +
                "from vTktTicketsByYear " +
                "WHERE YYYY =  '" + year + "' " +
                "ORDER BY YYYY, MM"
        );

        public Task<IEnumerable<CountByCategory>> GetTktTicketsCountByCategory(int year, int month) =>
            _db.LoadDataSQL<CountByCategory>(
                "Select *, CONCAT('1-', MMM, '-', YYYY) As TheMonthInDate " +
                "from vTktTicketsByCategory " +
                "WHERE YYYY =  '" + year + "' AND MM =  '" + month + "' " +
                "ORDER BY YYYY, MM"
        );

        public Task<IEnumerable<CountByStatus>> GetTktTicketsCountByStatus(int year, int month) =>
            _db.LoadDataSQL<CountByStatus>(
                "Select *, CONCAT('1-', MMM, '-', YYYY) As TheMonthInDate " +
                "from vTktTicketsByStatus " +
                "WHERE YYYY =  '" + year + "' AND MM =  '" + month + "' " +
                "ORDER BY YYYY, MM"
        );
        #endregion Tickets Charts V1


        #region Ticket Charts V2
        public async Task<IEnumerable<TicketCountBy_Category_DTO>> Get_TicketCount_ByCategory(DateTime? startDate, DateTime? endDate, int? year)
        {
            try
            {
                using var _dbContext = _context.CreateDbContext();
                var query = _dbContext.TktTickets
                    .Include(t => t.TktCategory)
                    .AsQueryable();

                if (startDate.HasValue && endDate.HasValue)
                {
                    query = query.Where(t => t.CreatedDate >= startDate && t.CreatedDate <= endDate);
                }
                else if (year.HasValue)
                {
                    query = query.Where(t => t.CreatedDate.HasValue && t.CreatedDate.Value.Year == year.Value);
                }

                var data = await query
                    .Where(t => t.CreatedDate.HasValue) // Ensure CreatedDate is not null
                    .GroupBy(t => t.TktCategory.Name)
                    .Select(g => new TicketCountBy_Category_DTO
                    {
                        CategoryName = g.Key,
                        TicketCount = g.Count()
                    })
                    .ToListAsync();

                return data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching Ticket Count by Category.");
                throw; // Re-throw or handle as appropriate
            }
        }

        public async Task<IEnumerable<TicketCountBy_Category_Month_DTO>> Get_TicketCount_ByCategory_Month(
                List<int>? selectedMonths,
                List<int>? selectedYears,
                DateTime? startDate,
                DateTime? endDate)
        {
            try
            {
                using var _dbContext = _context.CreateDbContext();
                var query = _dbContext.TktTickets
                    .Include(t => t.TktCategory)
                    .AsQueryable();

                if (startDate.HasValue && endDate.HasValue)
                {
                    query = query.Where(t => t.CreatedDate >= startDate && t.CreatedDate <= endDate);
                }

                if (selectedYears != null && selectedYears.Any())
                {
                    query = query.Where(t => t.CreatedDate.HasValue && selectedYears.Contains(t.CreatedDate.Value.Year));
                }

                if (selectedMonths != null && selectedMonths.Any())
                {
                    query = query.Where(t => t.CreatedDate.HasValue && selectedMonths.Contains(t.CreatedDate.Value.Month));
                }

                var data = await query
                    .Where(t => t.CreatedDate.HasValue)
                    .GroupBy(t => new { t.TktCategory.Name, t.CreatedDate.Value.Month, t.CreatedDate.Value.Year })
                    .Select(g => new TicketCountBy_Category_Month_DTO
                    {
                        CategoryName = g.Key.Name,
                        MonthNumber = g.Key.Month,
                        Year = g.Key.Year,
                        TicketCount = g.Count()
                    })
                    .OrderBy(g => g.Year).ThenBy(g => g.MonthNumber)
                    .ToListAsync();

                return data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching Ticket Count by Category by Month.");
                throw;
            }
        }

        // Method to fetch ticket counts by category and year
        public async Task<IEnumerable<TicketCountBy_Category_Year_DTO>> Get_TicketCount_ByCategory_Year(List<int>? selectedYears)
        {
            try
            {
                using var _dbContext = _context.CreateDbContext();
                var query = _dbContext.TktTickets
                    .Include(t => t.TktCategory)
                    .AsQueryable();

                if (selectedYears != null && selectedYears.Any())
                {
                    query = query.Where(t => t.CreatedDate.HasValue && selectedYears.Contains(t.CreatedDate.Value.Year));
                }

                var data = await query
                    .Where(t => t.CreatedDate.HasValue)
                    .GroupBy(t => new { t.TktCategory.Name, t.CreatedDate.Value.Month, t.CreatedDate.Value.Year })
                    .Select(g => new TicketCountBy_Category_Year_DTO
                    {
                        CategoryName = g.Key.Name,
                        Year = g.Key.Year,
                        TicketCount = g.Count()
                    })
                    .OrderBy(g => g.Year)
                    .ToListAsync();

                return data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching Ticket Count by Category by Month.");
                throw;
            }
        }

        public async Task<IEnumerable<TicketCountBy_Category_DTO>> GetTicketCountByCategoryAll()
        {
            try
            {
                using var _dbContext = _context.CreateDbContext();
                var query = _dbContext.TktTickets
                    .Include(t => t.TktCategory)
                    .AsQueryable();


                var data = await query
                    .Where(t => t.CreatedDate.HasValue) // Ensure CreatedDate is not null
                    .GroupBy(t => t.TktCategory.Name)
                    .Select(g => new TicketCountBy_Category_DTO
                    {
                        CategoryName = g.Key,
                        TicketCount = g.Count()
                    })
                    .ToListAsync();

                return data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching Ticket Count by Category.");
                throw; // Re-throw or handle as appropriate
            }
        }



        // Method to get Ticket Count by Response Time (Inactive)
        public async Task<IEnumerable<TicketCount_ResponseTime_DTO>> Get_Inactive_TicketCount_ByResponseTime(int? categoryId, int? priority, int? year)
        {
            try
            {
                using var _dbContext = _context.CreateDbContext();
                var query = _dbContext.TktTickets
                    .AsQueryable();

                if (categoryId.HasValue)
                {
                    query = query.Where(t => t.TktCategoryId == categoryId.Value);
                }

                if (priority.HasValue)
                {
                    query = query.Where(t => t.Priority == priority.Value);
                }

                if (year.HasValue)
                {
                    query = query.Where(t => t.CreatedDate.HasValue && t.CreatedDate.Value.Year == year.Value);
                }

                // Filter by status "Closed" and ensure CompletedDate and CreatedDate are set
                query = query.Where(t => t.IsClosed == true && t.CompletedDate.HasValue && t.CreatedDate.HasValue);

                var data = await query
                    .Select(t => new
                    {
                        ResponseDays = EF.Functions.DateDiffDay(t.CreatedDate.Value, t.CompletedDate.Value)
                    })
                    .ToListAsync();

                var groupedData = data
                    .GroupBy(d => GetTimeInterval(d.ResponseDays))
                    .Select(g => new TicketCount_ResponseTime_DTO
                    {
                        TimeInterval = g.Key.Interval,
                        TicketCount = g.Count(),
                        TimeIntervalOrder = g.Key.Order
                    })
                    .OrderBy(g => g.TimeIntervalOrder)
                    .ToList();

                return groupedData;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching Ticket Count by Response Time.");
                throw;
            }
        }


        // Method to get Ticket Count by Response Time (Closed)
        public async Task<IEnumerable<TicketCount_ResponseTime_DTO>> Get_Closed_TicketCount_ByResponseTime(int? categoryId, int? priority, int? year)
        {
            try
            {
                using var _dbContext = _context.CreateDbContext();
                var query = _dbContext.TktTickets
                    .AsQueryable();

                if (categoryId.HasValue)
                {
                    query = query.Where(t => t.TktCategoryId == categoryId.Value);
                }

                if (priority.HasValue)
                {
                    query = query.Where(t => t.Priority == priority.Value);
                }

                if (year.HasValue)
                {
                    query = query.Where(t => t.CreatedDate.HasValue && t.CreatedDate.Value.Year == year.Value);
                }

                // Filter by status "Closed" and ensure CompletedDate and CreatedDate are set
                query = query.Where(t => t.Status == "Closed" && t.CompletedDate.HasValue && t.CreatedDate.HasValue);

                var data = await query
                    .Select(t => new
                    {
                        ResponseDays = EF.Functions.DateDiffDay(t.CreatedDate.Value, t.CompletedDate.Value)
                    })
                    .ToListAsync();

                var groupedData = data
                    .GroupBy(d => GetTimeInterval(d.ResponseDays))
                    .Select(g => new TicketCount_ResponseTime_DTO
                    {
                        TimeInterval = g.Key.Interval,
                        TicketCount = g.Count(),
                        TimeIntervalOrder = g.Key.Order
                    })
                    .OrderBy(g => g.TimeIntervalOrder)
                    .ToList();

                return groupedData;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching Ticket Count by Response Time.");
                throw;
            }
        }
        public async Task<IEnumerable<TicketCount_ResponseTime_DTO>> GetClosedTicketCountByResponseTimeAll()
        {
            try
            {
                using var _dbContext = _context.CreateDbContext();
                var query = _dbContext.TktTickets
                    .AsQueryable();

                // Filter by status "Closed" and ensure CompletedDate and CreatedDate are set
                query = query.Where(t => t.Status == "Closed" && t.CompletedDate.HasValue && t.CreatedDate.HasValue);

                var data = await query
                    .Select(t => new
                    {
                        ResponseDays = EF.Functions.DateDiffDay(t.CreatedDate.Value, t.CompletedDate.Value)
                    })
                    .ToListAsync();

                var groupedData = data
                    .GroupBy(d => GetTimeInterval(d.ResponseDays))
                    .Select(g => new TicketCount_ResponseTime_DTO
                    {
                        TimeInterval = g.Key.Interval,
                        TicketCount = g.Count(),
                        TimeIntervalOrder = g.Key.Order
                    })
                    .OrderBy(g => g.TimeIntervalOrder)
                    .ToList();

                return groupedData;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching Ticket Count by Response Time.");
                throw;
            }
        }



        // Method to get Ticket Count by Response Time (In Progress)
        public async Task<IEnumerable<TicketCount_ResponseTime_DTO>> Get_InProgress_TicketCount_ByResponseTime(int? categoryId, int? priority)
        {
            try
            {
                using var _dbContext = _context.CreateDbContext();
                var query = _dbContext.TktTickets.AsQueryable();

                if (categoryId.HasValue)
                {
                    query = query.Where(t => t.TktCategoryId == categoryId.Value);
                }

                if (priority.HasValue)
                {
                    query = query.Where(t => t.Priority == priority.Value);
                }

                // Filter by status "In Progress" and ensure CreatedDate is set
                query = query.Where(t => t.Status == "In Progress" && t.CreatedDate.HasValue);

                var data = await query
                    .Select(t => new
                    {
                        ResponseDays = EF.Functions.DateDiffDay(t.CreatedDate.Value, DateTime.UtcNow.AddHours(8))
                    })
                    .ToListAsync();

                var groupedData = data
                    .GroupBy(d => GetTimeInterval(d.ResponseDays))
                    .Select(g => new TicketCount_ResponseTime_DTO
                    {
                        TimeInterval = g.Key.Interval,
                        TicketCount = g.Count(),
                        TimeIntervalOrder = g.Key.Order
                    })
                    .OrderBy(g => g.TimeIntervalOrder)
                    .ToList();

                return groupedData;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching In Progress Ticket Count by Response Time.");
                throw;
            }
        }

        public async Task<IEnumerable<TicketCount_ResponseTime_DTO>> GetInProgressTicketCountByResponseTimeAll()
        {
            try
            {
                using var _dbContext = _context.CreateDbContext();
                var query = _dbContext.TktTickets
                    .AsQueryable();

                // Filter by status "In Progress" and ensure CreatedDate is set
                query = query.Where(t => t.Status == "In Progress" && t.CreatedDate.HasValue);

                var data = await query
                    .Select(t => new
                    {
                        ResponseDays = EF.Functions.DateDiffDay(t.CreatedDate.Value, DateTime.UtcNow.AddHours(8))
                    })
                    .ToListAsync();

                var groupedData = data
                    .GroupBy(d => GetTimeInterval(d.ResponseDays))
                    .Select(g => new TicketCount_ResponseTime_DTO
                    {
                        TimeInterval = g.Key.Interval,
                        TicketCount = g.Count(),
                        TimeIntervalOrder = g.Key.Order
                    })
                    .OrderBy(g => g.TimeIntervalOrder)
                    .ToList();

                return groupedData;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching In Progress Ticket Count by Response Time.");
                throw;
            }
        }


        // Method to get Ticket Count by Status (Year Filter)
        public async Task<IEnumerable<TicketCountBy_Status_DTO>> Get_TicketCount_ByStatus(int? year)
        {
            try
            {
                using var _dbContext = _context.CreateDbContext();
                var query = _dbContext.TktTickets
                    .AsQueryable();

                if (year.HasValue)
                {
                    query = query.Where(t => t.CreatedDate.HasValue && t.CreatedDate.Value.Year == year.Value);
                }

                var data = await query
                    .Where(t => t.Status != null) // Ensure Status is not null
                    .GroupBy(t => t.Status)
                    .Select(g => new TicketCountBy_Status_DTO
                    {
                        Status = g.Key,
                        TicketCount = g.Count()
                    })
                    .ToListAsync();

                return data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching Ticket Count by Status.");
                throw;
            }
        }

        // Method to get Ticket Count by Status (Custom Date Range Filter) 
        public async Task<IEnumerable<TicketCountBy_Status_DTO>> Get_TicketCount_ByStatus_CustomDateRange(DateTime? startDate, DateTime? endDate)
        {
            try
            {
                using var _dbContext = _context.CreateDbContext();
                var query = _dbContext.TktTickets.AsQueryable();

                if (startDate.HasValue && endDate.HasValue)
                {
                    query = query.Where(t => t.CreatedDate >= startDate.Value && t.CreatedDate <= endDate.Value);
                }

                var data = await query
                    .Where(t => t.Status != null) // Ensure Status is not null
                    .GroupBy(t => t.Status)
                    .Select(g => new TicketCountBy_Status_DTO
                    {
                        Status = g.Key,
                        TicketCount = g.Count()
                    })
                    .ToListAsync();

                return data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching Ticket Count by Status with Custom Date Range.");
                throw;
            }
        }

        // Helper method to determine time intervals
        private (string Interval, int Order) GetTimeInterval(int days)
        {
            if (days >= 1 && days <= 3)
                return ("1 to 3 days", 1);
            else if (days >= 4 && days <= 6)
                return ("4 to 6 days", 2);
            else if (days >= 7 && days <= 9)
                return ("7 to 9 days", 3);
            else if (days >= 10 && days <= 14)
                return ("10 to 14 days", 4);
            else if (days >= 15 && days <= 30)
                return ("15 to 30 days", 5);
            else
                return ("More than 30 days", 6);
        }

        // Method to get available years for filters
        public async Task<List<int>> GetAvailableYearsAsync()
        {
            using var _dbContext = _context.CreateDbContext();
            return await _dbContext.TktTickets
                .Where(t => t.CreatedDate.HasValue)
                .Select(t => t.CreatedDate.Value.Year)
                .Distinct()
                .OrderBy(y => y)
                .ToListAsync();
        }

        public async Task<List<int>> GetAvailableMonthsAsync()
        {
            using var _dbContext = _context.CreateDbContext();
            return await _dbContext.TktTickets
                .Where(t => t.CreatedDate.HasValue)
                .Select(t => t.CreatedDate.Value.Month)
                .Distinct()
                .OrderBy(y => y)
                .ToListAsync();
        }
        #endregion Ticket Charts

        #region Ticket Charts - Status Bar
        public async Task<int> GetCount_AllTickets()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var totalTickets = await _db.TktTickets.CountAsync();
                return totalTickets;
            }
        }

        public async Task<int> GetCount_OpenTickets()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var totalOpenTickets = await _db.TktTickets
                                            .Where(t => t.Status == "Open")
                                            .CountAsync();
                return totalOpenTickets;
            }
        }

        public async Task<int> GetCount_WIPTickets()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var totalOpenTickets = await _db.TktTickets
                                            .Where(t => t.Status == "In Progress")
                                            .CountAsync();
                return totalOpenTickets;
            }
        }

        public async Task<int> GetCount_ActiveTickets()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var totalOpenTickets = await _db.TktTickets
                                            .Where(t => t.IsClosed == false)
                                            .CountAsync();
                return totalOpenTickets;
            }
        }

        public async Task<int> GetCount_InactiveTickets()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var totalOpenTickets = await _db.TktTickets
                                            .Where(t => t.IsClosed == true)
                                            .CountAsync();
                return totalOpenTickets;
            }
        }

        public async Task<TimeSpan> GetCount_AverageResponseTime_Inactive()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var tickets = await _db.TktTickets
                                       .Where(t => t.CreatedDate.HasValue && t.CompletedDate.HasValue)
                                       .ToListAsync();

                if (tickets == null || !tickets.Any())
                {
                    return TimeSpan.Zero;
                }

                double totalHours = tickets
                                    .Select(t => (t.CompletedDate.Value - t.CreatedDate.Value).TotalHours)
                                    .Sum();

                double averageHours = totalHours / tickets.Count;

                TimeSpan averageTimeSpan = TimeSpan.FromHours(averageHours);

                return averageTimeSpan;
            }
        }

        //public async Task<TimeSpan> GetCount_AverageResponseTime_InProgress()
        //{
        //    using (ApplicationDbContext _db = _context.CreateDbContext())
        //    {
        //        var query = from t in _db.TktTickets
        //                    join u in _db.TktTicketUpdates on t.Id equals u.TktTicketId
        //                    where t.CreatedDate.HasValue && u.CreatedDate.HasValue
        //                    select new
        //                    {
        //                        CreatedDate = t.CreatedDate.Value,
        //                        InProgressDate = u.CreatedDate.Value
        //                    };

        //        var list = await query.ToListAsync();

        //        if (list == null || !list.Any())
        //        {
        //            return TimeSpan.Zero;
        //        }

        //        // Total hours = InProgressDate - CreatedDate 
        //        double totalHours = list
        //                           .Select(t => (t.InProgressDate - t.CreatedDate).TotalHours)
        //                           .Sum();

        //        // Average hours
        //        double averageHours = totalHours / list.Count;

        //        TimeSpan averageTimeSpan = TimeSpan.FromHours(averageHours);

        //        return averageTimeSpan;
        //    }
        //}
        public async Task<TimeSpan> GetCount_AverageResponseTime_InProgress()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var tickets = await _db.TktTickets
                                       .Where(t => t.CreatedDate.HasValue && t.WIPDate.HasValue)
                                       .ToListAsync();

                if (tickets == null || !tickets.Any())
                {
                    return TimeSpan.Zero;
                }

                double totalHours = tickets
                                    .Select(t => (t.WIPDate.Value - t.CreatedDate.Value).TotalHours)
                                    .Sum();

                double averageHours = totalHours / tickets.Count;

                TimeSpan averageTimeSpan = TimeSpan.FromHours(averageHours);

                return averageTimeSpan;
            }
        }

        public async Task<TimeSpan> GetCount_AverageResponseTime_Closed()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var tickets = await _db.TktTickets
                                       .Where(t => t.CreatedDate.HasValue && t.CompletedDate.HasValue && t.Status == "Closed")
                                       .ToListAsync();

                if (tickets == null || !tickets.Any())
                {
                    return TimeSpan.Zero;
                }

                double totalHours = tickets
                                    .Select(t => (t.CompletedDate.Value - t.CreatedDate.Value).TotalHours)
                                    .Sum();

                double averageHours = totalHours / tickets.Count;

                TimeSpan averageTimeSpan = TimeSpan.FromHours(averageHours);

                return averageTimeSpan;
            }
        }
        #endregion Ticket Charts - Status Bar


    }
}
