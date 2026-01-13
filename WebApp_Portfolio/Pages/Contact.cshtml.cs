using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApp_Portfolio.Pages
{
    public class ContactModel : PageModel
    {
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

        /*
         * OnGet() - Runs when page is first loaded (HTTP GET)
         */
        public void OnGet()
        {
            // Nothing to do - form starts empty
        }

        /*
         * OnPost() - Runs when form is submitted (HTTP POST)
         * 
         * IActionResult return type allows us to:
         * - Return Page() to show the same page (with validation errors or success)
         * - Return RedirectToPage() to navigate somewhere else
         * 
         * FUTURE: Add email sending logic here using an email service
         */
        public IActionResult OnPost()
        {
            // Check if the form data passes all validation rules
            if (!ModelState.IsValid)
            {
                // Return to page showing validation errors
                return Page();
            }

            /*
             * PROCESS THE FORM DATA
             * 
             * Right now, we just show a success message.
             * Later, you could:
             * 1. Send an email to yourself
             * 2. Save to a database
             * 3. Use a service like SendGrid, Mailgun, etc.
             * 
             * Example email sending (future):
             * await _emailService.SendAsync(
             *     to: "your@email.com",
             *     subject: $"Portfolio Contact from {ContactForm.Name}",
             *     body: ContactForm.Message
             * );
             */

            // For now, just show success message
            ShowSuccessMessage = true;

            // Clear the form
            ContactForm = new ContactFormModel();
            ModelState.Clear();

            return Page();
        }
    }

    /*
     * ContactFormModel - Represents the data from the contact form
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
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter your email")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter a message")]
        [StringLength(2000, ErrorMessage = "Message cannot exceed 2000 characters")]
        public string Message { get; set; } = string.Empty;
    }
}
