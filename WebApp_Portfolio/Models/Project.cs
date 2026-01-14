/*
 * Project.cs - Model class representing a portfolio project
 * 
 * Each property becomes a column in the database table.
 * Data annotations define validation rules and database constraints.
 */

using System.ComponentModel.DataAnnotations;

namespace WebApp_Portfolio.Models
{
    public class Project
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Project title is required")]
        [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required")]
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string Description { get; set; } = string.Empty;

        [StringLength(500)]
        public string? ImageUrl { get; set; }

        public int Year { get; set; }

        public int? EndYear { get; set; }

        [StringLength(500)]
        public string? Tags { get; set; }

        [StringLength(500)]
        [Url(ErrorMessage = "Please enter a valid URL")]
        public string? GitHubUrl { get; set; }

        [StringLength(500)]
        [Url(ErrorMessage = "Please enter a valid URL")]
        public string? LiveUrl { get; set; }

        public bool IsPublished { get; set; } = true;

        public int DisplayOrder { get; set; } = 0;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public List<string> GetTagsList()
        {
            if (string.IsNullOrWhiteSpace(Tags))
                return new List<string>();

            return Tags.Split(',', StringSplitOptions.RemoveEmptyEntries)
                       .Select(t => t.Trim())
                       .ToList();
        }

        public string GetYearDisplay()
        {
            if (EndYear == null)
                return $"{Year} - Present";

            if (EndYear == Year)
                return Year.ToString();

            return $"{Year} - {EndYear}";
        }

        public bool HasLinks => !string.IsNullOrEmpty(GitHubUrl) || !string.IsNullOrEmpty(LiveUrl);
    }
}