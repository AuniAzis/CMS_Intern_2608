using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_DataAccess
{
    [Index(nameof(IsActive))]
    public class Semester
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string MonthYear { get; set; }
        public string LongShort { get; set; } // L or S
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime OrientationDate { get; set; }
        public DateTime ExamStartDate { get; set; }
        public DateTime ExamEndDate { get; set; }
        public DateTime ResultDate { get; set; }
        public DateTime SemBreakStartDate { get; set; }
        public DateTime SemBreakEndDate { get; set; }
        public DateTime SelfRegistrationStartDate { get; set; }
        public DateTime SelfRegistrationEndDate { get; set; }
        public DateTime StudyWeekStartDate { get; set; }
        public DateTime StudyWeekEndDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public Guid? CreatedByUserId { get; set; }  // Created by which counsellor
        public DateTime UpdatedDate { get; set; }
        public DateTime ResultAppealDate { get; set; }
        public DateTime CloseDateDMTE { get; set; }
        public DateTime CloseDateDEEE { get; set; }
        public DateTime CloseDateDBS { get; set; }
        public DateTime CloseDateDCS { get; set; }
        public DateTime CompleteDate { get; set; }
        public DateTime CompleteDate2Y { get; set; }
        public DateTime ResitResultDate { get; set; }

        public bool AutoSendResult { get; set; }
        public bool IsActive { get; set; } = true;
        public int IntakeId { get; set; }
    }
}
