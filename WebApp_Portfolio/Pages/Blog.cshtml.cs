using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApp_Portfolio.Pages
{
    public class BlogModel : PageModel
    {
        /*
         * OnGet() - Runs when the Blog page is requested
         * 
         * FUTURE DATABASE INTEGRATION:
         * 
         * 1. Create a BlogPost model:
         *    public class BlogPost
         *    {
         *        public int Id { get; set; }
         *        public string Title { get; set; }
         *        public string Content { get; set; }
         *        public string Excerpt { get; set; }
         *        public DateTime PublishedDate { get; set; }
         *        public string ImageUrl { get; set; }
         *        public string Slug { get; set; }  // URL-friendly title
         *    }
         * 
         * 2. Add to DbContext:
         *    public DbSet<BlogPost> BlogPosts { get; set; }
         * 
         * 3. Load posts:
         *    public List<BlogPost> Posts { get; set; }
         *    
         *    public void OnGet()
         *    {
         *        Posts = _context.BlogPosts
         *            .OrderByDescending(p => p.PublishedDate)
         *            .ToList();
         *    }
         */
        public void OnGet()
        {
        }
    }
}
