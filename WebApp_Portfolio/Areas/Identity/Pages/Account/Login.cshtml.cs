#nullable disable

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApp_Portfolio.Services;

namespace WebApp_Portfolio.Areas.Identity.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly ILogger<LoginModel> _logger;
        private readonly RecaptchaService _recaptchaService;
        private readonly IConfiguration _configuration;
        private readonly ISecurityEventLogger _securityEventLogger;
        private readonly ILoginCooldownService _cooldownService;

        public LoginModel(
            SignInManager<IdentityUser> signInManager, 
            ILogger<LoginModel> logger,
            RecaptchaService recaptchaService,
            IConfiguration configuration,
            ISecurityEventLogger securityEventLogger,
            ILoginCooldownService cooldownService)
        {
            _signInManager = signInManager;
            _logger = logger;
            _recaptchaService = recaptchaService;
            _configuration = configuration;
            _securityEventLogger = securityEventLogger;
            _cooldownService = cooldownService;
        }

        public string RecaptchaSiteKey => _configuration["Recaptcha:SiteKey"] ?? "";

        [BindProperty]
        public InputModel Input { get; set; }

        public string ReturnUrl { get; set; }

        /// <summary>
        /// Remaining cooldown time in seconds (0 if no cooldown active).
        /// </summary>
        public int CooldownSecondsRemaining { get; set; }

        [TempData]
        public string ErrorMessage { get; set; }

        public class InputModel
        {
            [Required]
            [EmailAddress]
            public string Email { get; set; }

            [Required]
            [DataType(DataType.Password)]
            public string Password { get; set; }

            [Display(Name = "Remember me?")]
            public bool RememberMe { get; set; }
        }

        public async Task OnGetAsync(string returnUrl = null)
        {
            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                ModelState.AddModelError(string.Empty, ErrorMessage);
            }

            returnUrl ??= Url.Content("~/");

            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);

                ReturnUrl = returnUrl;
                CooldownSecondsRemaining = 0;
            }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            returnUrl ??= Url.Content("~/Admin");

            if (ModelState.IsValid)
            {
                // Check cooldown before attempting login
                var remainingCooldown = await _cooldownService.GetRemainingCooldownAsync(Input.Email);
                if (remainingCooldown > TimeSpan.Zero)
                {
                    CooldownSecondsRemaining = (int)Math.Ceiling(remainingCooldown.TotalSeconds);
                    var failedAttempts = await _cooldownService.GetFailedAttemptCountAsync(Input.Email);
                    
                    _logger.LogWarning(
                        "Login attempt blocked due to cooldown. Email: {Email}, Remaining: {Seconds}s, Failed attempts: {Attempts}",
                        Input.Email, CooldownSecondsRemaining, failedAttempts);
                    
                    ModelState.AddModelError(string.Empty, 
                        $"Too many failed attempts. Please wait {FormatCooldownTime(remainingCooldown)} before trying again.");
                    return Page();
                }

                // Validate reCAPTCHA first
                var recaptchaToken = Request.Form["g-recaptcha-response"].ToString();
                if (!string.IsNullOrEmpty(RecaptchaSiteKey))
                {
                    var isValidCaptcha = await _recaptchaService.ValidateAsync(recaptchaToken);
                    if (!isValidCaptcha)
                    {
                        ModelState.AddModelError(string.Empty, "CAPTCHA validation failed. Please try again.");
                        return Page();
                    }
                }

                // Use lockoutOnFailure: false since we handle rate limiting ourselves
                var result = await _signInManager.PasswordSignInAsync(Input.Email, Input.Password, Input.RememberMe, lockoutOnFailure: false);
                
                if (result.Succeeded)
                {
                    _logger.LogInformation("User logged in.");
                    await _cooldownService.RecordSuccessAsync(Input.Email);
                    await _securityEventLogger.LogLoginSuccessAsync(Input.Email);
                    return LocalRedirect(returnUrl);
                }
                if (result.RequiresTwoFactor)
                {
                    // Don't clear cooldown yet - wait for successful 2FA
                    return RedirectToPage("./LoginWith2fa", new { ReturnUrl = returnUrl, RememberMe = Input.RememberMe });
                }
                else
                {
                    // Record failed attempt and apply cooldown
                    await _cooldownService.RecordFailedAttemptAsync(Input.Email);
                    await _securityEventLogger.LogLoginFailureAsync(Input.Email, "Invalid credentials");
                    
                    // Check if cooldown is now active
                    var newCooldown = await _cooldownService.GetRemainingCooldownAsync(Input.Email);
                    if (newCooldown > TimeSpan.Zero)
                    {
                        CooldownSecondsRemaining = (int)Math.Ceiling(newCooldown.TotalSeconds);
                        ModelState.AddModelError(string.Empty, 
                            $"Invalid login attempt. Please wait {FormatCooldownTime(newCooldown)} before trying again.");
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                    }
                    return Page();
                }
            }

            return Page();
        }

        private static string FormatCooldownTime(TimeSpan time)
        {
            if (time.TotalMinutes >= 1)
            {
                var minutes = (int)Math.Ceiling(time.TotalMinutes);
                return minutes == 1 ? "1 minute" : $"{minutes} minutes";
            }
            
            var seconds = (int)Math.Ceiling(time.TotalSeconds);
            return seconds == 1 ? "1 second" : $"{seconds} seconds";
        }
    }
}