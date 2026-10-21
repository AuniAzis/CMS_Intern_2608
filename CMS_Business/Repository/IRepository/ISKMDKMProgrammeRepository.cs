using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    // The SKM / DKM programme list and each programme's custom fields (like a CMS programme's custom enrollment fields).
    // A programme is never deleted (untick IsActive). Its module never changes, and its name only while no student or
    // class uses it, because they store the name. A field that students have values for can't be deleted or change type.
    public interface ISKMDKMProgrammeRepository
    {
        public Task<SKMDKMProgrammeDTO> Create(SKMDKMProgrammeDTO objDTO);
        public Task<SKMDKMProgrammeDTO> Update(SKMDKMProgrammeDTO objDTO);
        public Task<SKMDKMProgrammeDTO> Get(int id);
        public Task<IEnumerable<SKMDKMProgrammeDTO>> GetAll();
        // Names of one module's active programmes (SKMDKMConstants.Module_*), for its programme dropdowns.
        public Task<List<string>> GetActiveNames(string module);

        public Task<SKMDKMProgrammeCustomFieldDTO> CreateField(SKMDKMProgrammeCustomFieldDTO objDTO);
        public Task<SKMDKMProgrammeCustomFieldDTO> UpdateField(SKMDKMProgrammeCustomFieldDTO objDTO);
        // -1 when students already have values for the field, 0 when it isn't found.
        public Task<int> DeleteField(int id);
        public Task<IEnumerable<SKMDKMProgrammeCustomFieldDTO>> GetFields(int skmdkmProgrammeId, bool activeOnly = false);
        // The fields of the programme with this name (a student's Programme); none when no programme has the name.
        public Task<IEnumerable<SKMDKMProgrammeCustomFieldDTO>> GetFieldsByProgrammeName(string? programmeName, bool activeOnly = false);
    }
}
