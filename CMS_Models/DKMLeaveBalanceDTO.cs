using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    // Filled by DKMLeaveApplicationRepository.GetLeaveBalance. Every absence uses up leave, whether or not
    // leave was applied for: DaysRemaining = LeaveQuota - AbsenceDays.
    public class DKMLeaveBalanceDTO
    {
        public int DKMStudentId { get; set; }
        public double LeaveQuota { get; set; }
        public double DaysTaken { get; set; }                // approved leave
        public double AbsentWithoutLeaveDays { get; set; }   // marked Absent with no approved leave, 0.5 day per session
        public double AbsenceDays { get; set; }              // DaysTaken + AbsentWithoutLeaveDays
        public double DaysRemaining { get; set; }
    }
}
