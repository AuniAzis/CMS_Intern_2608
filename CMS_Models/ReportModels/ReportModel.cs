using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class ReportModel
    {
        public int CrmLeadId { get; set; }
        public string FirstName { get; set; }
        public string IssueTitle { get; set; }
        public DateTime? UpdatedDate { get; set; }


    }

    public class CountByDateModel
    {
        //public DateTime CreatedDate { get; set; } 
        public string YYYY { get; set; }
        public string MMM { get; set; }
        public string MM { get; set; }
        public int Count { get; set; }
    }

    public class CountByCategory : CountByDateModel
    {
        public string Name { get; set; }
    }

    public class CountByCategoryID : CountByCategory //For Leads By Event Category
    {
        public int Id { get; set; } //Id of Event Category
    }

    public class CountByStatus : CountByDateModel
    {
        public string Status { get; set; }
    }
    
    public class CountByHotList
    {
        public string YYYY { get; set; }
        public string EventCategoryName { get; set; }
        public int Count { get; set; }
        public int CountAge19 { get; set; }
        public int CountAge18 { get; set; }
    }

    public class CountDataCategory
    {
        public string YYYY { get; set; }
        public string MMM { get; set; }
        public string MM { get; set; }
        public double CountTeacher { get; set; }
        public double CountStudent { get; set; }
        public double CountAdult { get; set; }

    }

    public class CountDataEventLeadCategory
    {
        public string YYYY { get; set; }
        public string MMM { get; set; }
        public string MM { get; set; }
        public int EventCategoryId { get; set; } //Id of Event Category
        public string EventCategoryName { get; set; }
        public double CountTeacher { get; set; }
        public double CountStudent { get; set; }
        public double CountAdult { get; set; }

    }

    public class CountDataEnrollmentStatusSemester
    {
        public string Status { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public double Count { get; set; }
        public int Id { get; set; }

    }
}
