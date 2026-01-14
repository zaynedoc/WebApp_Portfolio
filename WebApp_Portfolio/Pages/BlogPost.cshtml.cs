/*
 * BlogPost.cshtml.cs - Code-behind for individual blog post pages
 * 
 * Uses a URL slug instead of an ID for SEO-friendly URLs.
 * Example: /BlogPost/getting-started-with-razor-pages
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

        public BlogPostModel(BlogService blogService)
        {
            _blogService = blogService;
        }

        public BlogPost? Post { get; set; }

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

            return Page();
        }
    }
}