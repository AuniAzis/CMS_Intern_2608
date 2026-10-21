using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    // No Update or Delete: a letter that was sent is a record of what the student received.
    public interface ISKMWarningLetterRepository
    {
        // Records a letter that has just been sent. Re-checks the rules (threshold, order, once only).
        public Task<SKMWarningLetterDTO> Create(SKMWarningLetterDTO objDTO);
        public Task<IEnumerable<SKMWarningLetterDTO>> GetAllByStudent(int skmStudentId);
        // Active students' absence and letter position; instructorId limits it to that instructor's classes.
        public Task<IEnumerable<SKMAbsenceSummaryDTO>> GetAbsenceSummaries(Guid? instructorId);
        public Task<SKMAbsenceSummaryDTO> GetAbsenceSummary(int skmStudentId);
    }
}
