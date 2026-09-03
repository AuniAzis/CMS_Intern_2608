using CMS_Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface ISSISurveyQuestionRepository
    {
        Task<SSISurveyQuestionDTO> Create(SSISurveyQuestionDTO dto);
        Task<SSISurveyQuestionDTO> Update(SSISurveyQuestionDTO dto);
        Task<int> Delete(int id);

        // Assign by copying text from SSIQuestions into SSISurveyQuestion
        Task<SSISurveyQuestionDTO> AssignQuestionToSurvey(int questionId, int surveyId);
        // FK-based fetch no longer applicable
        Task<SSISurveyQuestionDTO?> GetByQuestionId(int questionId);
        Task<IEnumerable<SSISurveyQuestionDTO>> GetBySurveyId(int surveyId);
        Task<bool> HasSurveyForCategory(int categoryId);
        // Decoupled, return empty for now
        Task<IEnumerable<SSIQuestionDTO>> GetQuestionsForSurvey(int surveyId);
    }
}
