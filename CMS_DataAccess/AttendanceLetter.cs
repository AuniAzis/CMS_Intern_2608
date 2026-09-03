using System;
using System.ComponentModel.DataAnnotations;

namespace CMS_DataAccess
{
    public class AttendanceLetter
    {
        [Key]
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int ClassId { get; set; }
        [Required]
        [StringLength(30)]
        public string LetterType { get; set; } = string.Empty; // Warning1, Warning2, Barring
        public decimal PercentageAbsentAtSend { get; set; }
        public DateTime SentDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid SentByUserId { get; set; }
        [StringLength(200)]
        public string? StudentEmailSnapshot { get; set; }
        [StringLength(200)]
        public string? ParentEmailSnapshot { get; set; }
    }
}
