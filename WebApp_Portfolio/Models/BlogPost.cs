/*
 * BlogPost.cs - Model class representing a blog post
 * 
 * Each blog post has a unique "slug" (URL-friendly version of the title).
 * Posts can be drafts (IsPublished=false) or published (IsPublished=true).
 */

using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace WebApp_Portfolio.Models
{
    public class BlogPost
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string Slug { get; set; } = string.Empty;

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

        public DateTime PublishedDate { get; set; } = DateTime.UtcNow;

        public bool IsPublished { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        public static string GenerateSlug(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                return string.Empty;

            string slug = title.ToLowerInvariant();
            slug = slug.Replace(" ", "-");
            slug = Regex.Replace(slug, @"[^a-z0-9\-]", "");
            slug = Regex.Replace(slug, @"-+", "-");
            slug = slug.Trim('-');

            return slug;
        }

        public string GetFormattedDate()
        {
            return PublishedDate.ToString("MMMM d, yyyy");
        }

        public string GetReadingTime()
        {
            if (string.IsNullOrWhiteSpace(Content))
                return "1 min read";

            string textOnly = Regex.Replace(Content, "<[^>]+>", " ");
            
            int wordCount = textOnly.Split(new[] { ' ', '\n', '\r', '\t' }, 
                StringSplitOptions.RemoveEmptyEntries).Length;

            int minutes = Math.Max(1, (int)Math.Ceiling(wordCount / 200.0));

            return $"{minutes} min read";
        }

        public bool IsVisible => IsPublished && PublishedDate <= DateTime.UtcNow;
    }
}