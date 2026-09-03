using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface ITktReportRepository
    {
        #region Tickets Charts V1
        public Task<IEnumerable<CountByDateModel>> GetTktTicketsCountFromYear(int year);
        public Task<IEnumerable<CountByCategory>> GetTktTicketsCountByCategory(int year, int month);
        public Task<IEnumerable<CountByStatus>> GetTktTicketsCountByStatus(int year, int month);
        #endregion Tickets Charts V1


        #region Tickets Charts V2
        public Task<IEnumerable<TicketCountBy_Category_DTO>> Get_TicketCount_ByCategory(DateTime? startDate, DateTime? endDate, int? year);
        public Task<IEnumerable<TicketCountBy_Category_Month_DTO>> Get_TicketCount_ByCategory_Month(
                List<int>? selectedMonths,
                List<int>? selectedYears,
                DateTime? startDate,
                DateTime? endDate);
        public Task<IEnumerable<TicketCountBy_Category_Year_DTO>> Get_TicketCount_ByCategory_Year(List<int>? selectedYears);
        public Task<IEnumerable<TicketCountBy_Category_DTO>> GetTicketCountByCategoryAll();
        public Task<IEnumerable<TicketCount_ResponseTime_DTO>> Get_Inactive_TicketCount_ByResponseTime(int? categoryId, int? priority, int? year);
        public Task<IEnumerable<TicketCount_ResponseTime_DTO>> Get_Closed_TicketCount_ByResponseTime(int? categoryId, int? priority, int? year);
        public Task<IEnumerable<TicketCount_ResponseTime_DTO>> GetClosedTicketCountByResponseTimeAll();
        public Task<IEnumerable<TicketCount_ResponseTime_DTO>> Get_InProgress_TicketCount_ByResponseTime(int? categoryId, int? priority);
        public Task<IEnumerable<TicketCount_ResponseTime_DTO>> GetInProgressTicketCountByResponseTimeAll();

        public Task<IEnumerable<TicketCountBy_Status_DTO>> Get_TicketCount_ByStatus(int? year);
        public Task<IEnumerable<TicketCountBy_Status_DTO>> Get_TicketCount_ByStatus_CustomDateRange(DateTime? startDate, DateTime? endDate);
        public Task<List<int>> GetAvailableYearsAsync();
        public Task<List<int>> GetAvailableMonthsAsync();

        #endregion Tickets Charts V2

        #region Tickets Charts - Status Bar
        public Task<int> GetCount_AllTickets();
        public Task<int> GetCount_OpenTickets();
        public Task<int> GetCount_WIPTickets();
        public Task<int> GetCount_ActiveTickets();
        public Task<int> GetCount_InactiveTickets();
        public Task<TimeSpan> GetCount_AverageResponseTime_Inactive();
        public Task<TimeSpan> GetCount_AverageResponseTime_InProgress();
        public Task<TimeSpan> GetCount_AverageResponseTime_Closed();
        #endregion Tickets Charts - Status Bar

    }
}

