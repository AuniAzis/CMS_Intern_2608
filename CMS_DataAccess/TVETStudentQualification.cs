using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    // One academic qualification of a TVET student (registration form section 2). Belongs to the person, so an SKM and a
    // later DKM registration share it.
    [Index(nameof(TVETStudentId))]
    public class TVETStudentQualification
    {
        [Key]
        public int Id { get; set; }
        public int TVETStudentId { get; set; }
        public string SchoolName { get; set; }              // name of school / college
        public string? Exam { get; set; }
        public int? Year { get; set; }
    }
}
