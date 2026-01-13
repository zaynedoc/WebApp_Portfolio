/*
 * BlogPost.cs - Model class representing a blog post
 * 
 * BLOG FUNCTIONALITY OVERVIEW:
 * - Each blog post has a unique "slug" (URL-friendly version of the title)
 * - Posts can be drafts (IsPublished=false) or published (IsPublished=true)
 * - Posts are sorted by PublishedDate (newest first)
 * 
 * SLUG EXAMPLE:
 * Title: "Getting Started with Razor Pages"
 * Slug:  "getting-started-with-razor-pages"
 * URL:   /Blog/getting-started-with-razor-pages
 */

using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace WebApp_Portfolio.Models
{
    public class BlogPost
    {
        /*
         * PRIMARY KEY
         * Auto-incrementing ID for the blog post.
         */
        public int Id { get; set; }

        /*
         * TITLE - The headline of the blog post
         * 
         * Displayed at the top of the blog post and in listings.
         */
        [Required(ErrorMessage = "Title is required")]
        [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
        public string Title { get; set; } = string.Empty;

        /*
         * SLUG - URL-friendly version of the title
         * 
         * IMPORTANT: This must be unique! (configured in ApplicationDbContext)
         * 
         * Used in URLs like: /Blog/getting-started-with-razor-pages
         * Generated automatically from the title using GenerateSlug().
         * 
         * WHY USE SLUGS?
         * - SEO friendly (search engines prefer readable URLs)
         * - Human readable (users can understand the URL)
         * - Stable (even if title changes slightly, slug can stay the same)
         */
        [Required]
        [StringLength(200)]
        public string Slug { get; set; } = string.Empty;

        /*
         * EXCERPT - Short summary for listings and previews
         * 
         * Displayed on the Blog listing page and in "Recent Posts" sections.
         * Should be 1-2 sentences that hook the reader.
         */
        [Required(ErrorMessage = "Excerpt is required")]
        [StringLength(500, ErrorMessage = "Excerpt cannot exceed 500 characters")]
        public string Excerpt { get; set; } = string.Empty;

        /*
         * CONTENT - The full blog post content
         * 
         * Can contain HTML for formatting (bold, lists, code blocks, etc.)
         * No StringLength limit - uses NVARCHAR(MAX) in database.
         * 
         * TIP: Consider using a Markdown editor and converting to HTML,
         * or use a rich text editor like TinyMCE or CKEditor.
         */
        [Required(ErrorMessage = "Content is required")]
        public string Content { get; set; } = string.Empty;

        /*
         * AUTHOR - Who wrote the post
         * 
         * For a personal portfolio, this will usually be you.
         * Defaults to your name but can be overridden.
         */
        [Required]
        [StringLength(100)]
        public string Author { get; set; } = "Zayne Dockery";

        /*
         * IMAGE URL - Featured image for the blog post
         * 
         * Optional - displayed at the top of the post and in previews.
         * Can be a local path (~/images/blog/...) or external URL.
         */
        [StringLength(500)]
        public string? ImageUrl { get; set; }

        /*
         * PUBLISHED DATE - When the post was/will be published
         * 
         * Used for:
         * - Sorting posts (newest first)
         * - Displaying "Published on January 15, 2025"
         * - Scheduling future posts (post appears when date is reached)
         */
        public DateTime PublishedDate { get; set; } = DateTime.UtcNow;

        /*
         * IS PUBLISHED - Controls visibility
         * 
         * true = Visible to all visitors
         * false = Draft, only visible in admin/preview
         * 
         * Workflow: Create draft ? Write content ? Set IsPublished=true
         */
        public bool IsPublished { get; set; } = false;

        /*
         * TIMESTAMPS - Track when records are created and updated
         * 
         * CreatedAt: When the post was first saved to the database
         * UpdatedAt: When the post was last modified (nullable for never-updated posts)
         * 
         * Useful for admin purposes and "Last updated" displays.
         */
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        /*
         * HELPER METHODS
         * These computed properties help with display and processing.
         */

        /// <summary>
        /// Generates a URL-friendly slug from the title.
        /// 
        /// Example: "Getting Started with Razor Pages!" ? "getting-started-with-razor-pages"
        /// 
        /// How it works:
        /// 1. Convert to lowercase
        /// 2. Replace spaces with hyphens
        /// 3. Remove special characters (only keep letters, numbers, hyphens)
        /// 4. Remove duplicate hyphens
        /// 5. Trim hyphens from start and end
        /// </summary>
        public static string GenerateSlug(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                return string.Empty;

            // Convert to lowercase
            string slug = title.ToLowerInvariant();

            // Replace spaces with hyphens
            slug = slug.Replace(" ", "-");

            // Remove invalid characters (keep only letters, numbers, hyphens)
            slug = Regex.Replace(slug, @"[^a-z0-9\-]", "");

            // Replace multiple hyphens with single hyphen
            slug = Regex.Replace(slug, @"-+", "-");

            // Trim hyphens from start and end
            slug = slug.Trim('-');

            return slug;
        }

        /// <summary>
        /// Formats the published date for display.
        /// Example: "January 15, 2025"
        /// </summary>
        public string GetFormattedDate()
        {
            return PublishedDate.ToString("MMMM d, yyyy");
        }

        /// <summary>
        /// Estimates reading time based on word count.
        /// Assumes average reading speed of 200 words per minute.
        /// 
        /// Example: "5 min read"
        /// </summary>
        public string GetReadingTime()
        {
            if (string.IsNullOrWhiteSpace(Content))
                return "1 min read";

            // Strip HTML tags for accurate word count
            string textOnly = Regex.Replace(Content, "<[^>]+>", " ");
            
            // Count words (split by whitespace)
            int wordCount = textOnly.Split(new[] { ' ', '\n', '\r', '\t' }, 
                StringSplitOptions.RemoveEmptyEntries).Length;

            // Calculate minutes (200 words per minute average)
            int minutes = Math.Max(1, (int)Math.Ceiling(wordCount / 200.0));

            return $"{minutes} min read";
        }

        /// <summary>
        /// Checks if the post should be visible to visitors.
        /// A post is visible if it's published AND the publish date has passed.
        /// </summary>
        public bool IsVisible => IsPublished && PublishedDate <= DateTime.UtcNow;
    }
}
