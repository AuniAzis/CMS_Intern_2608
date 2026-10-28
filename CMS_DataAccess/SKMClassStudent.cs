using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;

namespace CMS_DataAccess
{
    // A student in an SKM class, one row per class per student. SKMStudentId holds the TVETEnrollments.Id of the student's
    // SKM enrollment, like SKMAttendances.SKMStudentId. Set on the class page's Student List. A student who leaves a class
    // loses this row only: their attendance and leave for it stay.
    [Index(nameof(SKMClassId), nameof(SKMStudentId), IsUnique = true)]
    [Index(nameof(SKMStudentId))]
    public class SKMClassStudent
    {
        [Key]
        public int Id { get; set; }
        public int SKMClassId { get; set; }
        public int SKMStudentId { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
    }
}
