using CMS_Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    // The batches (intakes) of the TVET programmes, made in the SKM / DKM Intake tab. A batch is the cohort its students
    // are enrolled in (a TVETCompanies row with a programme), named after the programme type and its number
    // ("ADI SKM B6", "ADI DKM B3", "K-Youth B8"), with a head instructor and at most two buddies. A batch in use is
    // retired (IsActive); only one nothing uses yet can be deleted.
    public interface ITVETBatchRepository
    {
        public Task<TVETBatchDTO> Create(TVETBatchDTO objDTO);
        public Task<TVETBatchDTO> Update(TVETBatchDTO objDTO);
        public Task<TVETBatchDTO> Get(int id);
        public Task<int> Delete(int id);                    // only a batch nothing uses yet; throws a reason otherwise
        // Every batch, newest first.
        public Task<IEnumerable<TVETBatchDTO>> GetAll();
        // The batches an instructor heads or is a buddy of, newest first.
        public Task<IEnumerable<TVETBatchDTO>> GetAllAssignedTo(Guid userId);
        // The number the programme's next batch gets (its highest batch number + 1).
        public Task<int> NextBatchNumber(int skmdkmProgrammeId);
        // The programmes of the active batches this user is head instructor of (they may change those courses).
        public Task<List<int>> GetHeadedProgrammeIds(Guid userId);
    }
}
