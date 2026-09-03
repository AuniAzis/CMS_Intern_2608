using CMS_Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IProgrammePlanRepository
    {
        Task<ProgrammePlanDTO> Create(ProgrammePlanDTO objDTO);
        Task<ProgrammePlanDTO> Update(ProgrammePlanDTO objDTO);
        Task<int> Delete(int id);
        Task<int> DeleteByProgrammeAndIntake(int programmeId, int intakeId);
        Task<ProgrammePlanChangeResult> ChangeProgramme(int oldProgrammeId, int intakeId, int newProgrammeId, Guid updatedByUserId);
        Task<ProgrammePlanDTO> Get(int id);
        Task<IEnumerable<ProgrammePlanDTO>> GetAll();
        Task<IEnumerable<ProgrammePlanDTO>> GetByProgrammeAndIntake(int programmeId, int intakeId);
        Task<IEnumerable<ProgrammePlanDTO>> GetByProgrammeIntakeAndSemSeq(int programmeId, int intakeId, int semSeq);
        Task<IEnumerable<ProgrammePlanSummary>> GetDistinctPlanSummaries();
        Task<int> DuplicateToIntake(int sourceProgrammeId, int sourceIntakeId, int targetIntakeId, Guid createdByUserId);
    }
}
