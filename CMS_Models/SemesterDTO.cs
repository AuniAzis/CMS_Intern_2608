using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    public class SemesterDTO
    {
        public int Id { get; set; }
        [Required(ErrorMessage ="Please enter name..")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Please enter semester year and month")]
        public string MonthYear { get; set; }
        [Required(ErrorMessage = "Please enter semester length")]
        public string LongShort { get; set; } // L or S
        public DateTime StartDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public DateTime EndDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public DateTime OrientationDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public DateTime ExamStartDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public DateTime ExamEndDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public DateTime ResultDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public DateTime SemBreakStartDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public DateTime SemBreakEndDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public Guid? CreatedByUserId { get; set; }  // Created by which counsellor
        public DateTime UpdatedDate { get; set; } = DateTime.UtcNow.AddHours(8);

        public bool IsActive { get; set; } = true;
        public int IntakeId { get; set; }
        public DateTime SelfRegistrationStartDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public DateTime SelfRegistrationEndDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public DateTime StudyWeekStartDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public DateTime StudyWeekEndDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public DateTime ResultAppealDate { get; set; } = DateTime.UtcNow.AddHours(8);
        public bool AutoSendResult { get; set; } = false;
        public DateTime CloseDateDMTE { get; set; }
        public DateTime CloseDateDEEE { get; set; }
        public DateTime CloseDateDBS { get; set; }
        public DateTime CloseDateDCS { get; set; }
        public DateTime CompleteDate { get; set; }
        public DateTime CompleteDate2Y { get; set; }
        public DateTime ResitResultDate { get; set; }

        public int SequenceNumber { get; set; }
    }
    //public class IntakeInfo
    //{
    //    public int IntakeId { get; set; } // Use this if you need to reference the ID
    //    public string Name { get; set; }
    //    public string Code { get; set; }
    //    // Add other class-related properties here if needed
    //}

}
