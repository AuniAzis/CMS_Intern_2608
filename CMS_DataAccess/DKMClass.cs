using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    // One DKM class (cohort) taught by one DKM instructor.
    [Index(nameof(InstructorId))]
    public class DKMClass
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Programme { get; set; }               // DKMConstants.Programme_*
        public Guid InstructorId { get; set; }              // AspNetUsers.Id of a DKMInstructor
        public bool IsActive { get; set; } = true;          // classes are retired, never deleted
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? UpdatedByUserId { get; set; }
    }
}
