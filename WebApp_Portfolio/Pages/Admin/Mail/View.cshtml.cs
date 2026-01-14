using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApp_Portfolio.Models;
using WebApp_Portfolio.Services;

namespace WebApp_Portfolio.Pages.Admin.Mail
{
    /// <summary>
    /// Admin Mail View - View a single contact message in full.
    /// </summary>
    [Authorize(Roles = "Admin")]
    public class ViewModel : PageModel
    {
        private readonly ContactService _contactService;

        public ViewModel(ContactService contactService)
        {
            _contactService = contactService;
        }

        public ContactMessage? Message { get; set; }

        [TempData]
        public string? SuccessMessage { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Message = await _contactService.GetMessageByIdAsync(id);
            
            if (Message == null)
            {
                return RedirectToPage("/Admin/Mail/Index");
            }

            // Mark as read when viewed
            if (!Message.IsRead)
            {
                await _contactService.MarkAsReadAsync(id);
                Message.IsRead = true;
            }

            return Page();
        }

        public async Task<IActionResult> OnPostToggleImportantAsync(int id)
        {
            var message = await _contactService.GetMessageByIdAsync(id);
            if (message != null)
            {
                await _contactService.MarkAsImportantAsync(id, !message.IsImportant);
            }
            return RedirectToPage(new { id });
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            await _contactService.DeleteMessageAsync(id);
            TempData["SuccessMessage"] = "Message deleted.";
            return RedirectToPage("/Admin/Mail/Index");
        }
    }
}
