using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    // No Delete: a student leaves the module through Status (Withdraw / Terminate / Graduated).
    public interface IDKMStudentRepository
    {
        public Task<DKMStudentDTO> Create(DKMStudentDTO objDTO);
        public Task<DKMStudentDTO> Update(DKMStudentDTO objDTO);
        public Task<DKMStudentDTO> Get(int id);
        public Task<int> Delete(int id);                    // only a student with no history yet; throws a reason otherwise
        public Task<IEnumerable<DKMStudentDTO>> GetAll();
        public Task<IEnumerable<DKMStudentDTO>> GetAllByClassId(int dkmClassId);       // the Active students (attendance roster)
        public Task<IEnumerable<DKMStudentDTO>> GetClassMembers(int dkmClassId);       // every student in the class, any status
        public Task<IEnumerable<DKMStudentDTO>> GetAllByInstructor(Guid instructorId);
        public Task<IEnumerable<DKMStudentDTO>> GetAllByBatchId(int batchId);
        public Task<DKMStudentDTO> GetByEduEmail(string eduEmail);

        // The class page's Student List: ticked students join the class and unticked students of the class leave it.
        // Only listed students who are still Active or Pending change. Returns how many students joined or left the class.
        public Task<int> SetClassStudents(int dkmClassId, IReadOnlyCollection<int> listedStudentIds, IReadOnlyCollection<int> selectedStudentIds, Guid userId);

        // Values for the custom fields of each student's programme (the shared SKMDKMProgrammeCustomFields), filled in on
        // the student forms. Only the current programme's fields can be saved; a blank value clears the field.
        public Task<IEnumerable<DKMStudentCustomFieldValueDTO>> GetCustomFieldValues(IEnumerable<int> dkmStudentIds);
        public Task SaveCustomFieldValues(int dkmStudentId, Dictionary<int, string?> fieldIdToValue, Guid userId);

        // The registration documents (photo, IC, result sheet, SKM L3 certificate...) the registry uploads on the student edit
        // page. A form waiting over an existing person keeps them in its RegistrationData. Returns the rows changed (0 if not found).
        public Task<int> SaveDocuments(int dkmStudentId, DKMStudentDTO documents, Guid userId);

        // Registration form: the student fills it in (record becomes Pending), the DKM registry approves or rejects it.
        public Task<DKMStudentDTO> GetRegistration(int id);
        public Task<DKMStudentDTO> SubmitRegistration(DKMStudentDTO objDTO, string loginEmail, Guid userId);
        public Task<DKMStudentDTO> DecideRegistration(int id, bool approve, DKMStudentDTO officeUse, Guid decidedByUserId);
        public Task<int> CountPendingRegistrations();
        public Task<IEnumerable<DKMStudentDTO>> GetAllRegistrations(string? status);

        // Bulk import from the TVET-style Excel template: check the rows, then add them all as new students or update
        // the ticked columns (DKMStudentImportRowDTO.UpdatableColumns) of existing ones, matched by Student ID.
        // Nothing is saved while any row has a problem.
        public Task<List<DKMStudentImportRowDTO>> CheckImport(List<DKMStudentImportRowDTO> rows, bool updateExisting, IReadOnlyCollection<string> updateFields);
        public Task<int> ImportNew(List<DKMStudentImportRowDTO> rows, Guid userId);
        public Task<int> ImportUpdate(List<DKMStudentImportRowDTO> rows, IReadOnlyCollection<string> updateFields, Guid userId);
    }
}
