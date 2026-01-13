/*
 * Blog.cshtml.cs - Code-behind for the Blog page
 * 
 * NOW WITH DATABASE INTEGRATION!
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

        // Constructor - receives BlogService from dependency injection
        public BlogModel(BlogService blogService)
        {
            _blogService = blogService;
        }

        // Property to hold the list of posts - accessible in Razor view as Model.Posts
        public List<BlogPost> Posts { get; set; } = new();

        /*
         * OnGetAsync() - Runs when the Blog page is requested
         * Loads all published posts from the database, sorted by date (newest first)
         */
        public async Task OnGetAsync()
        {
            Posts = await _blogService.GetPublishedPostsAsync();
        }
    }
}
