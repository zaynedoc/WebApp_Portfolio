/*
 * Project.cs - Model class representing a portfolio project
 * 
 * WHAT IS A MODEL?
 * A model is a C# class that represents data in your application.
 * Entity Framework Core uses this class to:
 * - Create the database table structure
 * - Map database rows to C# objects
 * - Generate SQL queries automatically
 * 
 * Each property becomes a column in the database table.
 * The [Required] and [StringLength] attributes define validation rules
 * AND database constraints (NOT NULL, VARCHAR(200), etc.)
 */

using System.ComponentModel.DataAnnotations;

namespace WebApp_Portfolio.Models
{
    public class Project
    {
        /*
         * PRIMARY KEY
         * 
         * By convention, EF Core treats a property named "Id" as the primary key.
         * It will auto-increment (IDENTITY) in SQL Server.
         */
        public int Id { get; set; }

        /*
         * PROJECT TITLE
         * 
         * [Required] - Cannot be null, creates NOT NULL constraint in database
         * [StringLength(200)] - Maximum 200 characters, creates NVARCHAR(200)
         * 
         * The ErrorMessage is shown to users during validation.
         */
        [Required(ErrorMessage = "Project title is required")]
        [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
        public string Title { get; set; } = string.Empty;

        /*
         * DESCRIPTION
         * 
         * A brief description of the project.
         * Displayed on the project cards in the Projects page.
         */
        [Required(ErrorMessage = "Description is required")]
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string Description { get; set; } = string.Empty;

        /*
         * IMAGE URL
         * 
         * Path to the project's image/screenshot.
         * Can be:
         * - Relative path: ~/images/project1.png
         * - External URL: https://example.com/image.png
         * 
         * The ? makes this nullable (optional).
         */
        [StringLength(500)]
        public string? ImageUrl { get; set; }

        /*
         * YEAR - When the project was started
         * 
         * Used for sorting projects (newest first) and displaying
         * the year range on project cards.
         */
        public int Year { get; set; }

        /*
         * END YEAR - When the project was completed
         * 
         * Nullable (int?) because:
         * - null = "Ongoing" or "Present"
         * - Has value = Project was completed that year
         * 
         * Used in the GetYearDisplay() helper below.
         */
        public int? EndYear { get; set; }

        /*
         * TAGS - Comma-separated list of technologies used
         * 
         * Example: "C#,ASP.NET Core,SQL,JavaScript"
         * 
         * Stored as a single string for simplicity.
         * The GetTagsList() helper splits it for display.
         */
        [StringLength(500)]
        public string? Tags { get; set; }

        /*
         * GITHUB URL - Link to the project's source code
         * 
         * Optional - not all projects may be open source.
         */
        [StringLength(500)]
        [Url(ErrorMessage = "Please enter a valid URL")]
        public string? GitHubUrl { get; set; }

        /*
         * LIVE URL - Link to the deployed/live project
         * 
         * Optional - for projects that have a live demo.
         */
        [StringLength(500)]
        [Url(ErrorMessage = "Please enter a valid URL")]
        public string? LiveUrl { get; set; }

        /*
         * IS PUBLISHED - Controls visibility on the website
         * 
         * true = Visible on the website (also used for "featured" projects on home page)
         * false = Draft, not shown to visitors
         * 
         * Useful for preparing projects before making them public.
         */
        public bool IsPublished { get; set; } = true;

        /*
         * DISPLAY ORDER - Controls ordering within the same year
         * 
         * Lower numbers appear first.
         * Useful when you have multiple projects from the same year.
         * Also used to determine which projects appear on the home page (lower = featured)
         */
        public int DisplayOrder { get; set; } = 0;

        /*
         * CREATED AT - When this record was added to the database
         * 
         * Automatically set by the service when creating a project.
         * Useful for admin purposes and data tracking.
         */
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /*
         * HELPER METHODS - Make it easier to work with the data in Razor views
         * 
         * These are not stored in the database - they're computed properties
         * that help format data for display.
         */

        /// <summary>
        /// Splits the comma-separated Tags string into a list for display.
        /// Example: "C#,SQL,JavaScript" becomes ["C#", "SQL", "JavaScript"]
        /// </summary>
        public List<string> GetTagsList()
        {
            if (string.IsNullOrWhiteSpace(Tags))
                return new List<string>();

            return Tags.Split(',', StringSplitOptions.RemoveEmptyEntries)
                       .Select(t => t.Trim())
                       .ToList();
        }

        /// <summary>
        /// Returns a formatted year range for display.
        /// Examples:
        /// - Year=2024, EndYear=null ? "2024 - Present"
        /// - Year=2023, EndYear=2024 ? "2023 - 2024"
        /// - Year=2024, EndYear=2024 ? "2024"
        /// </summary>
        public string GetYearDisplay()
        {
            if (EndYear == null)
                return $"{Year} - Present";

            if (EndYear == Year)
                return Year.ToString();

            return $"{Year} - {EndYear}";
        }

        /// <summary>
        /// Checks if the project has any external links (GitHub or Live).
        /// Useful for conditionally showing a "Links" section.
        /// </summary>
        public bool HasLinks => !string.IsNullOrEmpty(GitHubUrl) || !string.IsNullOrEmpty(LiveUrl);
    }
}
