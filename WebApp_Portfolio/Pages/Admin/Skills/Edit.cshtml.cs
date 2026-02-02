using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using WebApp_Portfolio.Models;
using WebApp_Portfolio.Services;

namespace WebApp_Portfolio.Pages.Admin.Skills
{
    /// <summary>
    /// Admin Skill Edit - Form to edit an existing skill.
    /// </summary>
    [Authorize(Roles = "Admin")]
    public class EditModel : PageModel
    {
        private readonly SkillService _skillService;
        private readonly ISecurityEventLogger _securityEventLogger;

        public EditModel(SkillService skillService, ISecurityEventLogger securityEventLogger)
        {
            _skillService = skillService;
            _securityEventLogger = securityEventLogger;
        }

        [BindProperty]
        public SkillInput Input { get; set; } = new();

        public int SkillId { get; set; }

        [TempData]
        public string? ErrorMessage { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var skill = await _skillService.GetSkillByIdAsync(id);
            if (skill == null)
            {
                return NotFound();
            }

            SkillId = id;
            Input = new SkillInput
            {
                Name = skill.Name,
                IconClass = skill.IconClass,
                CustomIconPath = skill.CustomIconPath,
                YearStarted = skill.YearStarted,
                Category = skill.Category,
                ProficiencyLevel = skill.ProficiencyLevel,
                DisplayOrder = skill.DisplayOrder,
                ShowOnHomePage = skill.ShowOnHomePage,
                ShowOnAboutPage = skill.ShowOnAboutPage,
                IsPublished = skill.IsPublished
            };

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            if (!ModelState.IsValid)
            {
                SkillId = id;
                return Page();
            }

            var skill = await _skillService.GetSkillByIdAsync(id);
            if (skill == null)
            {
                return NotFound();
            }

            skill.Name = Input.Name;
            skill.IconClass = Input.IconClass;
            skill.CustomIconPath = Input.CustomIconPath;
            skill.YearStarted = Input.YearStarted;
            skill.Category = Input.Category;
            skill.ProficiencyLevel = Input.ProficiencyLevel;
            skill.DisplayOrder = Input.DisplayOrder;
            skill.ShowOnHomePage = Input.ShowOnHomePage;
            skill.ShowOnAboutPage = Input.ShowOnAboutPage;
            skill.IsPublished = Input.IsPublished;

            try
            {
                await _skillService.UpdateSkillAsync(skill);
                await _securityEventLogger.LogAdminActionAsync(
                    SecurityEventType.AdminContentModified,
                    User.Identity?.Name ?? "Unknown",
                    $"Updated skill: {skill.Name}",
                    new Dictionary<string, string> { { "SkillId", skill.Id.ToString() } });
                TempData["SuccessMessage"] = $"Skill '{skill.Name}' has been updated successfully.";
                return RedirectToPage("/Admin/Skills/Index");
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Failed to update skill: {ex.Message}";
                SkillId = id;
                return Page();
            }
        }

        /// <summary>
        /// Input model for editing a skill.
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
