/*
 * Blog.cshtml.cs - Code-behind for the Blog page
 * 
 * Loads published blog posts from the database, sorted by date (newest first).
 */

using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApp_Portfolio.Models;
using WebApp_Portfolio.Services;

namespace WebApp_Portfolio.Pages
{
    public class BlogModel : PageModel
    {
        private readonly BlogService _blogService;

        public BlogModel(BlogService blogService)
        {
            _blogService = blogService;
        }

        public List<BlogPost> Posts { get; set; } = new();

        public async Task OnGetAsync()
        {
            Posts = await _blogService.GetPublishedPostsAsync();
        }
    }
}