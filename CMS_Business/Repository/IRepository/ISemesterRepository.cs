using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMS_Models;

namespace CMS_Business.Repository.IRepository
{
    public interface ISemesterRepository
    {
        public Task<SemesterDTO> Create(SemesterDTO objDTO);
        public Task<SemesterDTO> Update(SemesterDTO objDTO);
        public Task<int> Delete(int id);
        public Task<SemesterDTO> Get(int id);
        public Task<SemesterDTO> GetCurrentSem();
        public Task<IEnumerable<SemesterDTO>> GetAll();
        public Task<IEnumerable<SemesterLookup>> GetLookup();
        public Task<IEnumerable<SemesterLookup>> GetLookupActive();
        public Task<IEnumerable<SemesterLookup>> GetLookupCurrent();
        public Task<IEnumerable<SemesterLookup>> GetLookupCurrentWithEarlyAccess(int earlyDays);
        public Task<IEnumerable<SemesterLookup>> GetLookupCurrentOnward();
        public Task<IEnumerable<SemesterLookup>> GetLookupEnrolledLatest(int studentId, int enrollmentId);
        public Task<IEnumerable<SemesterLookup>> GetLookupEnrolled(int studentId);
        public Task<IEnumerable<SemesterDTO>> GetSemesterWithSeq(int studentId);
        public Task<IEnumerable<SemesterDTO>> GetSemesterWithSeqLatest(int studentId, int enrollmentId);
    }
}
