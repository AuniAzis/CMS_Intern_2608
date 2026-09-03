using CMS_Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IELEClubMemberRepository
    {
        Task<ELEClubMemberDTO> Get(int id);
        Task<ELEClubMemberDTO> GetByClubAndStudent(int clubId, int studentId);
        Task<IEnumerable<ELEClubMemberDTO>> GetMembersByClubId(int clubId);
        Task<IEnumerable<ELEClubMemberDTO>> GetPendingRequestsByClubId(int clubId);
        Task<IEnumerable<ELEClubMemberDTO>> GetClubsByStudentId(int studentId);
        Task<ELEClubMemberDTO> RequestJoin(int clubId, int studentId, Guid actingUserId);
        Task<ELEClubMemberDTO> ApproveJoin(int id, int decidedByStudentId);
        Task<ELEClubMemberDTO> RejectJoin(int id, int decidedByStudentId);
        Task<ELEClubMemberDTO> Leave(int clubId, int studentId);
        Task<ELEClubMemberDTO> PromoteToOfficer(int id);
        Task<ELEClubMemberDTO> DemoteToMember(int id);
        Task<bool> IsLeaderOrOfficer(int clubId, int studentId);
    }
}
