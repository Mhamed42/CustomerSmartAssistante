using CustomerSmartAssistante.IServices;
using CustomerSmartAssistante.Models.User;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CustomerSmartAssistante.Controllers
{
    public class AuthController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IOtpService _otpService;
        private readonly IJwtTokenService _jwtTokenService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IOtpService otpService,
            IJwtTokenService jwtTokenService,
            ILogger<AuthController> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _otpService = otpService;
            _jwtTokenService = jwtTokenService;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Generate OTP
                    await _otpService.GenerateOtpAsync(model.PhoneNumber, model.Email);

                    // Store registration data in session
                    HttpContext.Session.SetString("RegisterEmail", model.Email);
                    HttpContext.Session.SetString("RegisterPhoneNumber", model.PhoneNumber);
                    HttpContext.Session.SetString("RegisterNationalId", model.NationalId);
                    HttpContext.Session.SetString("RegisterPassword", model.Password);

                    _logger.LogInformation("OTP generated for registration: {Email}", model.Email);
                    return RedirectToAction(nameof(VerifyOtp));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error during registration");
                    ModelState.AddModelError(string.Empty, "An error occurred. Please try again.");
                }
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult VerifyOtp()
        {
            var phoneNumber = HttpContext.Session.GetString("RegisterPhoneNumber");

            if (string.IsNullOrEmpty(phoneNumber))
            {
                return RedirectToAction(nameof(Register));
            }

            var model = new VerifyOtpViewModel
            {
                PhoneNumber = phoneNumber
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VerifyOtp(VerifyOtpViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Verify OTP
                    var isValidOtp = await _otpService.VerifyOtpAsync(model.PhoneNumber, model.OtpCode);

                    if (!isValidOtp)
                    {
                        ModelState.AddModelError(string.Empty, "Invalid or expired OTP");
                        return View(model);
                    }

                    // Retrieve registration data from session
                    var email = HttpContext.Session.GetString("RegisterEmail");
                    var phoneNumber = HttpContext.Session.GetString("RegisterPhoneNumber");
                    var nationalId = HttpContext.Session.GetString("RegisterNationalId");
                    var password = HttpContext.Session.GetString("RegisterPassword");

                    // Create user
                    var user = new ApplicationUser
                    {
                        UserName = email,
                        Email = email,
                        PhoneNumber = phoneNumber,
                        NationalId = nationalId
                    };

                    var result = await _userManager.CreateAsync(user, password);

                    if (result.Succeeded)
                    {
                        // Clear session data
                        HttpContext.Session.Remove("RegisterEmail");
                        HttpContext.Session.Remove("RegisterPhoneNumber");
                        HttpContext.Session.Remove("RegisterNationalId");
                        HttpContext.Session.Remove("RegisterPassword");

                        _logger.LogInformation("User registered successfully: {Email}", email);
                        
                        // Redirect to login
                        return RedirectToAction(nameof(Login));
                    }

                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error verifying OTP");
                    ModelState.AddModelError(string.Empty, "An error occurred. Please try again.");
                }
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            _logger.LogInformation("Login attempt for identifier: {Identifier}", model.Identifier);

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Login attempt with invalid model state");
                return View(model);
            }

            try
            {
                ApplicationUser? user = null;

                // Try to find user by email/username first
                user = await _userManager.FindByNameAsync(model.Identifier);
                _logger.LogInformation("User lookup by username: {Found}", user != null);

                // If not found by email/username, search by phone number or national ID
                if (user == null)
                {
                    var allUsers = _userManager.Users.ToList();
                    user = allUsers.FirstOrDefault(u => u.PhoneNumber == model.Identifier || u.NationalId == model.Identifier);
                    _logger.LogInformation("User lookup by phone/nationalId: {Found}", user != null);
                }

                if (user == null)
                {
                    _logger.LogWarning("User not found for identifier: {Identifier}", model.Identifier);
                    ModelState.AddModelError(string.Empty, "User not found.");
                    return View(model);
                }

                _logger.LogInformation("Found user: {UserId}, attempting password sign-in", user.Id);

                var signInResult = await _signInManager.PasswordSignInAsync(
                    user.UserName!, model.Password, model.RememberMe, lockoutOnFailure: true);

                _logger.LogInformation("SignIn result - Succeeded: {Succeeded}, IsLockedOut: {IsLockedOut}", 
                    signInResult.Succeeded, signInResult.IsLockedOut);

                if (signInResult.Succeeded)
                {
                    // Store user info in session
                    HttpContext.Session.SetString("UserName", user.Email ?? user.UserName ?? "User");
                    HttpContext.Session.SetString("UserId", user.Id);

                    _logger.LogInformation("User logged in successfully: {UserId}", user.Id);
                    
                    // Redirect to Survey page
                    return RedirectToAction("Index", "Survey");
                }

                if (signInResult.IsLockedOut)
                {
                    _logger.LogWarning("User account locked: {UserId}", user.Id);
                    ModelState.AddModelError(string.Empty, "Account locked. Try again later.");
                }
                else
                {
                    _logger.LogWarning("Invalid password for user: {UserId}", user.Id);
                    ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login");
                ModelState.AddModelError(string.Empty, "An error occurred. Please try again.");
            }

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            
            // Clear JWT tokens from session
            HttpContext.Session.Remove("AccessToken");
            HttpContext.Session.Remove("RefreshToken");
            HttpContext.Session.Remove("UserName");
            HttpContext.Session.Remove("UserId");
            
            _logger.LogInformation("User logged out");
            return RedirectToAction(nameof(Login));
        }
    }
}
