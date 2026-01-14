using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApp_Portfolio.Models;
using WebApp_Portfolio.Services;

namespace WebApp_Portfolio.Pages.Admin.Skills
{
    /// <summary>
    /// Admin Skills List - Displays all skills with management options.
    /// </summary>
    [Authorize(Roles = "Admin")]
    public class IndexModel : PageModel
    {
        private readonly SkillService _skillService;

        public IndexModel(SkillService skillService)
        {
            _skillService = skillService;
        }

        public List<Skill> Skills { get; set; } = new();

        [TempData]
        public string? SuccessMessage { get; set; }

        [TempData]
        public string? ErrorMessage { get; set; }

        public async Task OnGetAsync()
        {
            // Get all skills (including unpublished) for admin
            Skills = await _skillService.GetAllSkillsForAdminAsync();
        }

        /// <summary>
        /// Toggle the published status of a skill.
        /// </summary>
        public async Task<IActionResult> OnPostTogglePublishAsync(int id)
        {
            var skill = await _skillService.GetSkillByIdAsync(id);
            if (skill == null)
            {
                ErrorMessage = "Skill not found.";
                return RedirectToPage();
            }

            await _skillService.TogglePublishedAsync(id);

            SuccessMessage = skill.IsPublished
                ? $"'{skill.Name}' has been unpublished."
                : $"'{skill.Name}' has been published.";

            return RedirectToPage();
        }
    }
}
