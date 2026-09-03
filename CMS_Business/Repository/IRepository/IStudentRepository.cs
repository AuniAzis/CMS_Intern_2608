using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMS_DataAccess;
using CMS_Models;
using Microsoft.EntityFrameworkCore;

namespace CMS_Business.Repository.IRepository
{
    public interface IStudentRepository
    {
        public Task<StudentDTO> Create(StudentDTO objDTO);
        public Task<StudentDTO> Update(StudentDTO objDTO);
        public Task<int> Delete(int id);
        public Task<int> GetCount();
        public Task<StudentDTO> Get(int id);
        public Task<IEnumerable<StudentDTO>> GetAll();
        public Task<IEnumerable<StudentDTO>> GetAllWithLatestEnrollment();
        public Task<IEnumerable<StudentDTO>> GetAllStudentEnrollment();
        //public Task<IEnumerable<StudentDTO>> GetAllByIsActive();
        public Task<IEnumerable<StudentDTO>> GetByProgrammeSem(int id, int semId);
        public Task<StudentDTO> InsertStudent(StudentDTO objDTO);
        public Task<IEnumerable<StudentLookup>> GetLookup();
        public Task<IEnumerable<StudentLookup>> GetLookupByClassId(int classId);
        public Task<IEnumerable<StudentLookup>> GetLookupByIntake(int progId, int intakeId);
        public Task<IEnumerable<StudentLookup>> GetLookupByProgramme(int progId);
        public Task<StudentDTO> GetByStudentNRIC(string NRIC);
        public Task<StudentDTO> GetByStudentPersonalEmail(string studentPersonalEmail);
        public Task<StudentDTO> GetByStudentVitroxEmail(string VitroxEmail);
        public Task<StudentDTO> GetByStudentBadgeId(string BadgeId);
        public Task<StudentDTO> GetByFormalNameAndNric(string formalName, string nric);
        public Task<StudentDetailsDTO> GetStudentDetailsByStudentId(int stdId);

        //API
        public Task<IEnumerable<object>> GetStudentIsActive();
        public Task<IEnumerable<object>> GetStudentDiploma();
        public Task<IEnumerable<dynamic>> GetStudents(); // added to match implementation

        //public Task<IEnumerable<StudentDTO>> GetLatest(int count);
        //public Task<IEnumerable<StudentDTO>> GetPageData(int skip, int take);
    }
}
