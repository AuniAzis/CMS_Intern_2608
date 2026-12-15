using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    // One SKM student's value for one custom field of their programme (ProgrammeCustomField). Stored as text
    // whatever the field's type: a date as yyyy-MM-dd, a number in the invariant culture (like EnrollmentCustomFieldValue).
    [Index(nameof(SKMStudentId), nameof(ProgrammeCustomFieldId), IsUnique = true)]
    [Index(nameof(ProgrammeCustomFieldId))]
    public class SKMStudentCustomFieldValue
    {
        [Key]
        public int Id { get; set; }
        public int SKMStudentId { get; set; }
        public int ProgrammeCustomFieldId { get; set; }
        public string? Value { get; set; }
        public DateTime? UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? UpdatedByUserId { get; set; }
    }
}
