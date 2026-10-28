using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;

namespace CMS_DataAccess
{
    // A buddy of a batch's head instructor (TVETCompany.HeadInstructorId). A batch has at most
    // SKMDKMConstants.BatchBuddiesMax of them, set on the Intake page.
    [Index(nameof(TVETCompanyId), nameof(UserId), IsUnique = true)]
    public class TVETCompanyBuddy
    {
        [Key]
        public int Id { get; set; }
        public int TVETCompanyId { get; set; }
        public Guid UserId { get; set; }                    // AspNetUsers.Id
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? CreatedByUserId { get; set; }
    }
}
