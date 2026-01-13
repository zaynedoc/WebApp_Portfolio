/*
 * Skill.cs - Model class representing a skill/technology
 * 
 * PURPOSE:
 * Displays your skills on the home page and about page.
 * Skills are sorted by YearStarted (newest first) so your most
 * recently learned technologies appear at the top.
 * 
 * ICON OPTIONS:
 * Skills can display either:
 * 1. Bootstrap Icon - Set IconClass (e.g., "bi-filetype-cs")
 * 2. Custom Image - Set CustomIconPath (e.g., "~/images/lua.png")
 * 
 * The Razor view checks which one is set and renders accordingly.
 */

using System.ComponentModel.DataAnnotations;

namespace WebApp_Portfolio.Models
{
    public class Skill
    {
        /*
         * PRIMARY KEY
         */
        public int Id { get; set; }

        /*
         * SKILL NAME
         * 
         * The name of the technology or skill.
         * Examples: "C#", "JavaScript", "SQL", "Git"
         */
        [Required(ErrorMessage = "Skill name is required")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        public string Name { get; set; } = string.Empty;

        /*
         * ICON CLASS - Bootstrap Icon class name
         * 
         * Use this for Bootstrap Icons (most common option).
         * Format: "bi-{icon-name}" (without the "bi " prefix)
         * 
         * Examples:
         * - "bi-filetype-cs" for C#
         * - "bi-filetype-java" for Java
         * - "bi-database" for SQL
         * - "bi-git" for Git
         * 
         * Find icons at: https://icons.getbootstrap.com/
         */
        [StringLength(100)]
        public string? IconClass { get; set; }

        /*
         * CUSTOM ICON PATH - For non-Bootstrap icons
         * 
         * Use this when Bootstrap doesn't have the icon you need.
         * Can be a local path or external URL.
         * 
         * Examples:
         * - "~/images/lua.png" for Lua logo
         * - "https://example.com/icon.svg" for external icon
         * 
         * NOTE: Only one of IconClass or CustomIconPath should be set.
         */
        [StringLength(500)]
        public string? CustomIconPath { get; set; }

        /*
         * YEAR STARTED - When you began learning this skill
         * 
         * Used for:
         * - Sorting (newest skills appear first)
         * - Display: "Started learning in 2024"
         * - Calculating years of experience
         */
        public int YearStarted { get; set; }

        /*
         * CATEGORY - For grouping skills
         * 
         * Common categories:
         * - "Language" (C#, Python, JavaScript)
         * - "Framework" (ASP.NET Core, React, Django)
         * - "Database" (SQL Server, PostgreSQL, MongoDB)
         * - "Tool" (Git, Docker, VS Code)
         * 
         * Can be used to filter or group skills in the UI.
         */
        [Required]
        [StringLength(50)]
        public string Category { get; set; } = string.Empty;

        /*
         * PROFICIENCY LEVEL - Self-assessed skill level (1-5)
         * 
         * 1 = Beginner (just started learning)
         * 2 = Elementary (understand basics, need guidance)
         * 3 = Intermediate (can work independently)
         * 4 = Advanced (deep knowledge, can mentor others)
         * 5 = Expert (industry-level expertise)
         * 
         * Can be displayed as stars, progress bars, etc.
         */
        [Range(1, 5, ErrorMessage = "Proficiency must be between 1 and 5")]
        public int ProficiencyLevel { get; set; } = 2;

        /*
         * DISPLAY ORDER - Controls ordering within the same year
         * 
         * Lower numbers appear first.
         * Useful when you learned multiple skills in the same year.
         */
        public int DisplayOrder { get; set; } = 0;

        /*
         * VISIBILITY FLAGS
         * 
         * ShowOnHomePage: Display in the home page skills section
         * ShowOnAboutPage: Display in the about page skills section
         * IsPublished: Overall visibility control (false = hidden everywhere)
         */
        public bool ShowOnHomePage { get; set; } = true;
        public bool ShowOnAboutPage { get; set; } = true;
        public bool IsPublished { get; set; } = true;

        /*
         * HELPER PROPERTIES
         * These are computed and not stored in the database.
         */

        /// <summary>
        /// Determines if this skill uses a Bootstrap Icon.
        /// Returns true if IconClass is set, false if using CustomIconPath.
        /// </summary>
        public bool HasBootstrapIcon => !string.IsNullOrEmpty(IconClass);

        /// <summary>
        /// Determines if this skill has a custom image icon.
        /// </summary>
        public bool HasCustomIcon => !string.IsNullOrEmpty(CustomIconPath);

        /// <summary>
        /// Gets the full Bootstrap Icon class for use in HTML.
        /// Returns "bi bi-filetype-cs" format for use in <i class="...">
        /// </summary>
        public string GetFullIconClass()
        {
            if (string.IsNullOrEmpty(IconClass))
                return "bi bi-code-slash"; // Default fallback icon
            
            // If already has "bi " prefix, return as-is
            if (IconClass.StartsWith("bi "))
                return IconClass;
            
            // If starts with "bi-", add the "bi " prefix
            if (IconClass.StartsWith("bi-"))
                return $"bi {IconClass}";
            
            return $"bi {IconClass}";
        }

        /// <summary>
        /// Calculates years of experience with this skill.
        /// </summary>
        public int YearsOfExperience => DateTime.Now.Year - YearStarted;

        /// <summary>
        /// Returns a text description of the proficiency level.
        /// </summary>
        public string GetProficiencyText()
        {
            return ProficiencyLevel switch
            {
                1 => "Beginner",
                2 => "Elementary",
                3 => "Intermediate",
                4 => "Advanced",
                5 => "Expert",
                _ => "Unknown"
            };
        }
    }
}
