using CMS_DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class StaffDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string? Designation { get; set; }
        public Guid UserId { get; set; }
        public int? ManagerId { get; set; }
        public bool IsReportingManager { get; set; } = false;
        public bool HaveReportingManager { get; set; } = true;
        public bool IsResigned { get; set; } = false;
        public int? SchoolId { get; set; }
        public Guid? CreatedByUserId { get; set; }
        public DateTime? CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? UpdatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}
