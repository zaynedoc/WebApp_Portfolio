using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using WebApp_Portfolio.Models;
using WebApp_Portfolio.Services;

namespace WebApp_Portfolio.Pages.Admin.Blog
{
    /// <summary>
    /// Admin Blog Create - Form to create a new blog post.
    /// </summary>
    [Authorize(Roles = "Admin")]
    public class CreateModel : PageModel
    {
        private readonly BlogService _blogService;
        private readonly ISecurityEventLogger _securityEventLogger;

        public CreateModel(BlogService blogService, ISecurityEventLogger securityEventLogger)
        {
            _blogService = blogService;
            _securityEventLogger = securityEventLogger;
        }

        [BindProperty]
        public BlogPostInput Input { get; set; } = new();

        [TempData]
        public string? ErrorMessage { get; set; }

        public void OnGet()
        {
            // Initialize with defaults
            Input = new BlogPostInput
            {
                Author = "Zayne Dockery",
                PublishedDate = DateTime.Now
            };
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var post = new BlogPost
            {
                Title = Input.Title,
                Slug = string.IsNullOrWhiteSpace(Input.Slug) 
                    ? BlogPost.GenerateSlug(Input.Title) 
                    : Input.Slug,
                Excerpt = Input.Excerpt,
                Content = Input.Content,
                Author = Input.Author,
                ImageUrl = Input.ImageUrl,
                PublishedDate = Input.PublishedDate,
                IsPublished = Input.IsPublished
            };

            try
            {
                await _blogService.CreatePostAsync(post);
                await _securityEventLogger.LogAdminActionAsync(
                    SecurityEventType.AdminContentCreated,
                    User.Identity?.Name ?? "Unknown",
                    $"Created blog post: {post.Title}",
                    new Dictionary<string, string> { { "PostId", post.Id.ToString() }, { "Slug", post.Slug } });
                TempData["SuccessMessage"] = $"Blog post '{post.Title}' has been created successfully.";
                return RedirectToPage("/Admin/Blog/Index");
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Failed to create post: {ex.Message}";
                return Page();
            }
        }

        /// <summary>
        /// Input model for creating a blog post.
        /// Separate from the entity to control what can be bound from the form.
        /// </summary>
        public class BlogPostInput
        {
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

            [Display(Name = "Publish immediately")]
            public bool IsPublished { get; set; } = false;
        }
    }
}