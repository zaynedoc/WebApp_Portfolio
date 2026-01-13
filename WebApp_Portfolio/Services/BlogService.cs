/*
 * BlogService.cs - Service class for BlogPost data access
 * 
 * PURPOSE:
 * Handles all database operations for blog posts.
 * Keeps the PageModel classes clean by centralizing data access logic.
 * 
 * KEY FEATURES:
 * - Get published posts (sorted by date, newest first)
 * - Get single post by slug (for individual blog pages)
 * - Search posts by title/content
 * - CRUD operations for admin functionality
 * 
 * DEPENDENCY INJECTION:
 * This service is registered in Program.cs:
 *   builder.Services.AddScoped<BlogService>();
 * 
 * Then injected into pages/controllers via constructor:
 *   public BlogModel(BlogService blogService) { ... }
 */

using Microsoft.EntityFrameworkCore;
using WebApp_Portfolio.Data;
using WebApp_Portfolio.Models;

namespace WebApp_Portfolio.Services
{
    public class BlogService
    {
        /*
         * DATABASE CONTEXT
         * 
         * The _context is our connection to the database.
         * It's injected by ASP.NET Core's dependency injection system.
         * The 'readonly' keyword ensures it can only be set in the constructor.
         */
        private readonly ApplicationDbContext _context;

        /*
         * CONSTRUCTOR
         * 
         * When ASP.NET Core creates this service, it automatically
         * provides the ApplicationDbContext instance.
         */
        public BlogService(ApplicationDbContext context)
        {
            _context = context;
        }

        /*
         * ========================================
         * PUBLIC READ METHODS
         * These are used by the Blog pages
         * ========================================
         */

        /// <summary>
        /// Gets all published blog posts, sorted by date (newest first).
        /// 
        /// Used by: Blog.cshtml (the main blog listing page)
        /// 
        /// LINQ EXPLANATION:
        /// - Where(p => p.IsPublished) - Only get published posts
        /// - Where(p => p.PublishedDate <= DateTime.UtcNow) - Don't show future posts
        /// - OrderByDescending - Newest posts appear first
        /// - ToListAsync - Execute query and return results
        /// </summary>
        public async Task<List<BlogPost>> GetPublishedPostsAsync()
        {
            return await _context.BlogPosts
                .Where(p => p.IsPublished)                        // Only published
                .Where(p => p.PublishedDate <= DateTime.UtcNow)   // Not future-dated
                .OrderByDescending(p => p.PublishedDate)          // Newest first
                .ToListAsync();
        }

        /// <summary>
        /// Gets recent blog posts for home page display.
        /// 
        /// Used by: Index.cshtml (home page "Latest Posts" section)
        /// 
        /// Parameters:
        /// - count: How many posts to return (default: 3)
        /// </summary>
        public async Task<List<BlogPost>> GetRecentPostsAsync(int count = 3)
        {
            return await _context.BlogPosts
                .Where(p => p.IsPublished)
                .Where(p => p.PublishedDate <= DateTime.UtcNow)
                .OrderByDescending(p => p.PublishedDate)
                .Take(count)                                      // Limit results
                .ToListAsync();
        }

        /// <summary>
        /// Gets a single blog post by its slug (URL-friendly name).
        /// 
        /// Used by: Blog/{slug} (individual blog post page)
        /// 
        /// Returns null if not found or not published.
        /// 
        /// WHY USE SLUG?
        /// - SEO friendly URLs: /blog/getting-started-with-razor-pages
        /// - More readable than /blog/1 or /blog?id=1
        /// </summary>
        public async Task<BlogPost?> GetPostBySlugAsync(string slug)
        {
            return await _context.BlogPosts
                .Where(p => p.IsPublished)
                .Where(p => p.PublishedDate <= DateTime.UtcNow)
                .FirstOrDefaultAsync(p => p.Slug == slug);
        }

        /// <summary>
        /// Gets a post by ID (for admin editing).
        /// This returns unpublished posts too (admin needs to edit drafts).
        /// </summary>
        public async Task<BlogPost?> GetPostByIdAsync(int id)
        {
            return await _context.BlogPosts.FindAsync(id);
        }

        /// <summary>
        /// Gets all posts including drafts (for admin panel).
        /// Sorted by creation date to see newest entries first.
        /// </summary>
        public async Task<List<BlogPost>> GetAllPostsAsync()
        {
            return await _context.BlogPosts
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        /// <summary>
        /// Searches posts by title or content.
        /// Case-insensitive search.
        /// </summary>
        public async Task<List<BlogPost>> SearchPostsAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return new List<BlogPost>();

            string term = searchTerm.ToLower();

            return await _context.BlogPosts
                .Where(p => p.IsPublished)
                .Where(p => p.PublishedDate <= DateTime.UtcNow)
                .Where(p => p.Title.ToLower().Contains(term) ||
                           p.Content.ToLower().Contains(term) ||
                           p.Excerpt.ToLower().Contains(term))
                .OrderByDescending(p => p.PublishedDate)
                .ToListAsync();
        }

        /// <summary>
        /// Gets the total count of published posts.
        /// Useful for pagination or displaying "X posts published".
        /// </summary>
        public async Task<int> GetPublishedCountAsync()
        {
            return await _context.BlogPosts
                .CountAsync(p => p.IsPublished && p.PublishedDate <= DateTime.UtcNow);
        }

        /*
         * ========================================
         * WRITE METHODS (CRUD)
         * These are for admin functionality
         * ========================================
         */

        /// <summary>
        /// Creates a new blog post.
        /// Automatically generates slug from title if not provided.
        /// </summary>
        public async Task<BlogPost> CreatePostAsync(BlogPost post)
        {
            // Generate slug if not provided
            if (string.IsNullOrEmpty(post.Slug))
            {
                post.Slug = BlogPost.GenerateSlug(post.Title);
            }

            // Ensure slug is unique
            post.Slug = await EnsureUniqueSlugAsync(post.Slug);

            // Set timestamps
            post.CreatedAt = DateTime.UtcNow;

            _context.BlogPosts.Add(post);
            await _context.SaveChangesAsync();

            return post;
        }

        /// <summary>
        /// Updates an existing blog post.
        /// </summary>
        public async Task UpdatePostAsync(BlogPost post)
        {
            post.UpdatedAt = DateTime.UtcNow;
            _context.BlogPosts.Update(post);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Deletes a blog post by ID.
        /// </summary>
        public async Task DeletePostAsync(int id)
        {
            var post = await _context.BlogPosts.FindAsync(id);
            if (post != null)
            {
                _context.BlogPosts.Remove(post);
                await _context.SaveChangesAsync();
            }
        }

        /// <summary>
        /// Publishes a draft post (sets IsPublished to true).
        /// </summary>
        public async Task PublishPostAsync(int id)
        {
            var post = await _context.BlogPosts.FindAsync(id);
            if (post != null)
            {
                post.IsPublished = true;
                post.PublishedDate = DateTime.UtcNow;
                post.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }

        /// <summary>
        /// Unpublishes a post (sets IsPublished to false).
        /// </summary>
        public async Task UnpublishPostAsync(int id)
        {
            var post = await _context.BlogPosts.FindAsync(id);
            if (post != null)
            {
                post.IsPublished = false;
                post.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }

        /*
         * ========================================
         * HELPER METHODS
         * Private methods used internally
         * ========================================
         */

        /// <summary>
        /// Ensures a slug is unique by appending a number if needed.
        /// 
        /// Example:
        /// - "my-post" exists ? returns "my-post-2"
        /// - "my-post-2" exists ? returns "my-post-3"
        /// </summary>
        private async Task<string> EnsureUniqueSlugAsync(string slug, int? excludeId = null)
        {
            string originalSlug = slug;
            int counter = 2;

            while (await SlugExistsAsync(slug, excludeId))
            {
                slug = $"{originalSlug}-{counter}";
                counter++;
            }

            return slug;
        }

        /// <summary>
        /// Checks if a slug already exists in the database.
        /// </summary>
        private async Task<bool> SlugExistsAsync(string slug, int? excludeId = null)
        {
            var query = _context.BlogPosts.Where(p => p.Slug == slug);

            if (excludeId.HasValue)
            {
                query = query.Where(p => p.Id != excludeId.Value);
            }

            return await query.AnyAsync();
        }
    }
}
