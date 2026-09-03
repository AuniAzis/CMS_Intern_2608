using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class PloResultDTO
    {
        public int Id { get; set; }
        public int ClassId { get; set; }
        public int PloCourseId { get; set; }
        public int StudentId { get; set; }
        public double Score { get; set; } = 0;
        public double Result { get; set; } = 0;
        public DateTime? CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? UpdatedByUserId { get; set; }
        public double TotalScore { get; set; }
        public string PloTypeName { get; set; }
        public string PloCode { get; set; }
        public string GradeObtain { get; set; }
        public double Percentage { get; set; }
        public double GradePointObtain { get; set; }
        //public double TotalMarks { get; set; }
    }
}
