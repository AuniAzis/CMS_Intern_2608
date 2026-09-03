using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace CMS_Models
{
    public class TicketCountBy_Category_DTO
    {
        public string? CategoryName { get; set; }
        public int? TicketCount { get; set; }
    }

    public class TicketCountBy_Category_Month_DTO
    {
        public string? CategoryName { get; set; }
        public int MonthNumber { get; set; } // Numeric representation of the month
        public int Year { get; set; }
        public int TicketCount { get; set; }
    }

    public class TicketCountBy_Category_Year_DTO
    {
        public string? CategoryName { get; set; }
        public int Year { get; set; }
        public int TicketCount { get; set; }
    }

    public class TicketCountBy_Category_DTO2
    {
        public int? YYYY { get; set; }
        public string MMM { get; set; }
        public string MM { get; set; }
        public int Count { get; set; }
        public string Name { get; set; }
        public string TheMonthInDate { get; set; }
    }


    public class TicketCount_ResponseTime_DTO
    {
        public string? TimeInterval { get; set; }
        public int? TicketCount { get; set; }
        public int? TimeIntervalOrder { get; set; } // x-axis label
    }

    public class TicketCountBy_Status_DTO
    {
        public string? Status { get; set; }
        public int? TicketCount { get; set; }
    }
}


