using CMS_Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IStudentStudyPlanRepository
    {
        Task<StudentStudyPlanDTO> Create(StudentStudyPlanDTO objDTO);
        Task<StudentStudyPlanDTO> Update(StudentStudyPlanDTO objDTO);
        Task<int> Delete(int id);
        Task<StudentStudyPlanDTO> Get(int id);
        Task<IEnumerable<StudentStudyPlanDTO>> GetByStudentId(int studentId);
        Task<IEnumerable<StudentStudyPlanDTO>> GetByStudentIdAndSemesterSeq(int studentId, int semesterSequence);
        Task<int> GenerateFromProgrammePlan(int studentId, int programmeId, int intakeId, Guid? createdByUserId);
        Task<int> DeleteByStudentId(int studentId);
    }
}
