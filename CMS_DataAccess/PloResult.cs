using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    public class PloResult
    {
        public int Id { get; set; }
        public int ClassId { get; set; }
        public int PloCourseId { get; set; }
        public int StudentId { get; set; }
        public double Score { get; set; }
        public double Result { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Guid? CreatedByUserId { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public Guid? UpdatedByUserId { get; set; }

    }
}
