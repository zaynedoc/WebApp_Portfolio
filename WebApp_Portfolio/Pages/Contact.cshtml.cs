/*
 * Contact.cshtml.cs - Code-behind for the Contact page
 * 
 * NOW WITH DATABASE INTEGRATION!
 * When visitors submit the contact form:
 * 1. Data is validated (client-side and server-side)
 * 2. Message is saved to the database
 * 3. Success message is shown to the visitor
 * 
 * FUTURE ENHANCEMENTS:
 * - Add email notification (send you an email when someone contacts you)
 * - Add rate limiting (prevent spam submissions)
 * - Add CAPTCHA verification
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
        /*
         * DEPENDENCY INJECTION
         * 
         * The ContactService is "injected" via the constructor.
         * ASP.NET Core automatically provides the instance based on
         * the registration in Program.cs.
         */
        private readonly ContactService _contactService;
        private readonly ILogger<ContactModel> _logger;

        /*
         * CONSTRUCTOR
         * 
         * Parameters are automatically provided by ASP.NET Core's
         * dependency injection system.
         * 
         * ILogger is used to log events for debugging and monitoring.
         */
        public ContactModel(ContactService contactService, ILogger<ContactModel> logger)
        {
            _contactService = contactService;
            _logger = logger;
        }

        /*
         * PROPERTY BINDING IN RAZOR PAGES:
         * 
         * [BindProperty] tells Razor Pages to automatically populate this
         * property with form data when the form is submitted.
         * 
         * Without it, ContactForm would be null in OnPost().
         */
        [BindProperty]
        public ContactFormModel ContactForm { get; set; } = new();

        // Flag to show success message after form submission
        public bool ShowSuccessMessage { get; set; } = false;

        // Error message to display if something goes wrong
        public string? ErrorMessage { get; set; }

        /*
         * OnGet() - Runs when page is first loaded (HTTP GET)
         */
        public void OnGet()
        {
            // Nothing to do - form starts empty
        }

        /*
         * OnPostAsync() - Runs when form is submitted (HTTP POST)
         * 
         * ASYNC VERSION:
         * - Named OnPostAsync because it uses async/await for database calls
         * - Returns Task<IActionResult> instead of IActionResult
         * 
         * WORKFLOW:
         * 1. Validate the form data
         * 2. Create a ContactMessage from the form data
         * 3. Save to database via ContactService
         * 4. Show success message
         */
        public async Task<IActionResult> OnPostAsync()
        {
            // Check if the form data passes all validation rules
            if (!ModelState.IsValid)
            {
                // Return to page showing validation errors
                return Page();
            }

            try
            {
                /*
                 * CREATE THE DATABASE ENTITY
                 * 
                 * We convert the form model to a database entity.
                 * ContactFormModel is just for the form (with validation).
                 * ContactMessage is the actual database record.
                 */
                var message = new ContactMessage
                {
                    Name = ContactForm.Name,
                    Email = ContactForm.Email,
                    Message = ContactForm.Message,
                    SubmittedAt = DateTime.UtcNow,
                    IsRead = false,
                    IsReplied = false,
                    // Optional: Capture IP address for spam prevention
                    IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString()
                };

                // Save to database
                await _contactService.SubmitMessageAsync(message);

                // Log the submission for monitoring
                _logger.LogInformation(
                    "Contact form submitted by {Name} ({Email}) at {Time}",
                    message.Name,
                    message.Email,
                    message.SubmittedAt
                );

                /*
                 * FUTURE: Send email notification here
                 * 
                 * Example with an email service:
                 * await _emailService.SendAsync(
                 *     to: "your@email.com",
                 *     subject: $"New Contact: {message.Name}",
                 *     body: $"From: {message.Name} ({message.Email})\n\n{message.Message}"
                 * );
                 */

                // Show success message
                ShowSuccessMessage = true;

                // Clear the form for a fresh start
                ContactForm = new ContactFormModel();
                ModelState.Clear();
            }
            catch (Exception ex)
            {
                // Log the error for debugging
                _logger.LogError(ex, "Error saving contact message from {Email}", ContactForm.Email);

                // Show user-friendly error message
                ErrorMessage = "Sorry, there was a problem sending your message. Please try again later.";
            }

            return Page();
        }
    }

    /*
     * ContactFormModel - Represents the data from the contact form
     * 
     * WHY SEPARATE FROM ContactMessage?
     * - ContactFormModel is for the form (user input + validation)
     * - ContactMessage is the database entity (includes timestamps, status, etc.)
     * 
     * This separation follows the "DTO" (Data Transfer Object) pattern.
     * It keeps form concerns separate from database concerns.
     * 
     * DATA ANNOTATIONS:
     * These attributes define validation rules that work both:
     * - Server-side (in OnPost when ModelState.IsValid is checked)
     * - Client-side (via jQuery validation scripts)
     */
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
