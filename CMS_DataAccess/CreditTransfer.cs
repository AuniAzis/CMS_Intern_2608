using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    public class CreditTransfer
    {
        [Key]
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string OldCourse { get; set; }
        public int OldCreditHour { get; set; }
        public string Result { get; set; }
        public int CourseId { get; set; }
        [ForeignKey("CourseId")]
        public Course? Course { get; set; }
        public bool IsNotifyHOP { get; set; }
        public bool IsVerifyHOP { get; set; }
        public DateTime? DateVerifyHOP { get; set; }
        public int SemOffered { get; set; }
    }
}
