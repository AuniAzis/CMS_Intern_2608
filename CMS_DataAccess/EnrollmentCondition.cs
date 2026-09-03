using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS_DataAccess
{
    public class EnrollmentCondition
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int EnrollmentId { get; set; }
        [ForeignKey("EnrollmentId")]
        public Enrollment Enrollment { get; set; }

        [Required]
        public int ProgrammeConditionId { get; set; }
        [ForeignKey("ProgrammeConditionId")]
        public ProgrammeCondition ProgrammeCondition { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? CreatedByUserId { get; set; }
    }
}
