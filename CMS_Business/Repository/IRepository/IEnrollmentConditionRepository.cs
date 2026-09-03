using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS_Models;

namespace CMS_Business.Repository.IRepository
{
    public interface IEnrollmentConditionRepository
    {
        Task<IEnumerable<EnrollmentConditionDTO>> GetAllByEnrollmentId(int enrollmentId);
        Task SaveSelectedConditions(int enrollmentId, int[] programmeConditionIds, Guid? userId);
    }
}
