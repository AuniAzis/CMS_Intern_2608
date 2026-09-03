using CMS_Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface ISSISurveyAnswerRepository
    {
        Task<SSISurveyAnswerDTO> Create(SSISurveyAnswerDTO objDTO);
        Task<IEnumerable<SSISurveyAnswerDTO>> GetBySurveyStudent(int surveyId, int studentId);
        Task<IEnumerable<SSISurveyAnswerDTO>> GetBySurveyClassLecturer(int surveyId, int classId, string lecturerId);
        Task<bool> HasAnswersForQuestion(int questionId);
    }
}
