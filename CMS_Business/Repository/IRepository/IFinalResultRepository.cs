using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IFinalResultRepository
    {
        public Task<FinalResultDTO> Create(FinalResultDTO objDTO);
        public Task<FinalResultDTO> Update(FinalResultDTO objDTO);
        public Task<FinalResultDTO> Get(int studentId, int classId);
        public Task<IEnumerable<FinalResultDTO>> GetAllByClassId(int classId);
        public Task<IEnumerable<FinalResultDTO>> GetAllResitByClassId(int classId);
        public Task<IEnumerable<FinalResultDTO>> GetStudentResultByCumulativeSemesterFinalResut (int studentId, int enrollmentId, int semesterId);
        public Task<IEnumerable<FinalResultDTO>> GetStudentResultByCumulativeSemesterFinalResultv2 (int studentId, int enrollmentId, int semesterId);
        public Task<IEnumerable<FinalResultDTO>> GetAllResultFinalBySemester(int semesterId);
        public Task<IEnumerable<FinalResultDTO>> GetAllResultFinalBySemesterProgramme(int semesterId, int programmeId);
        public Task<IEnumerable<FinalResultDTO>> GetCurrentSemResult(int studentId, int currentSemId);
       
        public Task<IEnumerable<FinalResultDTO>> GetAllStudentList(int semesterId);
        public Task<IEnumerable<StudentDTO>> GetAllStudentListTESTdata();
        public Task<IEnumerable<FinalResultDTO>> GetResitAndRetakeResults();
        public Task<IEnumerable<FinalResultDTO>> GetResitAndRetakeResultsBySemester(int semesterId);
        public Task<IEnumerable<FinalResultDTO>> GetResitAndRetakeResultsByClass(int classId);
        public Task<IEnumerable<FinalResultDTO>> GetResitAndRetakeResultsByProgramme(int programmeId);
        public Task<IEnumerable<FinalResultDTO>> GetResitAndRetakeResultsBySemesterAndProgramme(int semesterId, int programmeId);
        public Task<Dictionary<int, int>> GetCourseAttemptCountsByClassId(int classId);
    }
}
