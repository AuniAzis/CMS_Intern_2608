using System;
using System.ComponentModel.DataAnnotations;

namespace CMS_DataAccess
{
    public class VisitingFacultyAssignment
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public Guid VisitingFacultyUserId { get; set; }

        [Required]
        public int ProgrammeId { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? CreatedByUserId { get; set; }
    }
}
