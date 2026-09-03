using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    public class FinalResult
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int ClassId { get; set; }
        public double FinalCW { get; set; }
        public double FinalFE { get; set; }
        public double FinalMarks { get; set; }
        public string Grade { get; set; }
        public double GradePoint { get; set; }
        public bool IsResit { get; set; }
        public bool IsRetake { get; set; }
        public DateTime CreatedDate { get; set; }
        public Guid CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }
    }
}
