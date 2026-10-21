using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    // One SKM class (cohort) taught by one SKM instructor.
    [Index(nameof(InstructorId))]
    public class SKMClass
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Programme { get; set; }               // SKMConstants.Programme_*
        public Guid InstructorId { get; set; }              // AspNetUsers.Id of an SKMInstructor
        public bool IsActive { get; set; } = true;          // classes are retired, never deleted
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? UpdatedByUserId { get; set; }
    }
}
