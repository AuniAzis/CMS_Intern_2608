using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    // No Delete: a student leaves the module through Status (Withdraw / Terminate / Graduated).
    public interface ISKMStudentRepository
    {
        public Task<SKMStudentDTO> Create(SKMStudentDTO objDTO);
        public Task<SKMStudentDTO> Update(SKMStudentDTO objDTO);
        public Task<SKMStudentDTO> Get(int id);
        public Task<int> Delete(int id);                    // only a student with no history yet; throws a reason otherwise
        public Task<IEnumerable<SKMStudentDTO>> GetAll();
        public Task<IEnumerable<SKMStudentDTO>> GetAllByClassId(int skmClassId);       // the Active students (attendance roster)
        public Task<IEnumerable<SKMStudentDTO>> GetClassMembers(int skmClassId);       // every student in the class, any status
        public Task<IEnumerable<SKMStudentDTO>> GetAllByInstructor(Guid instructorId);
        public Task<IEnumerable<SKMStudentDTO>> GetAllByBatchId(int batchId);
        public Task<SKMStudentDTO> GetByEduEmail(string eduEmail);

        // The class page's Student List: ticked students join the class and unticked students of the class leave it.
        // Only listed students who are still Active or Pending change. Returns how many students joined or left the class.
        public Task<int> SetClassStudents(int skmClassId, IReadOnlyCollection<int> listedStudentIds, IReadOnlyCollection<int> selectedStudentIds, Guid userId);

        // Values for the custom fields of each student's programme (the shared SKMDKMProgrammeCustomFields), filled in on
        // the student forms. Only the current programme's fields can be saved; a blank value clears the field.
        public Task<IEnumerable<SKMStudentCustomFieldValueDTO>> GetCustomFieldValues(IEnumerable<int> skmStudentIds);
        public Task SaveCustomFieldValues(int skmStudentId, Dictionary<int, string?> fieldIdToValue, Guid userId);

        // The registration documents (photo, IC, result sheet...) the registry uploads on the student edit page. A form
        // waiting over an existing person keeps them in its RegistrationData. Returns the rows changed (0 if not found).
        public Task<int> SaveDocuments(int skmStudentId, SKMStudentDTO documents, Guid userId);

        // Registration form: the student fills it in (record becomes Pending), the SKM registry approves or rejects it.
        public Task<SKMStudentDTO> GetRegistration(int id);
        public Task<SKMStudentDTO> SubmitRegistration(SKMStudentDTO objDTO, string loginEmail, Guid userId);
        public Task<SKMStudentDTO> DecideRegistration(int id, bool approve, SKMStudentDTO officeUse, Guid decidedByUserId);
        public Task<int> CountPendingRegistrations();
        public Task<IEnumerable<SKMStudentDTO>> GetAllRegistrations(string? status);

        // Bulk import from the TVET-style Excel template: check the rows, then add them all as new students or update
        // the ticked columns (SKMStudentImportRowDTO.UpdatableColumns) of existing ones, matched by Student ID.
        // Nothing is saved while any row has a problem.
        public Task<List<SKMStudentImportRowDTO>> CheckImport(List<SKMStudentImportRowDTO> rows, bool updateExisting, IReadOnlyCollection<string> updateFields);
        public Task<int> ImportNew(List<SKMStudentImportRowDTO> rows, Guid userId);
        public Task<int> ImportUpdate(List<SKMStudentImportRowDTO> rows, IReadOnlyCollection<string> updateFields, Guid userId);
    }
}
