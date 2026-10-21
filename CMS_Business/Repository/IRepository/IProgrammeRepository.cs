using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMS_Models;

namespace CMS_Business.Repository.IRepository
{
    public interface IProgrammeRepository
    {
        public Task<ProgrammeDTO> Create(ProgrammeDTO objDTO);
        public Task<ProgrammeDTO> Update(ProgrammeDTO objDTO);
        public Task<int> Delete(int id);
        public Task<ProgrammeDTO> Get(int id);
        public Task<IEnumerable<ProgrammeDTO>> GetAll();
        public Task<IEnumerable<ProgrammeDTO>> GetAllActive();
        public Task<IEnumerable<ProgrammeDTO>> GetAllDipActive();
        public Task<IEnumerable<ProgrammeDTO>> GetAllActiveHop(Guid? userId);
        public Task<IEnumerable<ProgrammeLookup>> GetLookup_IsActive();
        public Task<IEnumerable<ProgrammeLookup>> GetLookupTVETActive();
        public Task<IEnumerable<ProgrammeLookup>> GetLookup_All();
        public Task<IEnumerable<ProgrammeLookup>> GetLookupCode();
        public Task<IEnumerable<ProgrammeLookup>> GetLookupWithSchoolID(int? schoolId);
        public Task<ProgrammeDTO> GetIdByName(string name);
    }
}
