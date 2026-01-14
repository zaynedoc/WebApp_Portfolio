using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApp_Portfolio.Models;
using WebApp_Portfolio.Services;

namespace WebApp_Portfolio.Pages.Admin.Blog
{
    /// <summary>
    /// Admin Blog List - Displays all blog posts (including drafts) with management options.
    /// </summary>
    [Authorize(Roles = "Admin")]
    public class IndexModel : PageModel
    {
        private readonly BlogService _blogService;

        public IndexModel(BlogService blogService)
        {
            _blogService = blogService;
        }

        public List<BlogPost> BlogPosts { get; set; } = new();
        
        [TempData]
        public string? SuccessMessage { get; set; }
        
        [TempData]
        public string? ErrorMessage { get; set; }

        public async Task OnGetAsync()
        {
            BlogPosts = await _blogService.GetAllPostsAsync();
        }

        /// <summary>
        /// Toggle the published status of a blog post.
        /// </summary>
        public async Task<IActionResult> OnPostTogglePublishAsync(int id)
        {
            var post = await _blogService.GetPostByIdAsync(id);
            if (post == null)
            {
                ErrorMessage = "Blog post not found.";
                return RedirectToPage();
            }

            if (post.IsPublished)
            {
                await _blogService.UnpublishPostAsync(id);
                SuccessMessage = $"'{post.Title}' has been unpublished.";
            }
            else
            {
                await _blogService.PublishPostAsync(id);
                SuccessMessage = $"'{post.Title}' has been published.";
            }

            return RedirectToPage();
        }
    }
}