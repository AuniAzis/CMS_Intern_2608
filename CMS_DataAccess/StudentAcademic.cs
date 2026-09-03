using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace CMS_DataAccess
{
    public class StudentAcademic
    {
        [Key]
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int ExamTypeId { get; set; }
        public int SecondarySubjectId { get; set; }
        public string Grade { get; set; } 
        public int? ExamYear { get; set; }
        public int? CrmSchoolId { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public DateTime? UpdatedDate { get; set; }
        public Guid CreatedByUserId { get; set; }
        public Guid? UpdatedByUserId { get; set; }
    }
}