using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    // Section 6 (details of siblings) row of the registration form.
    public class SKMStudentSiblingDTO
    {
        public int Id { get; set; }
        public int SKMStudentId { get; set; }

        [Required(ErrorMessage = "Please enter the sibling's name")]
        public string Name { get; set; } = string.Empty;

        public string? Relationship { get; set; }

        [Range(0, 120, ErrorMessage = "Please enter a valid age")]
        public int? Age { get; set; }

        public string? SchoolOrOccupation { get; set; }
        public string? SchoolOrCompanyName { get; set; }

        [Range(0, 1000000, ErrorMessage = "Please enter a valid amount")]
        public decimal? MonthlyIncome { get; set; }
    }
}
