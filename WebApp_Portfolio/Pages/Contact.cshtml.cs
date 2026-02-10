/*
 * Contact.cshtml.cs - Code-behind for the Contact page
 * 
 * Handles contact form submissions:
 * 1. Data is validated (client-side and server-side)
 * 2. Message is saved to the database
 * 3. Success message is shown to the visitor
 */

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApp_Portfolio.Models;
using WebApp_Portfolio.Services;

namespace WebApp_Portfolio.Pages
{
    public class ContactModel : PageModel
    {
        private readonly ContactService _contactService;
        private readonly RecaptchaService _recaptchaService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<ContactModel> _logger;

        public ContactModel(ContactService contactService, RecaptchaService recaptchaService, IConfiguration configuration, ILogger<ContactModel> logger)
        {
            _contactService = contactService;
            _recaptchaService = recaptchaService;
            _configuration = configuration;
            _logger = logger;
        }

        public string RecaptchaSiteKey => _configuration["Recaptcha:SiteKey"] ?? string.Empty;

        [BindProperty]
        public ContactFormModel ContactForm { get; set; } = new();

        public bool ShowSuccessMessage { get; set; } = false;

        public string? ErrorMessage { get; set; }

        public void OnGet()
        {
        }

        [BindProperty]
        public string? RecaptchaToken { get; set; }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var recaptchaConfigured = !string.IsNullOrEmpty(_configuration["Recaptcha:SiteKey"])
                                  && !string.IsNullOrEmpty(_configuration["Recaptcha:SecretKey"]);

            if (recaptchaConfigured)
            {
                var isValid = await _recaptchaService.ValidateAsync(RecaptchaToken ?? string.Empty);
                if (!isValid)
                {
                    _logger.LogWarning("reCAPTCHA validation failed for contact form submission from {Email}", ContactForm.Email);
                    ErrorMessage = "reCAPTCHA verification failed. Please try again.";
                    return Page();
                }
            }

            try
            {
                var message = new ContactMessage
                {
                    Name = ContactForm.Name,
                    Email = ContactForm.Email,
                    Message = ContactForm.Message,
                    SubmittedAt = DateTime.UtcNow,
                    IsRead = false,
                    IsReplied = false,
                    IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString()
                };

                await _contactService.SubmitMessageAsync(message);

                _logger.LogInformation(
                    "Contact form submitted by {Name} ({Email}) at {Time}",
                    message.Name,
                    message.Email,
                    message.SubmittedAt
                );

                ShowSuccessMessage = true;
                ContactForm = new ContactFormModel();
                ModelState.Clear();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving contact message from {Email}", ContactForm.Email);
                ErrorMessage = "Sorry, there was a problem sending your message. Please try again later.";
            }

            return Page();
        }
    }

    public class ContactFormModel
    {
        [Required(ErrorMessage = "Please enter your name")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        [Display(Name = "Your Name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter your email")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        [StringLength(200, ErrorMessage = "Email cannot exceed 200 characters")]
        [Display(Name = "Email Address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter a message")]
        [StringLength(2000, MinimumLength = 10, 
            ErrorMessage = "Message must be between 10 and 2000 characters")]
        [Display(Name = "Your Message")]
        public string Message { get; set; } = string.Empty;
    }
}