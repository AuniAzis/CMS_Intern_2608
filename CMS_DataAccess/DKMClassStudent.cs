using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;

namespace CMS_DataAccess
{
    // A student in a DKM class, one row per class per student. DKMStudentId holds the TVETEnrollments.Id of the student's
    // DKM enrollment, like DKMAttendances.DKMStudentId. Set on the class page's Student List. A student who leaves a class
    // loses this row only: their attendance and leave for it stay.
    [Index(nameof(DKMClassId), nameof(DKMStudentId), IsUnique = true)]
    [Index(nameof(DKMStudentId))]
    public class DKMClassStudent
    {
        [Key]
        public int Id { get; set; }
        public int DKMClassId { get; set; }
        public int DKMStudentId { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
    }
}
