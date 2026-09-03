using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS_DataAccess
{
    public class CombinedClassGroup
    {
        [Key]
        public int Id { get; set; }
        public int SemesterId { get; set; }
        public Guid LecturerId { get; set; }
        [MaxLength(200)]
        public string GroupName { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? CreatedByUserId { get; set; }
        public virtual ICollection<CombinedClassGroupClass> Members { get; set; } = new List<CombinedClassGroupClass>();
    }

    public class CombinedClassGroupClass
    {
        [Key]
        public int Id { get; set; }
        public int GroupId { get; set; }
        [ForeignKey(nameof(GroupId))]
        public CombinedClassGroup Group { get; set; }
        public int ClassId { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
    }
}