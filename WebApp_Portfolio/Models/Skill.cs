/*
 * Skill.cs - Model class representing a skill/technology
 * 
 * Skills are sorted by YearStarted (newest first) so recently
 * learned technologies appear at the top.
 * 
 * Icons can be either Bootstrap Icons (IconClass) or custom images (CustomIconPath).
 */

using System.ComponentModel.DataAnnotations;

namespace WebApp_Portfolio.Models
{
    public class Skill
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Skill name is required")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        public string Name { get; set; } = string.Empty;

        [StringLength(100)]
        public string? IconClass { get; set; }

        [StringLength(500)]
        public string? CustomIconPath { get; set; }

        public int YearStarted { get; set; }

        [Required]
        [StringLength(50)]
        public string Category { get; set; } = string.Empty;

        [Range(1, 5, ErrorMessage = "Proficiency must be between 1 and 5")]
        public int ProficiencyLevel { get; set; } = 2;

        public int DisplayOrder { get; set; } = 0;

        public bool ShowOnHomePage { get; set; } = true;
        public bool ShowOnAboutPage { get; set; } = true;
        public bool IsPublished { get; set; } = true;

        public bool HasBootstrapIcon => !string.IsNullOrEmpty(IconClass);

        public bool HasCustomIcon => !string.IsNullOrEmpty(CustomIconPath);

        public string GetFullIconClass()
        {
            if (string.IsNullOrEmpty(IconClass))
                return "bi bi-code-slash";
            
            if (IconClass.StartsWith("bi "))
                return IconClass;
            
            if (IconClass.StartsWith("bi-"))
                return $"bi {IconClass}";
            
            return $"bi {IconClass}";
        }

        public int YearsOfExperience => DateTime.Now.Year - YearStarted;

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