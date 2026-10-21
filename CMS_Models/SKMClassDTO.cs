using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class SKMClassDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter class name")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Please select programme")]
        public string Programme { get; set; }

        public Guid InstructorId { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? UpdatedByUserId { get; set; }

        // display only, filled by queries
        public int StudentCount { get; set; }
    }
}
