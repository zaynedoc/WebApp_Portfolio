using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApp_Portfolio.Models;
using WebApp_Portfolio.Services;

namespace WebApp_Portfolio.Pages.Admin.Projects
{
    /// <summary>
    /// Admin Project Delete - Confirmation page for deleting a project.
    /// </summary>
    [Authorize(Roles = "Admin")]
    public class DeleteModel : PageModel
    {
        private readonly ProjectService _projectService;

        public DeleteModel(ProjectService projectService)
        {
            _projectService = projectService;
        }

        public Project? Project { get; set; }

        [TempData]
        public string? ErrorMessage { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Project = await _projectService.GetProjectByIdAsync(id);
            if (Project == null)
            {
                return NotFound();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var project = await _projectService.GetProjectByIdAsync(id);
            if (project == null)
            {
                return NotFound();
            }

            try
            {
                var title = project.Title;
                await _projectService.DeleteProjectAsync(id);
                TempData["SuccessMessage"] = $"Project '{title}' has been deleted.";
                return RedirectToPage("/Admin/Projects/Index");
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Failed to delete project: {ex.Message}";
                Project = project;
                return Page();
            }
        }
    }
}
