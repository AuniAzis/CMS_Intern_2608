using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IEnrollmentRepository
    {
        public Task<EnrollmentDTO> Create(EnrollmentDTO objDTO);
        public Task<EnrollmentDTO> Update(EnrollmentDTO objDTO);
        public Task<int> Delete(int id);
        public Task<EnrollmentDTO> Get(int id);
        public Task<Guid> IssueAcceptanceToken(int enrollmentId);
        public Task<EnrollmentDTO> GetByAcceptanceToken(Guid token);
        public Task<EnrollmentDTO> ConsumeAcceptanceToken(Guid token);
        public Task<IEnumerable<EnrollmentDTO>> GetAll();
        public Task<EnrollmentDTO> GetByStudentID(int studentId);
        public Task<EnrollmentDTO> GetByStudentIDActivePending(int studentId);
        public Task<EnrollmentDTO> GetLatestEnrollmentByStudentID(int studentId);
        public Task<EnrollmentDTO> GetLatestActiveEnrollmentByStudentID(int studentId);
        public Task<IEnumerable<EnrollmentDTO>> GetAllEnrollmentListByStudentId(int studentId);
        public Task<IEnumerable<EnrollmentDTO>> GetBySemesterId(int semesterId);
        public Task<IEnumerable<EnrollmentDTO>> GetByProgrammeId(int programmeId);
        public Task<IEnumerable<EnrollmentDTO>> GetBySemesterAndProgramme(int semesterId, int programmeId);

        public Task<IEnumerable<EnrollmentDTO>> GetAllWithDetails();
        public Task<IEnumerable<EnrollmentDTO>> GetAllWithDetailsByStudentId(int studentId);
        public Task<IEnumerable<EnrollmentDTO>> GetNonRegisterClassEnrollment();
        public Task<IEnumerable<EnrollmentDTO>> GetGraduatedStudent();
        public Task<EnrollmentDTO?> GetBySerialNo(string serialNo);

        //transcript
        public Task<IEnumerable<EnrollmentDTO>> GetListCourseEnrolled(int studentId);
        public Task<IEnumerable<EnrollmentDTO>> GetListCourseEnrolledByEnrollment(int enrollmentId);
    }
}
