using CMS_DataAccess;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class SKMDKMProgrammeCustomFieldDTO
    {
        public int Id { get; set; }

        public int SKMDKMProgrammeId { get; set; }

        [Required(ErrorMessage = "Please enter the field name.")]
        public string FieldName { get; set; }

        [Required(ErrorMessage = "Please select the field type.")]
        public string FieldType { get; set; } = SKMDKMConstants.CustomFieldType_Text;

        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }
    }
}
