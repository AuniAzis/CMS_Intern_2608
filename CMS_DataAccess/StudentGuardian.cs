using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    public class StudentGuardian
    {
        [Key]
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string Name { get; set; }
        public string? Title { get; set; } // Mr/Mrs/Ms
        public string? ICPassport { get; set; } // IC/Passport
        public string? Occupation { get; set; }
        public string Relationship { get; set; }
        public string MobilePhone { get; set; }
        public string Email { get; set; }
        public string? Address { get; set; }
        public string? HouseholdIncome { get; set; } // Below MYR 3,000, MYR 3,001 - MYR 5,000, etc.
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }
    }
}
