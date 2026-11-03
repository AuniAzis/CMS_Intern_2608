using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    // A class with attendance, leave or letters is retired with IsActive = false so its history stays intact; only a class
    // with none yet can be deleted.
    public interface ISKMClassRepository
    {
        public Task<SKMClassDTO> Create(SKMClassDTO objDTO);
        public Task<SKMClassDTO> Update(SKMClassDTO objDTO);
        public Task<SKMClassDTO> Get(int id);
        public Task<int> Delete(int id);                    // only a class with no history yet; throws a reason otherwise
        public Task<IEnumerable<SKMClassDTO>> GetAll();
        // The classes assigned to an instructor: the ones they teach (instructor or second instructor) and the classes of
        // the batches they head or are a buddy of.
        public Task<IEnumerable<SKMClassDTO>> GetAllByInstructor(Guid instructorId);
        public Task<bool> IsAssignedTo(int skmClassId, Guid instructorId);
        // The classes whose leave the user decides: the ones they teach and the classes of the batches they head (a buddy
        // doesn't decide leave). The registry decides every class's leave.
        public Task<List<int>> GetLeaveClassIds(Guid userId);
        public Task<IEnumerable<SKMClassLookup>> GetLookup();
        public Task<IEnumerable<SKMClassDTO>> GetAllByStudent(int skmStudentId);
    }
}
