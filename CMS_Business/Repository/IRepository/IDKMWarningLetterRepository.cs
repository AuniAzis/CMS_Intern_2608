using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    // No Update or Delete: a letter that was sent is a record of what the student received.
    public interface IDKMWarningLetterRepository
    {
        // Records a letter that has just been sent. Re-checks the rules (threshold, order, once only).
        public Task<DKMWarningLetterDTO> Create(DKMWarningLetterDTO objDTO);
        public Task<IEnumerable<DKMWarningLetterDTO>> GetAllByStudent(int dkmStudentId);
        // Active students' absence and letter position; instructorId limits it to that instructor's classes.
        public Task<IEnumerable<DKMAbsenceSummaryDTO>> GetAbsenceSummaries(Guid? instructorId);
        public Task<DKMAbsenceSummaryDTO> GetAbsenceSummary(int dkmStudentId);
    }
}
