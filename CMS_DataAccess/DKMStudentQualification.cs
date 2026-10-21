using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    // One row of Section 2 (academic qualifications) of a DKM student's registration form.
    [Index(nameof(DKMStudentId))]
    public class DKMStudentQualification
    {
        [Key]
        public int Id { get; set; }
        public int DKMStudentId { get; set; }
        public string SchoolName { get; set; }              // name of school / college
        public string? Exam { get; set; }
        public int? Year { get; set; }
    }
}
