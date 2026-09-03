using CMS_Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IELEClubEventAttendanceRepository
    {
        // Marks attendance and, when the event's PointAwardMode is "AutoOnAttendance" and
        // points haven't already been awarded for this record, awards points in the same call.
        Task<ELEClubEventAttendanceDTO> MarkAttendance(int clubEventId, int studentId, string status, Guid markedByUserId);
        Task<IEnumerable<ELEClubEventAttendanceDTO>> GetByEventId(int clubEventId);
    }
}
