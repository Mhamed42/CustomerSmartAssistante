using CustomerSmartAssistante.IServices;
using CustomerSmartAssistante.Models.DbContext;
using CustomerSmartAssistante.Models.Survey;
using Microsoft.EntityFrameworkCore;

namespace CustomerSmartAssistante.Services
{
    public class SurveyService : ISurveyService
    {
        private readonly UserDbContext _context;
        private readonly ILogger<SurveyService> _logger;

        public SurveyService(UserDbContext context, ILogger<SurveyService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<Question>> GetAllQuestionsAsync()
        {
            try
            {
                var questions = await _context.Questions
                    .OrderBy(q => q.DisplayOrder)
                    .Include(q => q.Options)
                    .ToListAsync();

                // Order options after loading from database
                foreach (var question in questions)
                {
                    if (question.Options != null)
                    {
                        question.Options = question.Options.OrderBy(o => o.DisplayOrder).ToList();
                    }
                }

                return questions;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching questions");
                return new List<Question>();
            }
        }

        public async Task<Question?> GetQuestionByIdAsync(int questionId)
        {
            try
            {
                var question = await _context.Questions
                    .Include(q => q.Options)
                    .FirstOrDefaultAsync(q => q.Id == questionId);

                // Order options after loading from database
                if (question?.Options != null)
                {
                    question.Options = question.Options.OrderBy(o => o.DisplayOrder).ToList();
                }

                return question;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching question: {QuestionId}", questionId);
                return null;
            }
        }

        public async Task<List<SurveyOption>> GetOptionsByQuestionAsync(int questionId)
        {
            try
            {
                return await _context.SurveyOptions
                    .Where(o => o.QuestionId == questionId)
                    .OrderBy(o => o.DisplayOrder)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching options for question: {QuestionId}", questionId);
                return new List<SurveyOption>();
            }
        }

        public async Task SaveResponseAsync(string userId, int questionId, int optionId)
        {
            try
            {
                // Delete existing response for this question from this user
                var existingResponse = await _context.SurveyResponses
                    .FirstOrDefaultAsync(r => r.UserId == userId && r.QuestionId == questionId);

                if (existingResponse != null)
                {
                    _context.SurveyResponses.Remove(existingResponse);
                }

                // Add new response
                var response = new SurveyResponse
                {
                    UserId = userId,
                    QuestionId = questionId,
                    SelectedOptionId = optionId,
                    SubmittedAt = DateTime.UtcNow
                };

                _context.SurveyResponses.Add(response);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Response saved for user: {UserId}, question: {QuestionId}", userId, questionId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving response for user: {UserId}, question: {QuestionId}", userId, questionId);
            }
        }

        public async Task<SurveyResult?> CalculateResultAsync(string userId)
        {
            try
            {
                // Check if user has already completed the survey
                var existingResult = await _context.SurveyResults
                    .FirstOrDefaultAsync(r => r.UserId == userId);

                if (existingResult != null)
                {
                    _logger.LogInformation("Survey already completed for user: {UserId}", userId);
                    return existingResult;
                }

                // Get all responses from user
                var responses = await _context.SurveyResponses
                    .Where(r => r.UserId == userId)
                    .Include(r => r.SelectedOption)
                    .ThenInclude(o => o!.Scores)
                    .ToListAsync();

                // Get total number of questions
                var totalQuestions = await _context.Questions.CountAsync();

                // Check if user has answered all questions
                if (responses.Count != totalQuestions)
                {
                    _logger.LogWarning("User {UserId} has not answered all questions. Answered: {AnsweredCount}, Total: {TotalCount}", 
                        userId, responses.Count, totalQuestions);
                    return null;
                }

                if (!responses.Any())
                {
                    return null;
                }

                // Calculate product scores
                var productScores = new Dictionary<int, int>();

                foreach (var response in responses)
                {
                    if (response.SelectedOption?.Scores != null)
                    {
                        foreach (var score in response.SelectedOption.Scores)
                        {
                            if (!productScores.ContainsKey(score.ProductId))
                            {
                                productScores[score.ProductId] = 0;
                            }
                            productScores[score.ProductId] += score.Score;
                        }
                    }
                }

                // Find recommended product
                var recommendedProductId = productScores.OrderByDescending(p => p.Value).FirstOrDefault().Key;

                // Save result
                var result = new SurveyResult
                {
                    UserId = userId,
                    CompletedAt = DateTime.UtcNow,
                    RecommendedProductId = recommendedProductId
                };

                _context.SurveyResults.Add(result);
                await _context.SaveChangesAsync();

                // Create product scores
                var rank = 1;
                foreach (var productScore in productScores.OrderByDescending(p => p.Value))
                {
                    _context.ProductScores.Add(new ProductScore
                    {
                        SurveyResultId = result.Id,
                        ProductId = productScore.Key,
                        TotalScore = productScore.Value,
                        Rank = rank++
                    });
                }

                await _context.SaveChangesAsync();

                _logger.LogInformation("Survey result calculated for user: {UserId}", userId);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating result for user: {UserId}", userId);
                return null;
            }
        }

        public async Task<List<ProductScore>> GetProductScoresAsync(int surveyResultId)
        {
            try
            {
                return await _context.ProductScores
                    .Where(ps => ps.SurveyResultId == surveyResultId)
                    .Include(ps => ps.Product)
                    .OrderBy(ps => ps.Rank)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching product scores for result: {ResultId}", surveyResultId);
                return new List<ProductScore>();
            }
        }

        public async Task<bool> HasUserCompletedSurveyAsync(string userId)
        {
            try
            {
                return await _context.SurveyResults
                    .AnyAsync(r => r.UserId == userId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking survey completion for user: {UserId}", userId);
                return false;
            }
        }
    }
}