using System;
using System.ComponentModel.DataAnnotations;

namespace CMS_DataAccess
{
    public class EducationLevel
    {
        [Key]
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }

        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
        public Guid? CreatedByUserId { get; set; }  // Created by which counsellor
        public DateTime? CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}
