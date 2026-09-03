using CMS_Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface ISSISurveyStudentRepository
    {
        Task<SSISurveyStudentDTO> Create(SSISurveyStudentDTO objDTO);
        Task<IEnumerable<SSISurveyStudentDTO>> GetBySurvey(int surveyId);
        Task<IEnumerable<SSISurveyStudentDTO>> GetByStudent(int studentId);
        // Add more as needed
    }
}
