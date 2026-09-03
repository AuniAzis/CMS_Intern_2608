using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class GradeEntryDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage ="Please select Grade Scheme")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select grade scheme")]
        public int GradeSchemeId { get; set; }
        public int Sequance { get; set; }
        public string Lettter { get; set; }

        [Range(0, 100, ErrorMessage = "Value must be between 0 and 100.")]
        public double LowerBoundry { get; set; }

        [Range(0, 4, ErrorMessage = "Value must be between 0 and 4.")]
        public double GradePoint { get; set; }

        [Required(ErrorMessage = "Please enter achievement")]
        public string? Achievement { get; set; }
        public string? Remark { get; set; } 
        public Guid CreatedByUserId { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid UpdatedByUserId { get; set; }
        public DateTime UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
    }
}
