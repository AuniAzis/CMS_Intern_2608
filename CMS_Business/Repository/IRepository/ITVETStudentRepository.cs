using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    // The TVET student list: one person (TVETStudentDTO.Id) with many enrollments, at most one of them Active. A
    // TVETStudentDTO shows the person with their Active enrollment, else their latest (EnrollmentId). Adding a student
    // whose IC number is already in the list adds the enrollment to that person. Methods that change an enrollment
    // return Notice when that graduated the person's other Active enrollment.
    public interface ITVETStudentRepository
    {
        // The person with their first enrollment (StudentId, ProgrammeId, CompanyId, StudentBadge, Status).
        public Task<TVETStudentDTO> Create(TVETStudentDTO objDTO);
        // The person's fields and, when EnrollmentId is set, that enrollment's.
        public Task<TVETStudentDTO> Update(TVETStudentDTO objDTO);
        // Only the person's fields.
        public Task<TVETStudentDTO> UpdatePerson(TVETStudentDTO objDTO);
        // Throws (with the reason) when the person has enrollments or attendance; 0 when not found.
        public Task<int> Delete(int id);
        public Task<TVETStudentDTO> Get(int id);
        // One row per person, except people whose only enrollments are SKM / DKM registrations still Pending or Rejected.
        public Task<IEnumerable<TVETStudentDTO>> GetAll();
        // The cohort's Active enrollments (the TVET class roster): Id is the person, EnrollmentId the enrollment.
        public Task<IEnumerable<TVETStudentDTO>> GetAllByCompanyId(int id);
        public Task<TVETStudentDTO> GetByStudentBadgeId(string id);
        public Task<TVETStudentDTO> GetByNRIC(string nric);
        // Throws when several enrollments share the student ID.
        public Task<TVETStudentDTO> GetByStudentId(string studentId);

        public Task<IEnumerable<TVETEnrollmentDTO>> GetEnrollments(int tvetStudentId);
        public Task<TVETEnrollmentDTO> CreateEnrollment(TVETEnrollmentDTO objDTO);
        public Task<TVETEnrollmentDTO> UpdateEnrollment(TVETEnrollmentDTO objDTO);

        // Create New import: CheckImport lists the problems (empty when there are none); ImportNew adds every row, all or
        // nothing, and returns what else changed.
        public Task<List<string>> CheckImport(List<TVETStudentDTO> rows);
        public Task<List<string>> ImportNew(List<TVETStudentDTO> rows, Guid userId);
    }
}
