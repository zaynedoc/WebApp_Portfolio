/*
 * BlogPost.cshtml.cs - Code-behind for individual blog post pages
 * 
 * URL ROUTING:
 * This page uses a "slug" in the URL instead of an ID.
 * Example: /BlogPost/getting-started-with-razor-pages
 * 
 * WHY USE SLUGS?
 * - SEO friendly (search engines prefer readable URLs)
 * - Human readable (users can understand what the page is about)
 * - Shareable (looks better when sharing links)
 * 
 * The slug is defined in the @page directive in the .cshtml file:
 * @page "/BlogPost/{slug}"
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

        /*
         * POST PROPERTY
         * 
         * Holds the blog post data loaded from the database.
         * Accessed in the Razor view as Model.Post
         * 
         * The ? makes it nullable - important because the post might not exist.
         */
        public BlogPost? Post { get; set; }

        /*
         * OnGetAsync - Runs when the page is requested
         * 
         * PARAMETERS:
         * - slug: Comes from the URL route (e.g., "getting-started-with-razor-pages")
         * 
         * RETURNS:
         * - PageResult: Show the page if post is found
         * - NotFoundResult: Return 404 if post doesn't exist
         */
        public async Task<IActionResult> OnGetAsync(string slug)
        {
            // Validate the slug parameter
            if (string.IsNullOrWhiteSpace(slug))
            {
                return NotFound();
            }

            // Load the post from the database using the slug
            Post = await _blogService.GetPostBySlugAsync(slug);

            // If post not found (null), return 404 page
            if (Post == null)
            {
                return NotFound();
            }

            // Post found - render the page
            return Page();
        }
    }
}
