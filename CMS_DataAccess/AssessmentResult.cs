using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    public class AssessmentResult
    {
        [Key]
        public int Id { get; set; }
        public int ClassId { get; set; }
        public int AssessementId { get; set; }
        public int StudentId { get; set; }
        public double Mark1st { get; set; }
        public double Result1st { get; set; }
        public double Mark2nd { get; set; }
        public double Result2nd { get; set; }
        public double Mark3rd { get; set; }
        public double Result3rd { get; set; }
        public double MarkResit { get; set; }
        public double ResultResit { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }

    }
}
