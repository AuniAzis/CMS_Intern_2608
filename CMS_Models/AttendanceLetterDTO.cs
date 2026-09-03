using System;
using System.ComponentModel.DataAnnotations;

namespace CMS_Models
{
    public class AttendanceLetterDTO
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int ClassId { get; set; }
        public string LetterType { get; set; } = string.Empty;
        public decimal PercentageAbsentAtSend { get; set; }
        public DateTime SentDate { get; set; }
        public Guid SentByUserId { get; set; }
        public string? StudentEmailSnapshot { get; set; }
        public string? ParentEmailSnapshot { get; set; }
    }
}
