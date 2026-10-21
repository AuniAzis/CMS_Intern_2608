using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    // One row of Section 6 (details of siblings) of an SKM student's registration form.
    [Index(nameof(SKMStudentId))]
    public class SKMStudentSibling
    {
        [Key]
        public int Id { get; set; }
        public int SKMStudentId { get; set; }
        public string Name { get; set; }
        public string? Relationship { get; set; }
        public int? Age { get; set; }
        public string? SchoolOrOccupation { get; set; }
        public string? SchoolOrCompanyName { get; set; }
        [Precision(18, 2)]
        public decimal? MonthlyIncome { get; set; }         // if working
    }
}
