using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using WebApp_Portfolio.Models;
using WebApp_Portfolio.Services;

namespace WebApp_Portfolio.Pages.Admin.Blog
{
    /// <summary>
    /// Admin Blog Edit - Form to edit an existing blog post.
    /// </summary>
    [Authorize(Roles = "Admin")]
    public class EditModel : PageModel
    {
        private readonly BlogService _blogService;
        private readonly ISecurityEventLogger _securityEventLogger;

        public EditModel(BlogService blogService, ISecurityEventLogger securityEventLogger)
        {
            _blogService = blogService;
            _securityEventLogger = securityEventLogger;
        }

        [BindProperty]
        public BlogPostInput Input { get; set; } = new();

        [TempData]
        public string? ErrorMessage { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var post = await _blogService.GetPostByIdAsync(id);
            if (post == null)
            {
                return RedirectToPage("/Admin/Blog/Index");
            }

            Input = new BlogPostInput
            {
                Id = post.Id,
                Title = post.Title,
                Slug = post.Slug,
                Excerpt = post.Excerpt,
                Content = post.Content,
                Author = post.Author,
                ImageUrl = post.ImageUrl,
                PublishedDate = post.PublishedDate,
                IsPublished = post.IsPublished
            };

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var post = await _blogService.GetPostByIdAsync(Input.Id);
            if (post == null)
            {
                ErrorMessage = "Blog post not found.";
                return RedirectToPage("/Admin/Blog/Index");
            }

            // Update the post properties
            post.Title = Input.Title;
            post.Slug = string.IsNullOrWhiteSpace(Input.Slug) 
                ? BlogPost.GenerateSlug(Input.Title) 
                : Input.Slug;
            post.Excerpt = Input.Excerpt;
            post.Content = Input.Content;
            post.Author = Input.Author;
            post.ImageUrl = Input.ImageUrl;
            post.PublishedDate = Input.PublishedDate;
            post.IsPublished = Input.IsPublished;

            try
            {
                await _blogService.UpdatePostAsync(post);
                await _securityEventLogger.LogAdminActionAsync(
                    SecurityEventType.AdminContentModified,
                    User.Identity?.Name ?? "Unknown",
                    $"Updated blog post: {post.Title}",
                    new Dictionary<string, string> { { "PostId", post.Id.ToString() }, { "Slug", post.Slug } });
                TempData["SuccessMessage"] = $"Blog post '{post.Title}' has been updated successfully.";
                return RedirectToPage("/Admin/Blog/Index");
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Failed to update post: {ex.Message}";
                return Page();
            }
        }

        /// <summary>
        /// Input model for editing a blog post.
        /// </summary>
        public class BlogPostInput
        {
            public int Id { get; set; }

            [Required(ErrorMessage = "Title is required")]
            [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
            public string Title { get; set; } = string.Empty;

            [StringLength(200, ErrorMessage = "Slug cannot exceed 200 characters")]
            public string? Slug { get; set; }

            [Required(ErrorMessage = "Excerpt is required")]
            [StringLength(500, ErrorMessage = "Excerpt cannot exceed 500 characters")]
            public string Excerpt { get; set; } = string.Empty;

            [Required(ErrorMessage = "Content is required")]
            public string Content { get; set; } = string.Empty;

            [Required]
            [StringLength(100)]
            public string Author { get; set; } = "Zayne Dockery";

            [StringLength(500)]
            public string? ImageUrl { get; set; }

            [Display(Name = "Publish Date")]
            public DateTime PublishedDate { get; set; } = DateTime.Now;

            [Display(Name = "Published")]
            public bool IsPublished { get; set; } = false;
        }
    }
}
