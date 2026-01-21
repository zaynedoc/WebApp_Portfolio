/*
 * BlogPost.cshtml.cs - Code-behind for individual blog post pages
 * 
 * Uses a URL slug instead of an ID for SEO-friendly URLs.
 * Example: /BlogPost/getting-started-with-razor-pages
 * 
 * Supports Markdown content which is converted to HTML for rendering.
 */

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApp_Portfolio.Models;
using WebApp_Portfolio.Services;

namespace WebApp_Portfolio.Pages
{
    public class BlogPostModel : PageModel
    {
        private readonly BlogService _blogService;
        private readonly MarkdownService _markdownService;

        public BlogPostModel(BlogService blogService, MarkdownService markdownService)
        {
            _blogService = blogService;
            _markdownService = markdownService;
        }

        public BlogPost? Post { get; set; }
        
        /// <summary>
        /// The blog post content converted from Markdown to HTML
        /// </summary>
        public string HtmlContent { get; set; } = string.Empty;

        public async Task<IActionResult> OnGetAsync(string slug)
        {
            if (string.IsNullOrWhiteSpace(slug))
            {
                return NotFound();
            }

            Post = await _blogService.GetPostBySlugAsync(slug);

            if (Post == null)
            {
                return NotFound();
            }

            // Convert Markdown content to HTML
            HtmlContent = _markdownService.ConvertToHtml(Post.Content);

            return Page();
        }
    }
}