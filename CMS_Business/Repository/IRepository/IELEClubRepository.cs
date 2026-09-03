using CMS_Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IELEClubRepository
    {
        Task<ELEClubDTO> Create(ELEClubDTO objDTO);
        Task<ELEClubDTO> Update(ELEClubDTO objDTO);
        Task<int> Delete(int id);
        Task<ELEClubDTO> Get(int id);
        Task<IEnumerable<ELEClubDTO>> GetAll();
        Task<IEnumerable<ELEClubDTO>> GetAllByStatus(string status);
        Task<IEnumerable<ELEClubDTO>> GetAllApprovedActive();
        Task<IEnumerable<ELEClubDTO>> GetAllByProposedStudentId(int studentId);
        Task<IEnumerable<ELEClubLookup>> GetLookupApprovedActive();
        Task<ELEClubDTO> Approve(int clubId, Guid approverUserId);
        Task<ELEClubDTO> Reject(int clubId, Guid approverUserId, string remarks);
    }
}
