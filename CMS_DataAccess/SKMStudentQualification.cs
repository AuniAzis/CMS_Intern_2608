using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    // One row of Section 2 (academic qualifications) of an SKM student's registration form.
    [Index(nameof(SKMStudentId))]
    public class SKMStudentQualification
    {
        [Key]
        public int Id { get; set; }
        public int SKMStudentId { get; set; }
        public string SchoolName { get; set; }              // name of school / college
        public string? Exam { get; set; }
        public int? Year { get; set; }
    }
}
