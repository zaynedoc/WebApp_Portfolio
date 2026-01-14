using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApp_Portfolio.Models;
using WebApp_Portfolio.Services;

namespace WebApp_Portfolio.Pages.Admin.Projects
{
    /// <summary>
    /// Admin Projects List - Displays all projects with management options.
    /// </summary>
    [Authorize(Roles = "Admin")]
    public class IndexModel : PageModel
    {
        private readonly ProjectService _projectService;

        public IndexModel(ProjectService projectService)
        {
            _projectService = projectService;
        }

        public List<Project> Projects { get; set; } = new();

        [TempData]
        public string? SuccessMessage { get; set; }

        [TempData]
        public string? ErrorMessage { get; set; }

        public async Task OnGetAsync()
        {
            // Get all projects (including unpublished) for admin
            Projects = await _projectService.GetAllProjectsForAdminAsync();
        }

        /// <summary>
        /// Toggle the published status of a project.
        /// </summary>
        public async Task<IActionResult> OnPostTogglePublishAsync(int id)
        {
            var project = await _projectService.GetProjectByIdAsync(id);
            if (project == null)
            {
                ErrorMessage = "Project not found.";
                return RedirectToPage();
            }

            project.IsPublished = !project.IsPublished;
            await _projectService.UpdateProjectAsync(project);

            SuccessMessage = project.IsPublished
                ? $"'{project.Title}' has been published."
                : $"'{project.Title}' has been unpublished.";

            return RedirectToPage();
        }
    }
}
