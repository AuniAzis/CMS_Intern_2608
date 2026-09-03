using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IEnrollmentClassRepository
    {
        public Task<EnrollmentClassDTO> Create(EnrollmentClassDTO objDTO);
        public Task<EnrollmentClassDTO> Update(EnrollmentClassDTO objDTO);
        public Task<int> Delete(int id);
        public Task<EnrollmentClassDTO> Get(int id);
        public Task<IEnumerable<EnrollmentClassDTO>> GetAll();
        public Task<IEnumerable<EnrollmentClassDTO>> GetAllEnrollmentByClassId(int classId);
        public Task<IEnumerable<EnrollmentClassDTO>> GetAllEnrollmentByStudentId(int studentId);
        public Task<IEnumerable<EnrollmentClassDTO>> GetActiveEnrollmentByStudentId(int studentId);
        public Task<IEnumerable<EnrollmentClassDTO>> GetAllEnrollmentByEnrollmentId(int enrollmentId);
        public Task<IEnumerable<EnrollmentClassDTO>> GetStudentResultBySem(int studentId, int semesterId);
        public Task<IEnumerable<EnrollmentClassDTO>> GetStudentResultBySemA(int studentId, int semesterId);
        public Task<IEnumerable<EnrollmentClassDTO>> GetStudentResultBySemv2(int studentId, int semesterId);
        public Task<IEnumerable<EnrollmentClassDTO>> GetStudentResultBySemv2(int studentId, int semesterId, int enrollmentId);
        public Task<IEnumerable<EnrollmentClassDTO>> GetStudentResultBySemv3(int studentId, int semesterId);
        public Task<IEnumerable<EnrollmentClassDTO>> GetStudentResultByCumulativeSemester(int studentId, int semesterId);
        public Task<IEnumerable<EnrollmentClassDTO>> GetUnenrollStudent(int classId);
        public Task<IEnumerable<EnrollmentClassDTO>> GetStudentEnrolledSemester(int semesterId);
        public Task<IEnumerable<EnrollmentClassDTO>> GetStudentEnrolledSemesterProgramme(int semesterId, int programmeId);
        public Task<EnrollmentClassDTO> GetStudentEnrolledClass(int classId, int enrollmentId);


    }
}
