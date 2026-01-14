/*
 * BlogService.cs - Service class for BlogPost data access
 * 
 * Handles all database operations for blog posts including
 * fetching published posts, CRUD operations, and slug management.
 */

using Microsoft.EntityFrameworkCore;
using WebApp_Portfolio.Data;
using WebApp_Portfolio.Models;

namespace WebApp_Portfolio.Services
{
    public class BlogService
    {
        private readonly ApplicationDbContext _context;

        public BlogService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<BlogPost>> GetPublishedPostsAsync()
        {
            return await _context.BlogPosts
                .Where(p => p.IsPublished)
                .Where(p => p.PublishedDate <= DateTime.UtcNow)
                .OrderByDescending(p => p.PublishedDate)
                .ToListAsync();
        }

        public async Task<List<BlogPost>> GetRecentPostsAsync(int count = 3)
        {
            return await _context.BlogPosts
                .Where(p => p.IsPublished)
                .Where(p => p.PublishedDate <= DateTime.UtcNow)
                .OrderByDescending(p => p.PublishedDate)
                .Take(count)
                .ToListAsync();
        }

        public async Task<BlogPost?> GetPostBySlugAsync(string slug)
        {
            return await _context.BlogPosts
                .Where(p => p.IsPublished)
                .Where(p => p.PublishedDate <= DateTime.UtcNow)
                .FirstOrDefaultAsync(p => p.Slug == slug);
        }

        public async Task<BlogPost?> GetPostByIdAsync(int id)
        {
            return await _context.BlogPosts.FindAsync(id);
        }

        public async Task<List<BlogPost>> GetAllPostsAsync()
        {
            return await _context.BlogPosts
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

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

        public async Task<int> GetPublishedCountAsync()
        {
            return await _context.BlogPosts
                .CountAsync(p => p.IsPublished && p.PublishedDate <= DateTime.UtcNow);
        }

        public async Task<BlogPost> CreatePostAsync(BlogPost post)
        {
            if (string.IsNullOrEmpty(post.Slug))
            {
                post.Slug = BlogPost.GenerateSlug(post.Title);
            }

            post.Slug = await EnsureUniqueSlugAsync(post.Slug);
            post.CreatedAt = DateTime.UtcNow;

            _context.BlogPosts.Add(post);
            await _context.SaveChangesAsync();

            return post;
        }

        public async Task UpdatePostAsync(BlogPost post)
        {
            post.UpdatedAt = DateTime.UtcNow;
            _context.BlogPosts.Update(post);
            await _context.SaveChangesAsync();
        }

        public async Task DeletePostAsync(int id)
        {
            var post = await _context.BlogPosts.FindAsync(id);
            if (post != null)
            {
                _context.BlogPosts.Remove(post);
                await _context.SaveChangesAsync();
            }
        }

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