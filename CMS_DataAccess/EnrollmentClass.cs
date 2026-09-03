using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMS_DataAccess
{
    public class EnrollmentClass
    {
        public int Id { get; set; }
        public int EnrollmentId { get; set; }
        [ForeignKey("EnrollmentId")]
        public Enrollment Enrollment { get; set; }
        public int StudentId { get; set; }
        public int ClassId { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid CreatedBy { get; set; }
        public bool IsTransfered { get; set; }
        public int? OldClassId { get; set; }
        public bool IsRetakeClass { get; set; }
        public string? SubGroup { get; set; }
    }
}
