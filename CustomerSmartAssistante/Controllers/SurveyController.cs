using CustomerSmartAssistante.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CustomerSmartAssistante.Controllers
{
    [Authorize]
    public class SurveyController : Controller
    {
        private readonly ISurveyService _surveyService;
        private readonly ILogger<SurveyController> _logger;

        public SurveyController(ISurveyService surveyService, ILogger<SurveyController> logger)
        {
            _surveyService = surveyService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var questions = await _surveyService.GetAllQuestionsAsync();
            return View(questions);
        }

        [HttpGet]
        [Route("Survey/Question/{id}")]
        public async Task<IActionResult> Question(int id)
        {
            var question = await _surveyService.GetQuestionByIdAsync(id);
            if (question == null)
            {
                _logger.LogWarning("Question not found with ID: {QuestionId}", id);
                return NotFound();
            }

            _logger.LogInformation("Loading question {QuestionId} (QuestionNumber: {QuestionNumber}, DisplayOrder: {DisplayOrder})", 
                id, question.QuestionNumber, question.DisplayOrder);
            
            ViewData["CurrentQuestion"] = id;
            return View(question);
        }

        [HttpPost]
        [Consumes("application/json")]
        public async Task<IActionResult> SubmitAnswer([FromBody] SubmitAnswerRequest request)
        {
            try
            {
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value 
                    ?? User.Identity?.Name;

                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized();
                }

                _logger.LogInformation("User {UserId} submitting answer for question {QuestionId}, option {OptionId}", 
                    userId, request.QuestionId, request.OptionId);

                await _surveyService.SaveResponseAsync(userId, request.QuestionId, request.OptionId);

                // Get current question to find its DisplayOrder
                var currentQuestion = await _surveyService.GetQuestionByIdAsync(request.QuestionId);
                if (currentQuestion == null)
                {
                    _logger.LogError("Current question {QuestionId} not found", request.QuestionId);
                    return NotFound();
                }

                _logger.LogInformation("Current question DisplayOrder: {DisplayOrder}", currentQuestion.DisplayOrder);

                // Get all questions and find the next one by DisplayOrder
                var allQuestions = await _surveyService.GetAllQuestionsAsync();
                _logger.LogInformation("Total questions in system: {Count}", allQuestions.Count);

                var nextQuestion = allQuestions.FirstOrDefault(q => q.DisplayOrder > currentQuestion.DisplayOrder);

                if (nextQuestion != null)
                {
                    _logger.LogInformation("Moving from question {CurrentQuestionId} (DisplayOrder: {CurrentDisplayOrder}) to question {NextQuestionId} (DisplayOrder: {NextDisplayOrder})", 
                        request.QuestionId, currentQuestion.DisplayOrder, nextQuestion.Id, nextQuestion.DisplayOrder);
                    
                    return Json(new { nextQuestionId = nextQuestion.Id });
                }
                else
                {
                    // No more questions, all questions answered - calculate results
                    _logger.LogInformation("No next question found. User {UserId} has answered all questions. Redirecting to Results.", userId);
                    return Json(new { redirectUrl = "/Survey/Results" });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error submitting answer for question {QuestionId}", request.QuestionId);
                return BadRequest(new { error = "An error occurred while saving your response." });
            }
        }

        [HttpGet]
        public async Task<IActionResult> Results()
        {
            try
            {
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value 
                    ?? User.Identity?.Name;

                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized();
                }

                _logger.LogInformation("Loading results for user {UserId}", userId);

                var result = await _surveyService.CalculateResultAsync(userId);
                if (result == null)
                {
                    _logger.LogWarning("Survey calculation failed for user: {UserId}. User may not have answered all questions.", userId);
                    return BadRequest("يجب الإجابة على جميع الأسئلة أولاً");
                }

                var productScores = await _surveyService.GetProductScoresAsync(result.Id);
                _logger.LogInformation("Results loaded successfully for user {UserId}. Recommended product: {ProductId}", 
                    userId, result.RecommendedProductId);

                ViewData["Result"] = result;
                ViewData["ProductScores"] = productScores;

                return View(productScores);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading results");
                return BadRequest("حدث خطأ عند تحميل النتائج");
            }
        }
    }
}

// Request model for SubmitAnswer
public class SubmitAnswerRequest
{
    public int QuestionId { get; set; }
    public int OptionId { get; set; }
}