using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IAssessmentResultRepository
    {
        public Task<AssessmentResultDTO> Create(AssessmentResultDTO objDTO);
        public Task<AssessmentResultDTO> Update(AssessmentResultDTO objDTO);
        public Task<AssessmentResultDTO> UpdateResitMark(AssessmentResultDTO objDTO);
        public Task<int> Delete(int id);
        public Task<AssessmentResultDTO> Get(int id);
        public Task<IEnumerable<AssessmentResultDTO>> GetAll();
        public Task<IEnumerable<AssessmentResultDTO>> GetAllByClassId(int classid);
        public Task<IEnumerable<AssessmentResultDTO>> GetAllByClassStudentId(int classid, int studentid); 
        public Task<IEnumerable<AssessmentResultDTO>> GetAllByClassAssessmentId(int classid, int assessmentid); 
        public Task<IEnumerable<AssessmentResultDTO>> GetAssessmentByClass(int year, int month);
        public Task<IEnumerable<AssessmentResultDTO>> GetAllWithFullMarksWithClassId(int classid, int gradeschemeid);
        //public Task<IEnumerable<AssessmentResultDTO>> GetAllWithFullMarksWithClassId(int classid, int courseid, int gradeschemeid);
        //public Task<IEnumerable<AssessmentResultDTO>> GetAssessmentReports(int CourseID, int ClassId); // use Dapper stored procedure (fast, but need to create stored procedure in the database)
        public Task<IEnumerable<AssessmentResultDTO>> GetAssessmentReports(int ClassId); // use Dapper stored procedure (fast, but need to create stored procedure in the database)
        public Task<IEnumerable<AssessmentResultDTO>> GetAssessmentReportsCPR(int ClassId); // use Dapper stored procedure (fast, but need to create stored procedure in the database)
                                                                                         //
        public Task<IEnumerable<AssessmentResultDTO>> GetAssessmentReportsCombine(List<int> classId); // use Dapper stored procedure (fast, but need to create stored procedure in the database)
        public Task<IEnumerable<AssessmentResultDTO>> GetAssessmentReportsCombineCPR(List<int> classId); // use Dapper stored procedure (fast, but need to create stored procedure in the database)

        public Task<IEnumerable<AssessmentResultDTO>> GetAssessmentReportsResit(int ClassId, int StudentId);

        public Task<IEnumerable<AssessmentResultDTO>> GetOverallPOByClass(int ClassId); 
        public Task<IEnumerable<AssessmentResultDTO>> GetOverallPOByClassCPR(int ClassId); 
        public Task<IEnumerable<AssessmentResultDTO>> GetOverallPOByClassCombine(List<int> ClassId); 
        public Task<IEnumerable<AssessmentResultDTO>> GetOverallPOByClassCombineCPR(List<int> ClassId); 
        public Task<IEnumerable<AverageReport>> GetAverageDetails(int ClassId);
        public Task<IEnumerable<AverageReport>> GetAverageDetailsCPR(int ClassId);
        public Task<IEnumerable<AverageReport>> GetAverageDetailsCombine(List<int> ClassId);
        public Task<IEnumerable<AverageReport>> GetAverageDetailsCombineCPR(List<int> ClassId);
        public Task<IEnumerable<Distribution>> GetDistributionFinal(int classId, int gradeSchemeid);
        public Task<IEnumerable<Distribution>> GetDistributionFinalCPR(int classId, int gradeSchemeid);
        public Task<IEnumerable<Distribution>> GetDistributionFinalCombine(List<int> ClassId, int gradeSchemeid);
        public Task<IEnumerable<Distribution>> GetDistributionFinalCombineCPR(List<int> ClassId, int gradeSchemeid);
        public Task<IEnumerable<AssessmentResultDTO>> GetOverallCLOByClass(int ClassId);
        public Task<IEnumerable<AssessmentResultDTO>> GetOverallCLOByClassCPR(int ClassId);
        public Task<IEnumerable<AssessmentResultDTO>> GetOverallCLOByClassCombine(List<int> ClassId);
        public Task<IEnumerable<AssessmentResultDTO>> GetOverallCLOByClassCombineCPR(List<int> ClassId);
        public Task<IEnumerable<CLOAttainment>> GetCLOAttainments(int ClassId);
        public Task<IEnumerable<CLOAttainment>> GetCLOAttainmentsCPR(int ClassId);
        public Task<IEnumerable<CLOAttainment>> GetCLOAttainmentsCombine(List<int> ClassId);
        public Task<IEnumerable<CLOAttainment>> GetCLOAttainmentsCombineCPR(List<int> ClassId);
        public Task<IEnumerable<StudentPOAssessment>> GetPLOAttainmentsByPrgramme(int prgId);
        public Task<IEnumerable<StudentPOAssessment>> GetPLOAttainmentsByPrgrammeSemester(int prgId, int semId);
        public Task<IEnumerable<StudentPOAssessment>> GetPLOAttainmentsByPrgrammeSemesterIntake(int prgId, int semId, int intakeId);
        public Task<IEnumerable<StudentPOAssessment>> GetPLOAttainmentsByPrgrammeSemesterV2(int prgId, int semId);
        public Task<IEnumerable<StudentPOAssessment>> GetOverallPOAttainmentByProgSem(int prgId, int semId);
        public Task<IEnumerable<StudentPOAssessment>> GetOverallPOAttainmentByProgSemIntake(int prgId, int semId, int intakeId);
        public Task<IEnumerable<StudentPOAssessment>> GetOverallPOAttainmentByProgramme(int prgId);
        public Task<IEnumerable<StudentPOAssessment>> GetPLOAttainmentsByPrgrammeStudent(int prgId, int stdId);
        public Task<IEnumerable<PercentageStuPerformance>> GetPercentageStuPerformance(int ClassId);
        public Task<IEnumerable<PercentageStuPerformance>> GetPercentageStuPerformanceCPR(int ClassId);
        public Task<IEnumerable<PercentageStuPerformance>> GetPercentageStuPerformanceCombine(List<int> ClassId);
        public Task<IEnumerable<PercentageStuPerformance>> GetPercentageStuPerformanceCombineCPR(List<int> ClassId);
        public Task<IEnumerable<StudentPLOBySemester>> GetAllPLOMarksBySemesterAndPLO(int prgId);
        public Task<IEnumerable<StudentPLOBySemester>> GetAllPLOMarksBySemesterAndPLOByIntake(int prgId, int intakeId);
        public Task<IEnumerable<PLOSemesterSummary>> GetPLOSummaryBySemester(int prgId);


    }
}