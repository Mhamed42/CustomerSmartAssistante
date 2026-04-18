using System.Diagnostics;
using CustomerSmartAssistante.IServices;
using CustomerSmartAssistante.Models;
using Microsoft.AspNetCore.Mvc;

namespace CustomerSmartAssistante.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ISurveyService _surveyService;

        public HomeController(ILogger<HomeController> logger, ISurveyService surveyService)
        {
            _logger = logger;
            _surveyService = surveyService;
        }

        public async Task<IActionResult> Index()
        {
            _logger.LogInformation("Home Index called");

            try
            {
                var isAuthenticated = User.Identity?.IsAuthenticated ?? false;
                var userName = HttpContext.Session.GetString("UserName") ?? "Guest";
                
                _logger.LogInformation("User authenticated: {IsAuthenticated}, Name: {UserName}", isAuthenticated, userName);
                
                ViewData["IsAuthenticated"] = isAuthenticated;
                ViewData["UserName"] = userName;
                ViewData["HasCompletedSurvey"] = false;

                if (isAuthenticated)
                {
                    var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                    
                    _logger.LogInformation("User ID from claims: {UserId}", userId);

                    if (string.IsNullOrEmpty(userId))
                    {
                        // Try fallback to session
                        userId = HttpContext.Session.GetString("UserId");
                        _logger.LogInformation("User ID from session: {UserId}", userId);
                    }

                    if (!string.IsNullOrEmpty(userId))
                    {
                        try
                        {
                            var hasSurveyCompleted = await _surveyService.HasUserCompletedSurveyAsync(userId);
                            _logger.LogInformation("Survey completed: {HasCompleted} for user: {UserId}", hasSurveyCompleted, userId);
                            ViewData["HasCompletedSurvey"] = hasSurveyCompleted;
                        }
                        catch (Exception surveyEx)
                        {
                            _logger.LogError(surveyEx, "Error checking survey completion for user: {UserId}", userId);
                        }
                    }
                }
                
                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in Home Index");
                // Don't return error view, just render home with defaults
                ViewData["IsAuthenticated"] = false;
                ViewData["UserName"] = "Guest";
                ViewData["HasCompletedSurvey"] = false;
                return View();
            }
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
