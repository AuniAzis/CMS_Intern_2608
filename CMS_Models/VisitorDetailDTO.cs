using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class VisitorDetailDTO
    {
        public int Id { get; set; }
        public int VisitorEventId { get; set; }
        public string Name { get; set; }
        public string Identity { get; set; }
        public string Company { get; set; }
        public string Email { get; set; }
        public string? CarPlate { get; set; }
        public string? Remark { get; set; }
        public DateTime CreatedTime { get; set; }
        public DateTime UpdatedTime { get; set; }
        public Guid CreatedByUserId { get; set; }
        public Guid UpdatedByUserId { get; set; }
    }

    public class VisitorDay
    {
        public int VisitorDayId { get; set; }
        public string VisitorDayText { get; set; }
    }

    public class VisitorType
    {
        public int VisitorTypeId { get; set; }
        public string VisitorTypeText { get; set; }
    }

    public class VisitorClass
    {
        public int VisitorClassId { get; set; }
        public string VisitorClassText { get; set; }
    }

    public class VisitorTime
    {
        public int VisitorTimeId { get; set; }
        public string VisitorTimeText { get; set; }
    }
}
