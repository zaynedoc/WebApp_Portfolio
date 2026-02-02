using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApp_Portfolio.Models;
using WebApp_Portfolio.Services;

namespace WebApp_Portfolio.Pages.Admin.Skills
{
    /// <summary>
    /// Admin Skill Delete - Confirmation page for deleting a skill.
    /// </summary>
    [Authorize(Roles = "Admin")]
    public class DeleteModel : PageModel
    {
        private readonly SkillService _skillService;
        private readonly ISecurityEventLogger _securityEventLogger;

        public DeleteModel(SkillService skillService, ISecurityEventLogger securityEventLogger)
        {
            _skillService = skillService;
            _securityEventLogger = securityEventLogger;
        }

        public Skill? Skill { get; set; }

        [TempData]
        public string? ErrorMessage { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Skill = await _skillService.GetSkillByIdAsync(id);
            if (Skill == null)
            {
                return NotFound();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var skill = await _skillService.GetSkillByIdAsync(id);
            if (skill == null)
            {
                return NotFound();
            }

            try
            {
                var name = skill.Name;
                await _skillService.DeleteSkillAsync(id);
                await _securityEventLogger.LogAdminActionAsync(
                    SecurityEventType.AdminContentDeleted,
                    User.Identity?.Name ?? "Unknown",
                    $"Deleted skill: {name}",
                    new Dictionary<string, string> { { "SkillId", id.ToString() } });
                TempData["SuccessMessage"] = $"Skill '{name}' has been deleted.";
                return RedirectToPage("/Admin/Skills/Index");
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Failed to delete skill: {ex.Message}";
                Skill = skill;
                return Page();
            }
        }
    }
}
