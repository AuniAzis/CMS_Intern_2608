using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class DKMStudentCustomFieldValueDTO
    {
        public int Id { get; set; }
        public int DKMStudentId { get; set; }
        public int SKMDKMProgrammeCustomFieldId { get; set; }
        public string? Value { get; set; }

        // display only, filled by the repository from the field
        public string? FieldName { get; set; }
        public string? FieldType { get; set; }
    }
}
