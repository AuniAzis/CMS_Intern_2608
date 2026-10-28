using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Models
{
    // Filled by DKMLeaveApplicationRepository.GetLeaveBalance. Every absence uses up leave, whether or not
    // leave was applied for, and so does lateness: DaysRemaining = LeaveQuota - AbsenceDays.
    public class DKMLeaveBalanceDTO
    {
        public int DKMStudentId { get; set; }
        public double LeaveQuota { get; set; }
        public double DaysTaken { get; set; }                // approved leave
        public double AbsentWithoutLeaveDays { get; set; }   // marked Absent with no approved leave, 0.5 day per session
        public int LateSessions { get; set; }                // marked Late with no approved leave
        public double LateDays { get; set; }                 // 0.5 day for every 3 LateSessions (DKMConstants.LateDays)
        public double AbsenceDays { get; set; }              // DaysTaken + AbsentWithoutLeaveDays + LateDays
        public double DaysRemaining { get; set; }
    }
}
