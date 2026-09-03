using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMS_Models;

namespace CMS_Business.Repository.IRepository
{
    public interface IVisitingFacultyAssignmentRepository
    {
        Task<VisitingFacultyAssignmentDTO> Create(VisitingFacultyAssignmentDTO objDTO);
        Task<int> Delete(int id);
        Task<IEnumerable<VisitingFacultyAssignmentDTO>> GetAll();
        Task<List<int>> GetProgrammeIdsForVisitingFaculty(Guid visitingFacultyUserId);
    }
}
