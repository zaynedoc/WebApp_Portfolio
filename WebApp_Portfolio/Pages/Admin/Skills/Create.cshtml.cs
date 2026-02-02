using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using WebApp_Portfolio.Models;
using WebApp_Portfolio.Services;

namespace WebApp_Portfolio.Pages.Admin.Skills
{
    /// <summary>
    /// Admin Skill Create - Form to create a new skill.
    /// </summary>
    [Authorize(Roles = "Admin")]
    public class CreateModel : PageModel
    {
        private readonly SkillService _skillService;
        private readonly ISecurityEventLogger _securityEventLogger;

        public CreateModel(SkillService skillService, ISecurityEventLogger securityEventLogger)
        {
            _skillService = skillService;
            _securityEventLogger = securityEventLogger;
        }

        [BindProperty]
        public SkillInput Input { get; set; } = new();

        [TempData]
        public string? ErrorMessage { get; set; }

        public void OnGet()
        {
            // Initialize with defaults
            Input = new SkillInput
            {
                YearStarted = DateTime.Now.Year,
                Category = "Language",
                ProficiencyLevel = 2,
                IsPublished = true,
                ShowOnHomePage = true,
                ShowOnAboutPage = true
            };
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var skill = new Skill
            {
                Name = Input.Name,
                IconClass = Input.IconClass,
                CustomIconPath = Input.CustomIconPath,
                YearStarted = Input.YearStarted,
                Category = Input.Category,
                ProficiencyLevel = Input.ProficiencyLevel,
                DisplayOrder = Input.DisplayOrder,
                ShowOnHomePage = Input.ShowOnHomePage,
                ShowOnAboutPage = Input.ShowOnAboutPage,
                IsPublished = Input.IsPublished
            };

            try
            {
                await _skillService.CreateSkillAsync(skill);
                await _securityEventLogger.LogAdminActionAsync(
                    SecurityEventType.AdminContentCreated,
                    User.Identity?.Name ?? "Unknown",
                    $"Created skill: {skill.Name}",
                    new Dictionary<string, string> { { "SkillId", skill.Id.ToString() } });
                TempData["SuccessMessage"] = $"Skill '{skill.Name}' has been created successfully.";
                return RedirectToPage("/Admin/Skills/Index");
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Failed to create skill: {ex.Message}";
                return Page();
            }
        }

        /// <summary>
        /// Input model for creating a skill.
        /// </summary>
        public class SkillInput
        {
            [Required(ErrorMessage = "Name is required")]
            [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
            public string Name { get; set; } = string.Empty;

            [StringLength(100)]
            [Display(Name = "Bootstrap Icon Class")]
            public string? IconClass { get; set; }

            [StringLength(500)]
            [Display(Name = "Custom Icon Path")]
            public string? CustomIconPath { get; set; }

            [Required]
            [Range(1990, 2100, ErrorMessage = "Please enter a valid year")]
            [Display(Name = "Year Started")]
            public int YearStarted { get; set; } = DateTime.Now.Year;

            [Required]
            [StringLength(50)]
            public string Category { get; set; } = "Language";

            [Range(1, 5, ErrorMessage = "Proficiency must be between 1 and 5")]
            [Display(Name = "Proficiency Level")]
            public int ProficiencyLevel { get; set; } = 2;

            [Display(Name = "Display Order")]
            public int DisplayOrder { get; set; } = 0;

            [Display(Name = "Show on Home Page")]
            public bool ShowOnHomePage { get; set; } = true;

            [Display(Name = "Show on About Page")]
            public bool ShowOnAboutPage { get; set; } = true;

            [Display(Name = "Published")]
            public bool IsPublished { get; set; } = true;
        }
    }
}
