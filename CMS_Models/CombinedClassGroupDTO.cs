using System;
using System.Collections.Generic;

namespace CMS_Models
{
    public class CombinedClassGroupDTO
    {
        public int Id { get; set; }
        public int SemesterId { get; set; }
        public Guid LecturerId { get; set; }
        public string GroupName { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public Guid? CreatedByUserId { get; set; }
        public List<int> ClassIds { get; set; } = new();
    }
}