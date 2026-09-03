using CMS_Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IELEClubEventRegistrationRepository
    {
        Task<ELEClubEventRegistrationDTO> Register(int clubEventId, int studentId, Guid actingUserId);
        Task<ELEClubEventRegistrationDTO> Cancel(int id);
        Task<ELEClubEventRegistrationDTO> GetByEventAndStudent(int clubEventId, int studentId);
        Task<IEnumerable<ELEClubEventRegistrationDTO>> GetByEventId(int clubEventId);
        Task<IEnumerable<ELEClubEventRegistrationDTO>> GetByStudentId(int studentId);
    }
}
