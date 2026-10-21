using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    // An extra field an SKM or DKM programme captures for each of its students, filled in on the student's form. Works
    // like a CMS programme's custom enrollment fields (ProgrammeCustomField). The values are in the programme's module:
    // SKMStudentCustomFieldValues or DKMStudentCustomFieldValues.
    [Index(nameof(SKMDKMProgrammeId))]
    public class SKMDKMProgrammeCustomField
    {
        [Key]
        public int Id { get; set; }
        public int SKMDKMProgrammeId { get; set; }
        public string FieldName { get; set; }
        public string FieldType { get; set; } = SKMDKMConstants.CustomFieldType_Text;   // SKMDKMConstants.CustomFieldType_*
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; } = true;          // a field with values is retired, never deleted
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }
    }
}
