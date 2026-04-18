using CustomerSmartAssistante.Models.Survey;

namespace CustomerSmartAssistante.IServices
{
    public interface ISurveyService
    {
        Task<List<Question>> GetAllQuestionsAsync();
        Task<Question?> GetQuestionByIdAsync(int questionId);
        Task<List<SurveyOption>> GetOptionsByQuestionAsync(int questionId);
        Task SaveResponseAsync(string userId, int questionId, int optionId);
        Task<SurveyResult?> CalculateResultAsync(string userId);
        Task<List<ProductScore>> GetProductScoresAsync(int surveyResultId);
        Task<bool> HasUserCompletedSurveyAsync(string userId);
    }
}