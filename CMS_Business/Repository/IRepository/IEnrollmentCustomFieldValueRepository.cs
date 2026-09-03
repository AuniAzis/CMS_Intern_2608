using CMS_Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IEnrollmentCustomFieldValueRepository
    {
        Task<IEnumerable<EnrollmentCustomFieldValueDTO>> GetByEnrollmentId(int enrollmentId);
        Task<IEnumerable<EnrollmentCustomFieldValueDTO>> GetByEnrollmentIds(IEnumerable<int> enrollmentIds);
        Task SaveValues(int enrollmentId, Dictionary<int, string?> fieldIdToValue, Guid? userId);
    }
}
