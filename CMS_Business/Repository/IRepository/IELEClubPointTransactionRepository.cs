using CMS_Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IELEClubPointTransactionRepository
    {
        // Returns null (no exception) when the student's active-enrollment programme isn't
        // on the eligible-programmes whitelist - callers should surface this to the organizer
        // rather than treat it as a hard failure.
        Task<ELEClubPointTransactionDTO> AwardPoints(int studentId, int clubId, int clubEventId, decimal points, string awardMode, Guid awardedByUserId, string remarks);

        // Same eligibility rule as AwardPoints, but for Category B (Leadership) awards, which
        // aren't tied to attendance. clubId/clubEventId may be null (e.g. a Student
        // Representative Council post isn't tied to any ELEClub or event). The caller has
        // already resolved the final point amount (applying a group's multiplier against an
        // event's PointsValue when relevant) - rubricCellId is kept only for audit traceability.
        Task<ELEClubPointTransactionDTO> AwardLeadershipPoints(int studentId, int? clubId, int? clubEventId, int rubricCellId, decimal points, Guid awardedByUserId, string remarks);
        Task<bool> IsStudentEligible(int studentId);
        Task<IEnumerable<ELEClubPointTransactionDTO>> GetByStudentId(int studentId);
        Task<decimal> GetTotalPointsByStudentId(int studentId);
        Task<IEnumerable<ELEClubPointTransactionDTO>> GetByClubEventId(int clubEventId);
    }
}
