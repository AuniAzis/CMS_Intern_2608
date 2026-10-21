using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    // Section 2 (academic qualifications) row of the registration form.
    public class SKMStudentQualificationDTO
    {
        public int Id { get; set; }
        public int SKMStudentId { get; set; }

        [Required(ErrorMessage = "Please enter the name of the school / college")]
        public string SchoolName { get; set; } = string.Empty;

        public string? Exam { get; set; }

        [Range(1950, 2100, ErrorMessage = "Please enter a valid year")]
        public int? Year { get; set; }
    }
}
