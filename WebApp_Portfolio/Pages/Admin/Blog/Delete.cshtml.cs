using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApp_Portfolio.Models;
using WebApp_Portfolio.Services;

namespace WebApp_Portfolio.Pages.Admin.Blog
{
    /// <summary>
    /// Admin Blog Delete - Confirmation page for deleting a blog post.
    /// </summary>
    [Authorize(Roles = "Admin")]
    public class DeleteModel : PageModel
    {
        private readonly BlogService _blogService;
        private readonly ISecurityEventLogger _securityEventLogger;

        public DeleteModel(BlogService blogService, ISecurityEventLogger securityEventLogger)
        {
            _blogService = blogService;
            _securityEventLogger = securityEventLogger;
        }

        public BlogPost? BlogPost { get; set; }

        [TempData]
        public string? ErrorMessage { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            BlogPost = await _blogService.GetPostByIdAsync(id);
            if (BlogPost == null)
            {
                TempData["ErrorMessage"] = "Blog post not found.";
                return RedirectToPage("/Admin/Blog/Index");
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var post = await _blogService.GetPostByIdAsync(id);
            if (post == null)
            {
                TempData["ErrorMessage"] = "Blog post not found.";
                return RedirectToPage("/Admin/Blog/Index");
            }

            string postTitle = post.Title;

            try
            {
                await _blogService.DeletePostAsync(id);
                await _securityEventLogger.LogAdminActionAsync(
                    SecurityEventType.AdminContentDeleted,
                    User.Identity?.Name ?? "Unknown",
                    $"Deleted blog post: {postTitle}",
                    new Dictionary<string, string> { { "PostId", id.ToString() } });
                TempData["SuccessMessage"] = $"Blog post '{postTitle}' has been deleted.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Failed to delete post: {ex.Message}";
            }

            return RedirectToPage("/Admin/Blog/Index");
        }
    }
}
